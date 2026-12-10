#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false
#:package AlefCarlos.AspNetCore.WebApi@*

var builder = WebApplication.CreateBuilder(args);

builder.AddWebApiDefaults();

builder.Services.AddHttpClient("api_b")
    .ConfigureHttpClient(client => client.BaseAddress = new Uri("https+http://webapi-b"));

var app = builder.Build();

app.UseHttpLogging();
app.UseProblemDetailsWithDefaults();

app.MapDefaultWebApiEndpoints();

app.MapGet("/foo", async (IHttpClientFactory factory) =>
{
    var client = factory.CreateClient("api_b");
    var response = await client.GetStringAsync("/bar");

    return TypedResults.Ok(response);
});

await app.RunAsync();