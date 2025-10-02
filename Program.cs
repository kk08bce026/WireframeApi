using Microsoft.EntityFrameworkCore;
using System;
using System.Text.Json.Serialization;
using WireframeApi.Data;
using WireframeApi.Repositories;
using WireframeApi.Middleware; 

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.UseInlineDefinitionsForEnums(); // shows enum values in dropdown
});

builder.Services.AddDbContextPool<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, UserRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting(); // 

app.UseMiddleware<GlobalExceptionMiddleware>(); // Register your exception handler

app.UseAuthorization();

app.MapControllers();
//app.MapGroup("/api");

app.Run();