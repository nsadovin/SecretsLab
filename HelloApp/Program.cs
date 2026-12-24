using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

// appsettings.json уже подключён автоматически.
// В Development AddUserSecrets тоже подключён автоматически.

var config = builder.Configuration;
var connStr = config.GetConnectionString("DefaultConnection");

Console.WriteLine($"Connection String: {connStr}");

var host = builder.Build();
await host.RunAsync();