using aulaframework185.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==================================================
// 1. CONFIGURAÇÃO DOS SERVIÇOS (Services)
// ==================================================

// Configura o Banco de Dados (SQL Server)
builder.Services.AddDbContext<AgendaContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexaoPadrao")
    )
);

// CONFIGURA O CORS (Resolve o erro "Failed to Fetch" do navegador)
builder.Services.AddCors(options =>
{
    options.AddPolicy("LiberarFront", policy =>
    {
        policy.AllowAnyOrigin()   // Permite que seu arquivo HTML/JS acesse a API
              .AllowAnyHeader()   // Permite qualquer cabeçalho de dados
              .AllowAnyMethod();  // Permite todos os métodos (GET, POST, PUT, DELETE)
    });
});

builder.Services.AddControllers();

// Configuração do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ==================================================
// 2. PIPELINE DE REQUISIÇÕES (Middlewares)
// ==================================================

// Configura o Swagger se estiver em ambiente de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ATENÇÃO: O CORS foi ativado aqui no início para liberar o acesso do Front-end
app.UseCors("LiberarFront");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();