using api.Middlewares;
using api.Validators;
using FluentValidation.AspNetCore;
using infrastructure.Database.AccountTransaction;
using Microsoft.EntityFrameworkCore;
using repository;
using services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers()
    .AddFluentValidation(fv => fv.RegisterValidatorsFromAssemblyContaining<CustomerValidator>());
builder.Services.AddControllers()
    .AddFluentValidation(fv =>
    {
        fv.RegisterValidatorsFromAssemblyContaining<CreateAccountValidator>();
    });



// Db Context
builder.Services.AddDbContext<SQliteDbContext>(options =>
    options.UseSqlite("Data Source=../account_transaction.db"));

// infrastructure layout
builder.Services.AddScoped<AccountDb>();
builder.Services.AddScoped<CatalogsDb>();
builder.Services.AddScoped<CustomerDb>();
builder.Services.AddScoped<TransactionDb>();

// Service layout
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<TransactionService>();


var app = builder.Build();

app.MapControllers();

app.UseMiddleware<ExceptionMiddleware>();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.Run();