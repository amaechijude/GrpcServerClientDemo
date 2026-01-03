using System.ComponentModel.DataAnnotations;
using Grpc.Net.Client;
using Microsoft.AspNetCore.Mvc;
using ProductGripcClient;
using ProductGrpcServer;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddValidation();

// Add grpc client
builder.Services.AddGrpcClient<ProductRpc.ProductRpcClient>(client =>
{
    client.Address = new Uri("http://localhost:5225");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseRouting();
app.UseHttpsRedirection();

app.MapControllers();
app.Run();
