using GraphQL.Application;
using GraphQL.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure();

builder.Services.AddGraphQlServer();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGraphQL();
app.MapGet("/", () => Results.Redirect("/graphql"));

app.Run();
