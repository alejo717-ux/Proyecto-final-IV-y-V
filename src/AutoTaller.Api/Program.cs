using AutoTaller.Api.Endpoints;
using AutoTaller.Api.Infraestructura;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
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
        Description = "API REST integrada para AutoTaller Pro (.NET 10) - LITE-2"
    });

    opciones.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el token JWT así: Bearer {tu_token}"
    });

    opciones.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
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

app.MapearEndpointsAuth();
app.MapearEndpointsBitacora();
app.MapearEndpointsReportes();

// Líneas comentadas para evitar choques en Git con E2, E3 y E4:
// app.MapearEndpointsClientes();
// app.MapearEndpointsVehiculos();
// app.MapearEndpointsServicios();
// app.MapearEndpointsRepuestos();
// app.MapearEndpointsAlertas();
// app.MapearEndpointsOrdenes();

app.Run();
