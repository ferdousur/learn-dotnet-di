//LoggingMiddleware.cs

public class LoggingMiddleware
{
     private readonly RequestDelegate _next; 
     public LoggingMiddleware(RequestDelegate next)
     {
          _next=next; 
     }
     
     public async Task InvokeAsync(HttpContext context)
     {
          Console.WriteLine("===== REQUEST STARTED =====");
          Console.WriteLine($"Method: {context.Request.Method}");
          Console.WriteLine($"Path: {context.Request.Path}");

          var endpoint=context.GetEndpoint(); 
          Console.WriteLine($"Endpoint : {endpoint?.DisplayName ?? "Not Found"}");

          await _next(context); 
          Console.WriteLine("===== REQUEST FINISHED =====");
    }
}