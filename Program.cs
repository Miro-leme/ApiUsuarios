using ApiUsuarios.Endpoints;
using ApiUsuarios.Filters;
using ApiUsuarios.Middlewares;
using ApiUsuarios.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower;
    options.SerializerOptions.DictionaryKeyPolicy = System.Text.Json.JsonNamingPolicy.SnakeCaseLower;
    options.SerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddSingleton<IUsuarioService, UsuarioService>();
builder.Services.AddSingleton<Microsoft.AspNetCore.Identity.IPasswordHasher<ApiUsuarios.Models.Usuario>,
    Microsoft.AspNetCore.Identity.PasswordHasher<ApiUsuarios.Models.Usuario>>();
builder.Services.AddScoped<ValidationFilter>();

var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPermitido", policy =>
    {
        if (corsOrigins.Length > 0)
            policy.WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseMiddleware<RequestTimingMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseCors("FrontendPermitido");

app.MapGet("/", () => Results.Ok(new
{
    mensagem = "API de Gestão de Usuários",
    documentacao = "/api/v1/usuarios"
}));

app.MapUsuariosEndpoints();

app.Logger.LogInformation("API de Gestão de Usuários iniciada em {Environment}", app.Environment.EnvironmentName);

app.Run();

public partial class Program { }
