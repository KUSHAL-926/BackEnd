using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Services
{
    public class EmployeeServices
    {
        private readonly Container _container;

        public EmployeeServices(IConfiguration configuration)
        {
            CosmosClient client = new CosmosClient(
                configuration["CosmosDb:ConnectionString"]);

            _container = client.GetContainer(
                configuration["CosmosDb:DatabaseName"],
                configuration["CosmosDb:ContainerName"]);
        }
    }
}
