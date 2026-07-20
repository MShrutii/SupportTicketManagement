using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using SupportTicketManagement.Api.Validators;
using SupportTicketManagement.Infrastructure;
using SupportTicketManagement.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

var useInMemoryDatabase = builder.Environment.IsEnvironment("Testing");

if (useInMemoryDatabase)
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase("SupportTicketManagement"));
    builder.Services.AddRepositories();
}
else
{
    var connectionString = DatabaseConnection.ResolveSqliteConnectionString(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        builder.Environment.ContentRootPath);
    builder.Services.AddInfrastructure(connectionString);
}

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateTicketRequestValidator>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("WebClient", policy =>
    {
        policy.WithOrigins(
                "http://localhost:5212",
                "https://localhost:7258")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddOpenApi();

var app = builder.Build();

if (useInMemoryDatabase)
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}
else
{
    await app.Services.InitializeDatabaseAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors("WebClient");
app.MapControllers();

app.Run();
