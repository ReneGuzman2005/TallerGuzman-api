using asiastencias_api.DataBase;

using asiastencias_api.Routes;

using asiastencias_api.common.middleware;

using asiastencias_api.Common.PasswordHashService;
using asiastencias_api.Common.TokenService;


var builder = WebApplication.CreateBuilder(args);

// variables de entorno desde .env
DotNetEnv.Env.Load("credenciales.env");

builder.Services.AddSingleton<TokenService>(sp =>
	new TokenService(Environment.GetEnvironmentVariable("JWT_SECRET_KEY"))
);

builder.Services.AddSingleton<PasswordHashService>();

//mantiene conexion
VerificationDB.VeryficationConnection();

builder.Services.AddScoped<Idb, DB>();

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


var app = builder.Build();


// middlewares control de Exception
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<loggingMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

AppMapRoutes.RegisterAllRoutes(app);

app.Run();
