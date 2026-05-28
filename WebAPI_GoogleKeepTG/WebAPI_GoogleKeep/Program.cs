using Microsoft.EntityFrameworkCore;
using WebAPI_GoogleKeep.BusinessLogic.Notes;
using WebAPI_GoogleKeep.Context.DbConfigurations;
using WebAPI_GoogleKeep.Interfaces.Notes;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<INotes, NotesRepository>();

builder.Services.AddDbContext<GoogleKeepContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("dbconn"))); // this is act as builder as middleware  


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
