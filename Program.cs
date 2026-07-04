using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.OpenApi;
using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;
var builder = WebApplication.CreateBuilder(args);

// Register OpenAPI
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSingleton<IEnrollmentService, EnrollmentService>();
builder.Services.AddAuthentication("TrainingAuth")
    .AddScheme<AuthenticationSchemeOptions, TrainingAuthHandler>("TrainingAuth", null);
builder.Services.AddAuthorization();

// Register TmsDbContext scoped for incoming HTTP requests
builder.Services.AddDbContext<TmsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("TmsDatabase")));

var app = builder.Build();

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.MapControllers();
app.MapGet("/", () => Results.Ok(new { status = "ok" }));
app.MapScalarApiReference();

app.Run();
