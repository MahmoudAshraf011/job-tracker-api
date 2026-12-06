var builder = WebApplication.CreateBuilder(args);

// Registers the controller classes (everything in the Controllers folder).
builder.Services.AddControllers();

// Builds the OpenAPI description of the API (served in development at /openapi/v1.json).
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Maps each controller route, e.g. [Route("api/jobs")] + [HttpGet] -> GET /api/jobs
app.MapControllers();

app.Run();
