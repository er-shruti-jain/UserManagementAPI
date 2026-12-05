public class RequestCountMiddleware
{
    public static Dictionary<string, int> RequestCount = new Dictionary<string, int>();
    RequestDelegate _next;
    public RequestCountMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
       if(RequestCount.ContainsKey(context.Request.Path))
        {
            RequestCount[context.Request.Path]++;
        }
        else
        {
            RequestCount.Add(context.Request.Path, 1);
        }

        await _next(context);
    }
    
}