var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.C>("c");

builder.Build().Run();
