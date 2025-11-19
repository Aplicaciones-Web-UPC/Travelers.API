using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Travelers.API.Shared.Infrastructure.Interfaces.ASP.Configuration;
using Travelers.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Travelers.API.Suscriptions.Application.Internal.CommandServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()));
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
{
        options.UseMySQL(connectionString)
            .LogTo(Console.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Travelers API - Subscriptions",
        Version = "v1",
        Description = "Plans endpoint (POST) with business rules",
        Contact = new OpenApiContact { Name = "Juan Carlos Angulo" }
    });
    // Enable swagger annotations (attributes like [SwaggerOperation])
    c.EnableAnnotations();

    var xmlFile = "Travelers.API.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
});

builder.Services.AddScoped<PlanCommandService>();

var app = builder.Build();

// Global exception handler returning RFC7807 problem details
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.ContentType = "application/problem+json";
        var problem = Results.Problem(
            title: "An unexpected error occurred",
            statusCode: StatusCodes.Status500InternalServerError);
        await problem.ExecuteAsync(context);
    });
});

// Verify if the database exists and create it if it doesn't
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<AppDbContext>();

    context.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();
    
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
