using GraphQL.Api.Application;
using GraphQL.Api.GraphQL;
using GraphQL.Api.Infrastructure;
using HotChocolate.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure();

builder.Services.AddGraphQlServer();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGraphQL();
app.MapBananaCakePop("/graphql/ui");
app.MapGet("/", () => Results.Redirect("/graphql/ui"));

app.Run();
