using asiastencias_api.DataBase;

using asiastencias_api.common.middleware;

using asiastencias_api.Src.Module;

var builder = WebApplication.CreateBuilder(args);

// Cargar variables de entorno desde el archivo .env (asegúrate que la ruta sea correcta)
DotNetEnv.Env.Load("credenciales.env");

// Mantener conexión
VerificationDB.VeryficationConnection();

builder.Services.AddScoped<Idb, DB>();
builder.Services.AddAccountsModule(builder.Configuration);

// Add services to the container.
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middlewares
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<loggingMiddleware>();

// Swagger UI solo en desarrollo
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
