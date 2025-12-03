# TCP Load Balancer
This is a Layer 4 TCP Load Balancer written in C# using .NET 10.

## Features
- TCP traffic from multiple clients
- Distributes traffic across multiple backend services using round robin
- Actively checks health of backends, taking them offline if they become unavailable

## Future Improvements
- UDP Support
- Additional load balancing strategies (least connections)
- Dedicated logger instead of Console.WriteLine
