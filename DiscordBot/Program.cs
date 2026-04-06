#region
using Microsoft.Extensions.Hosting;
using NetCord.Hosting.Gateway;
using NetCord.Hosting.Services;
using NetCord.Hosting.Services.ApplicationCommands;
#endregion

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDiscordGateway().AddApplicationCommands();

IHost host = builder.Build();

// // Add commands using minimal APIs
// host.AddSlashCommand("ping", "Ping!", () => "Pong!");
// host.AddUserCommand("Username", (User user) => user.Username);
// host.AddMessageCommand("Length", (RestMessage message) => message.Content.Length.ToString());

// Add commands from modules
host.AddModules(typeof(StartupModule).Assembly);

await host.RunAsync();
