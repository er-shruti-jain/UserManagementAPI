using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

Dictionary<int, User> Users = new Dictionary<int, User>();
Users.Add(1, new User
{
    Name = "Philip",
    Email = "philip@gmail.com",
    Gender = "Male",
    Age = 31

});
Users.Add(2, new User
{
    Name = "Kevin",
    Email = "kevin@gmail.com",
    Gender = "Male",
    Age = 35

});

builder.Services.AddSingleton(Users);
builder.Services.AddSingleton<TokenService>();

builder.Services.AddControllers();


builder.Services.AddAuthentication("Bearer").AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateAudience=true,
        ValidateIssuer=true,
        ValidateIssuerSigningKey=true,
        ValidateLifetime=true,
        ValidAudience=builder.Configuration["JWT:Audience"],
        ValidIssuer = builder.Configuration["JWT:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:key"]))
    };
});

builder.Services.AddAuthorization();

builder.Services.AddOpenApi();

var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex);

        if (context.Response.HasStarted)
            throw;

        context.Response.Clear();
        var problem = new ProblemDetails
        {
            Status = 500,
            Title = "Internal Server Error",
            Detail = "An unexpected error occurred."
        };


        context.Response.StatusCode = 500;
        await context.Response.WriteAsJsonAsync(problem);

    }

});

app.Use(async (Context, Next) =>
{
    Console.WriteLine("Request Path: " + Context.Request.Path);
    Console.WriteLine("Request Method: " + Context.Request.Method);
    await Next();
    Console.WriteLine("Response Status Code: " + Context.Response.StatusCode);

});
app.UseMiddleware<RequestCountMiddleware>();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.MapControllers();
app.Run();

