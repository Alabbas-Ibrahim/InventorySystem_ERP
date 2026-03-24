using Inventory.API.Middlewares;
using Inventory.Application.Common.Behaviors;
using Inventory.Application.Products.Validators;
using Inventory.Infrastructure;
using MediatR;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddTransient<ExceptionHandlingMiddleware>();
builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>)
    );
builder.Services.AddValidatorsFromAssemblyContaining<ValidationBehavior<Object, Object>>();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseMiddleware<ExceptionHandlingMiddleware>();


app.Run();

