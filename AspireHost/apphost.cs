using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var server = builder.AddProject<ProductGrpcServer>("server");
builder.AddProject<ProductGripcClient>("client").WaitFor(server);

builder.Build().Run();
