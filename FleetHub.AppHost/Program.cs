var builder = DistributedApplication.CreateBuilder(args);

var mainDbPassword = builder.AddParameter("postgres-password");

var postgres = builder.AddPostgres("fleet-hub-db", password: mainDbPassword, port: 5432)
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent)
    .AddDatabase("fleethub");

var mainApi = builder.AddProject<Projects.FleetHub_Mvc>("fleethub-mvc")
    .WithReference(postgres)
    .WaitFor(postgres);

builder.Build().Run();
