using BackEnd.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;

public class GetEmployee
{
    private readonly CosmosClient cosmosClient;
    private readonly Container _container;

    public GetEmployee(IConfiguration configuration)
    {
        cosmosClient = new CosmosClient(
            configuration["CosmosDb:Account"],
            configuration["CosmosDb:Key"]);

        var database = cosmosClient.GetDatabase("Employee");
        _container = database.GetContainer("Create");
    }

    [Function("GetEmployee")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get")]
        HttpRequestData req)
    { 
        var iterator = _container.GetItemQueryIterator<Employee>(
    new QueryDefinition("SELECT * FROM c"));

        List<Employee> employees = new();

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            employees.AddRange(response);
        }

        var result = req.CreateResponse(HttpStatusCode.OK);
        await result.WriteAsJsonAsync(employees);

        return result;
    }
}