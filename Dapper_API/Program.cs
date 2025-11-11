using Dapper_API.Repositories;
using Dapper_API.Services;

using Microsoft.Data.SqlClient;
using Microsoft.OpenApi.Models;
using System.Data;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddScoped<IDbConnection>(provider =>
{
    string? connectionString = builder.Configuration.GetConnectionString("DapperDB");
    return new SqlConnection(connectionString);
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
    options.CustomSchemaIds(type => type.FullName);

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Dapper API",
        Version = "v1",
        Description = "Dapper API",
        Contact = new OpenApiContact
        {
            Name = "Younes ERRAJI",
            Email = "younes.erraji8@gmail.com"
        }
    });
});

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "AtoZ API V1");
    options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    options.DefaultModelsExpandDepth(-1); // Hide schemas section
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
