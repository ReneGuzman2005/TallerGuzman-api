//clase globales

//para contorol de injection
global using asiastencias_api.Src.Module;

//Clases reservadas[http(peticiones)]
global using Microsoft.AspNetCore.Mvc;

//Validaroes
global using asiastencias_api.Common.Validators;
global using System.ComponentModel.DataAnnotations;

//Helpers(control de errores)
global using asiastencias_api.Common.Helpers;

//respuestas de peticiones
global using asiastencias_api.Common.Response;

//control de exepciones
global using asiastencias_api.Common.Middleware;

//operaciones de rendimiento (CRUD)
global using Dapper;

// para variables con tipo de formato  
global using Microsoft.AspNetCore.Http;
global using System.Data;

// para las injecciones 
global using Microsoft.Extensions.DependencyInjection;
global using Microsoft.Extensions.Configuration;