using AspCoreWebApiCRUD.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CodeFirstDbContext>(item =>
	item.UseSqlServer(builder.Configuration.GetConnectionString("dbcs")));

var app = builder.Build();

// Configure the HTTP request pipeline

if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();

	app.UseSwagger();
	app.UseSwaggerUI();
	app.UseSwaggerUI(options =>
	{
		options.SwaggerEndpoint("/openapi/v1/openapi.json", "v1");
	});
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
