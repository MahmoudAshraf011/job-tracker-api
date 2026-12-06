using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using JobTracker.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace JobTracker.Api.Tests;

/// <summary>
/// Starts the real API in memory but swaps the SQLite file for an in-memory
/// database, so every test starts from an empty one.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options => options.UseSqlite(_connection));
        });
    }

    public void ResetDatabase()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();
    }
}

public class ApiTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public ApiTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private sealed record AuthBody(string Token, DateTime ExpiresAtUtc, string Email);
    private sealed record JobBody(int Id, string Company, string Position, string Status, string? Notes);

    private static async Task<string> RegisterAsync(HttpClient client, string email, string password = "Passw0rd!")
    {
        var response = await client.PostAsJsonAsync("/api/auth/register", new { email, password });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthBody>();
        Assert.False(string.IsNullOrWhiteSpace(body!.Token));
        return body.Token;
    }

    private static HttpClient Authorized(HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    [Fact]
    public async Task Health_ReturnsOk()
    {
        _factory.ResetDatabase();
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Jobs_WithoutToken_Returns401()
    {
        _factory.ResetDatabase();
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/jobs");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task FullFlow_Register_Create_Read_Update_Delete()
    {
        _factory.ResetDatabase();
        var client = _factory.CreateClient();
        var token = await RegisterAsync(client, "flow@example.com");
        Authorized(client, token);

        var created = await client.PostAsJsonAsync("/api/jobs", new
        {
            company = "Nile Software",
            position = "Junior .NET Developer",
            status = "Applied",
            appliedOn = "2026-12-01",
            notes = "Sent through the website."
        });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var job = await created.Content.ReadFromJsonAsync<JobBody>();
        Assert.NotNull(job);
        Assert.True(job!.Id > 0);

        var list = await client.GetFromJsonAsync<List<JobBody>>("/api/jobs");
        Assert.Single(list!);

        var one = await client.GetFromJsonAsync<JobBody>($"/api/jobs/{job.Id}");
        Assert.Equal("Nile Software", one!.Company);

        var updated = await client.PutAsJsonAsync($"/api/jobs/{job.Id}", new
        {
            company = "Nile Software",
            position = "Junior .NET Developer",
            status = "Interview",
            appliedOn = "2026-12-01",
            notes = "Technical interview booked."
        });
        Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);

        var afterUpdate = await client.GetFromJsonAsync<JobBody>($"/api/jobs/{job.Id}");
        Assert.Equal("Interview", afterUpdate!.Status);

        var deleted = await client.DeleteAsync($"/api/jobs/{job.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);

        var missing = await client.GetAsync($"/api/jobs/{job.Id}");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Users_OnlySeeTheirOwnJobs()
    {
        _factory.ResetDatabase();

        var firstClient = _factory.CreateClient();
        Authorized(firstClient, await RegisterAsync(firstClient, "first@example.com"));
        var created = await firstClient.PostAsJsonAsync("/api/jobs", new
        {
            company = "Delta Systems",
            position = "Backend Developer",
            status = "Applied",
            appliedOn = "2026-11-28"
        });
        var job = await created.Content.ReadFromJsonAsync<JobBody>();

        var secondClient = _factory.CreateClient();
        Authorized(secondClient, await RegisterAsync(secondClient, "second@example.com"));

        var secondList = await secondClient.GetFromJsonAsync<List<JobBody>>("/api/jobs");
        Assert.Empty(secondList!);

        var peek = await secondClient.GetAsync($"/api/jobs/{job!.Id}");
        Assert.Equal(HttpStatusCode.NotFound, peek.StatusCode);
    }

    [Fact]
    public async Task Register_WithSameEmailTwice_ReturnsConflict()
    {
        _factory.ResetDatabase();
        var client = _factory.CreateClient();

        await RegisterAsync(client, "dup@example.com");
        var second = await client.PostAsJsonAsync("/api/auth/register", new { email = "DUP@example.com", password = "Passw0rd!" });

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        _factory.ResetDatabase();
        var client = _factory.CreateClient();
        await RegisterAsync(client, "login@example.com");

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "login@example.com", password = "wrong-password" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
