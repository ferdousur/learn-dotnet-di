//TimerMiddlewear.cs

using System.Diagnostics;

public class TimerMiddlewear
{
    private readonly RequestDelegate _next; 
    public TimerMiddlewear(RequestDelegate next)
    {
        _next=next; 
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var watch= Stopwatch.StartNew();

        await _next(context);
        watch.Stop();

        Console.WriteLine("===== TIMER =====");
        Console.WriteLine($"Path: {context.Request.Path}");
        Console.WriteLine($"Time Taken: {watch.ElapsedMilliseconds} ms"); 
    }
}