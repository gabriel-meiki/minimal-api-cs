var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Olá mundo!");

app.MapPost("/login", (MiniamlAPI.DTOs.LoginDTO loginDTO) =>
{
    if (loginDTO.Email == "teste@teste.com" && loginDTO.Senha == "123456")
    {
        return Results.Ok(new { mensagem = "Login realizado com sucesso" });

    }
    else
    {
        return Results.Unauthorized();
    }
});

app.Run();

