using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.OpenApi;
using Swashbuckle.AspNetCore;
using UserManagementAPI.Services;
using UserManagementAPI.Middlewares;
using System.Text.Json;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // The Swagger configuration with API key security
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "UserManagementApi", Version = "v1" });
    c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Description = "API key that will be sent in the header",
        Name = "x-api-key",                 
        In = ParameterLocation.Header,      
        Type = SecuritySchemeType.ApiKey,   
        Scheme = "ApiKey"                   
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            new string[] { } 
        }
    });
});

// Register the file-backed repository as a singleton
builder.Services.AddSingleton<IUserRepository, UserRepository>();

var app = builder.Build();

// Global error handling middleware
app.Use(async (context, next) =>
{
    try{
       
        await next();
    }
    catch(Exception ex){
        context.Response.StatusCode = 500;
        await context.Response.WriteAsync("{\"error\":\"Internal Server Error\"}");
    }
});
// Request and Response logging middleware
app.UseRequestResponseLogging();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{    
    app.UseHttpsRedirection();  
}

app.MapGet("/", () =>{
    var content= @"
                    <!DOCTYPE html>
                    <html>
                        <head>
                            <title>User Management API</title>
                        </head>
                        <body>
                            <h1>User Management API</h1>
                            <p>Welcome to the User Management API. Visit <a href='/swagger'>/swagger</a> for API documentation.</p>
                        </body>
                    </html>
                ";
    return Results.Content(content, "text/html");
});


app.MapControllers();

app.Run();

