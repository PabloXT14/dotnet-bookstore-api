using DotnetBookstoreApi.Api.Data;
using DotnetBookstoreApi.Api.Filters;
using DotnetBookstoreApi.Api.Services;
using DotnetBookstoreApi.Api.Validators;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddData(builder.Configuration);
builder.Services.AddServices();
builder.Services.AddValidators();

// Error handling
builder.Services.AddMvc(options =>
{
    options.Filters.Add<ExceptionFilter>();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // SCALAR DOC
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
