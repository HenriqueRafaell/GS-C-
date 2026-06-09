using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

// API REST - porta 5001
var apiService = builder.AddProject<Projects.ProjetoGS_ApiService>("apiservice")
    .WithHttpEndpoint(port: 5001, name: "http");

// Front-end MVC - porta 5002
// WithReference injeta a URL da API automaticamente via service discovery
builder.AddProject<Projects.ProjetoGS_Web>("webfrontend")
    .WithHttpEndpoint(port: 5002, name: "http")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
