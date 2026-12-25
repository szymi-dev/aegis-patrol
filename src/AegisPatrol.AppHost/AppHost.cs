var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("patrol-api", "../Patrol.Api/Patrol.Api.csproj");

builder.Build().Run();
