#:package Aspire.Hosting.AppHost@17.0.1
#:package Aspire.Hosting.Dotnet@17.0.1
#:package CommunityToolkit.Aspire.Hosting.k6@17.0.1-beta.1093
#:package Scalar.Aspire@1.5.0

using Scalar.Aspire;

var builder = DistributedApplication.CreateBuilder(args);

var apib = builder.AddDotnetProject("webapi-b", "./webapi_b.cs")
    ;

var apia = builder.AddDotnetProject("webapi-a", "./webapi_a.cs")
    .WithReference(apib)
    .WaitFor(apib)
    ;

builder.AddScalarApiReference()
    .WithApiReference(apia)
    .WithApiReference(apib)
    .WaitFor(apia)
    .WaitFor(apib)
    ;

builder.AddK6("load-tests")
    .WithExplicitStart()
    .WithBindMount("load-tests", "/load-tests", isReadOnly: true)
    .WithScript("/load-tests/main.js", virtualUsers: 50, duration: "2m")
    .WithReference(apia)
    .WithReference(apib)
    .WaitFor(apia)
    .WaitFor(apib)
    ;

builder.AddExecutable("bombardier-load-tests",
         "bombardier",
         ".",
         "-c", "50",
         "-d", "10s",
         "-l",
         ReferenceExpression.Create($"{apia.GetEndpoint("http")}/foo")
         )
    .WaitFor(apia)
    .WithExplicitStart()
    ;

await builder.Build().RunAsync();
