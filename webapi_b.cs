#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package AlefCarlos.AspNetCore.WebApi@*

var builder = WebApplication.CreateBuilder(args);

builder.AddWebApiDefaults();

var app = builder.Build();

app.UseHttpLogging();
app.UseProblemDetailsWithDefaults();

app.MapDefaultWebApiEndpoints();

app.MapGet("/bar", () => TypedResults.Ok("bar"));

await app.RunAsync();