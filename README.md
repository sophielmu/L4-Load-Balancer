# TCP Load Balancer
This is a Layer 4 TCP Load Balancer written in C# using .NET 10.

## Features
- TCP traffic from multiple clients
- Distributes traffic across multiple backend services using round robin
- Actively checks health of backends, taking them offline if they become unavailable

## Quickstart
Prerequisites: .NET 10 SDK installed.

- Build the solution:
  `dotnet build`

- Run the application (from repository root):
  `dotnet run --project L4LoadBalancer`

- Run unit tests:
  `dotnet test`

- Stop the running application:
  Press `Ctrl+C` (sends cancellation token to services)

Configuration:
- Backend endpoints and health-check interval are configured in `Program.cs` (the composition root). Edit the `ipEndpoints` list or health-check interval to customise.

## Future Improvements
- UDP Support
- Additional load balancing strategies (least connections)
- Add concurrency limits in TcpBalancer for better application stability
- Additional unit and integration tests for Proxy component
- Dedicated logger instead of Console.WriteLine
- Move config to a config file
