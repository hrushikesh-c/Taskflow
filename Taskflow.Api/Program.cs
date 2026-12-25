using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Taskflow.Api.Data;
using Taskflow.Api.Middleware;
using Taskflow.Api.Services;
using Taskflow.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));

        // The default messages for unreadable JSON contain C# type names
        options.AllowInputFormatterExceptionMessages = false;
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        Func<ActionContext, IActionResult> createDefaultResponse = options.InvalidModelStateResponseFactory;

        options.InvalidModelStateResponseFactory = context =>
        {
            // An unreadable body also adds a "The request field is required." error, named after the
            // action parameter. Drop it when the real error is there too.
            ParameterDescriptor? bodyParameter = context.ActionDescriptor.Parameters
                .FirstOrDefault(parameter => parameter.BindingInfo?.BindingSource == BindingSource.Body);

            if (bodyParameter is not null && context.ModelState.ErrorCount > 1)
            {
                context.ModelState.Remove(bodyParameter.Name);
            }

            return createDefaultResponse(context);
        };
    });

// Use the correlation ID as the traceId in every ProblemDetails response
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddScoped<IProjectService, ProjectService>();

builder.Services.AddScoped<ITaskItemService, TaskItemService>();

string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is missing. " +
        "Configure it using .Net user-secrets or environment variables.");
}

builder.Services.AddDbContext<TaskflowDbContext>(options => options.UseNpgsql(connectionString));

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseExceptionHandler();

// Adds a ProblemDetails body to errors that have none, e.g. an unknown URL or a wrong method
app.UseStatusCodePages();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
