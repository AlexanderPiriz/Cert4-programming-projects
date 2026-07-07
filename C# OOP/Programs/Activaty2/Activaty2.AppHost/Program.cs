var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.Activaty2_ApiService>("apiservice");

builder.AddProject<Projects.Activaty2_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
