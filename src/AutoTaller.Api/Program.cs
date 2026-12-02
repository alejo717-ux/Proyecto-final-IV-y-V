using AutoTaller.Api.Endpoints;
using AutoTaller.Api.Infraestructura;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AgregarServiciosBaseTaller(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AutoTaller Pro API",
        Version = "v1",
        Description = "API REST integrada para AutoTaller Pro (.NET 10)"
    });
});

var app = builder.Build();

app.UsarManejadorErroresGlobal();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(opciones =>
    {
        opciones.SwaggerEndpoint("/swagger/v1/swagger.json", "AutoTaller Pro API v1");
    });
}

app.UseHttpsRedirection();
app.UseCors(ConfigurarCors.NombrePolitica);
app.UseAuthentication();
app.UseAuthorization();

app.MapearEndpointsSalud();
app.MapearEndpointsAuth();
app.MapearEndpointsBitacora();

app.Run();
