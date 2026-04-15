//Program.cs

using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder();

builder.Services.AddScoped<ScopedRandomNumberService>(); 
builder.Services.AddSingleton<SingletonRandomNumberService>(); 
builder.Services.AddTransient<TransientRandomNumberService>(); 

builder.Services.AddControllers(); 
var app = builder.Build();



app.UseMiddleware<LoggingMiddleware>(); 
app.UseMiddleware<TimerMiddlewear>(); 


app.MapControllers(); 
app.Run();

