using BackEnd.Models;
using BackEnd.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Text.Json;

namespace BackEnd
{
    public class Update
    {
        private readonly CosmosClient Client;
        private readonly Container _container;

        public Update(IConfiguration configuration)
        {
            Client  = new CosmosClient(
                configuration["CosmosDb:Account"],
                configuration["CosmosDb:Key"]);

            var database = Client.GetDatabase("Employee");
            _container = database.GetContainer("Create");
        }

        [Function("UpdateEmployee")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "put")]
            HttpRequestData req)
        {
            
            var employee = await req.ReadFromJsonAsync<Employee>();



            await _container.ReplaceItemAsync(
    employee,
    employee.id,
    new PartitionKey(employee.id));

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(employee);

            return response;
        }
    }
}