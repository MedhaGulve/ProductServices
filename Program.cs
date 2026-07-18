using Consul;
using ProductServices.Models;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

var consulClient = new ConsulClient();
var serviceId = $"product-service-{Guid.NewGuid()}"; 

var registration = new AgentServiceRegistration() 
{
    ID = serviceId, 
    Name = "product-service",
    Address = "localhost",
    Port = 5002, 
    Tags = new[] { "v1" }
};

await consulClient.Agent.ServiceRegister(registration);
app.Lifetime.ApplicationStopping.Register(() => 
{
    consulClient.Agent.ServiceDeregister(serviceId).Wait(); 
});

List<Product> products = new() 
{
    new Product { Id = 1, Name = "Pen" }, 
    new Product { Id = 2, Name = "Notebook" }
};

app.Run();
