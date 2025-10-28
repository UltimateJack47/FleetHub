using FleetHub.Mvc.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.ConfigureAppServices();

var app = builder.Build();

app.ConfigureApp();

app.Run();
