using asiastencias_api.DataBase;


var builder = WebApplication.CreateBuilder(args);

// Cargar variables de entorno desde el archivo .env (asegúrate que la ruta sea correcta)
DotNetEnv.Env.Load("credenciales.env");

// Mantener conexión
VerificationDB.VeryficationConnection();

builder.Services.AddScoped<Idb, DB>();

builder.Services.AddSingleton<CloudinaryService>();

builder.Services.AddProjectServices(builder.Configuration);

// Add services to the container.
builder.Services.AddControllers()
	.AddNewtonsoftJson(options =>
	{
		options.SerializerSettings.Converters.Add(new Newtonsoft.Json.Converters.StringEnumConverter());
	});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

/*
// Configura la URL para que escuche en todos los interfaces en el puerto 80
app.Urls.Clear();
app.Urls.Add("http://0.0.0.0:80");
// Mapear controladores (si usas API MVC)
app.MapControllers();

// Ruta simple para probar que la app responde
app.MapGet("/", () => "API asiastencias funcionando");
*/



// Middlewares
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<LoggingMiddleware>();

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
