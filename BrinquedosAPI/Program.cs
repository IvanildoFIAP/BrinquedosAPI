using Microsoft.EntityFrameworkCore;
using BrinquedosAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Desabilitar validação de certificado SSL (necessário para Oracle FIAP)
builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureHttpsDefaults(httpsOptions =>
    {
        httpsOptions.ClientCertificateMode = Microsoft.AspNetCore.Server.Kestrel.Https.ClientCertificateMode.NoCertificate;
    });
});

builder.Services.AddControllers();

// Entity Framework Core - Oracle
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("DefaultConnection")));

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Brinquedos API",
        Version = "v1",
        Description = "API para gerenciamento de brinquedos infantis (até 14 anos) - FIAP TDS - Checkpoint 4",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Grupo TDS",
            Email = "grupo@fiap.com.br"
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Brinquedos API v1");
        c.RoutePrefix = string.Empty;
    });
}

// REMOVIDO app.UseHttpsRedirection() para evitar problemas de SSL no ambiente FIAP
app.UseAuthorization();
app.MapControllers();

// Garantir criação do banco na inicialização
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();

public partial class Program { }