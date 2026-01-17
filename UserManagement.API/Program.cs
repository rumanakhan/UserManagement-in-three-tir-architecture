using MongoDB.Driver;
using UserManagement.Repository;
using UserManagement.Service;
using UserManagement.Service.Validators;
using UserManagement.Service.Infrastructure;
using UserManagement.Shared.DTOs;
using UserManagement.Shared.Interfaces;
using UserManagement.Shared.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure SMTP Settings
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));

// Configure MongoDB
var mongoClient = new MongoClient(builder.Configuration.GetConnectionString("MongoDb"));
builder.Services.AddSingleton<IMongoClient>(mongoClient);
builder.Services.AddScoped<IMongoDatabase>(sp => 
    sp.GetRequiredService<IMongoClient>().GetDatabase(builder.Configuration["DatabaseName"] ?? "UserManagementDb"));

// Dependency Injection - Repository
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Dependency Injection - Validators
builder.Services.AddScoped<IValidator<IUserValidationData>, NameValidator>();
builder.Services.AddScoped<IValidator<IUserValidationData>, AgeValidator>();
builder.Services.AddScoped<IValidator<IUserValidationData>, EmailUniquenessValidator>();
builder.Services.AddScoped<IValidator<IUserValidationData>, PhoneUniquenessValidator>();
builder.Services.AddScoped<IValidator<IUserValidationData>, PasswordValidator>();

// Dependency Injection - Email Service
builder.Services.AddScoped<IEmailService, EmailService>();

// Dependency Injection - User Service
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
