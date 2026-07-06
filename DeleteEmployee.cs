using BackEnd.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;

public class DeleteEmployee
{
    private readonly CosmosClient cosmosClient;
    private readonly Container _container;

    public DeleteEmployee(IConfiguration configuration)
    {
        cosmosClient = new CosmosClient(
            configuration["CosmosDb:Account"],
            configuration["CosmosDb:Key"]);

        var database = cosmosClient.GetDatabase("Employee");
        _container = database.GetContainer("Create");
    }

    [Function("DeleteEmployee")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete")]
        HttpRequestData req)
    {
        string id = System.Web.HttpUtility.ParseQueryString(req.Url.Query)["id"];

        await _container.DeleteItemAsync<Employee>(
            id,
            new PartitionKey(id));

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteStringAsync("Employee Deleted Successfully");

        return response;
    }
}