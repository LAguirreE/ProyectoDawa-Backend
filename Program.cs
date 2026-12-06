using GestionCursosApi.Services;

var configuracion = WebApplication.CreateBuilder(args);

configuracion.Services.AddControllers();
configuracion.Services.AddSingleton<CursoService>();
configuracion.Services.AddEndpointsApiExplorer();
configuracion.Services.AddSwaggerGen();

var aplicacion = configuracion.Build();

if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseSwagger();
    aplicacion.UseSwaggerUI();
}

aplicacion.UseHttpsRedirection();
aplicacion.MapControllers();
aplicacion.Run();
