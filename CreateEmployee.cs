using BackEnd.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

public class CreateEmployee
{
    private readonly CosmosClient cosmosClient;
    private readonly Container _container;

    public CreateEmployee(IConfiguration configuration)
    {
        cosmosClient = new CosmosClient(
            configuration["CosmosDb:Account"],
            configuration["CosmosDb:Key"]);

        var database = cosmosClient.GetDatabase("Employee");
        _container = database.GetContainer("Create");
    }

    [Function("CreateEmployee")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post")]
        HttpRequestData req)
    {
        var employee = await req.ReadFromJsonAsync<Employee>();

        
        if (employee == null)
        {
            var response = req.CreateResponse(HttpStatusCode.BadRequest);
            await response.WriteStringAsync("Request body cannot be empty.");
            return response;
        }
        if (string.IsNullOrWhiteSpace(employee.id) ||
            string.IsNullOrWhiteSpace(employee.Name) ||
            string.IsNullOrWhiteSpace(employee.DOB) ||
            employee.Phone <= 0 ||
            string.IsNullOrWhiteSpace(employee.Email))
        {
            var response = req.CreateResponse(HttpStatusCode.BadRequest);
            await response.WriteStringAsync("All fields are mandatory.");
            return response;
        }
        DateTime dob;

        if (!DateTime.TryParseExact(
                employee.DOB,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dob))
        {
            var response = req.CreateResponse(HttpStatusCode.BadRequest);
            await response.WriteStringAsync("DOB must be in dd/MM/yyyy format.");
            return response;
        }
        DateTime today = DateTime.Today;

        int age = today.Year - dob.Year;

        if (dob.Date > today.AddYears(-age))
        {
            age--;
        }

        employee.Age = age;

        if (employee.Phone.ToString().Length != 10)
        {
            var response = req.CreateResponse(HttpStatusCode.BadRequest);
            await response.WriteStringAsync("Phone number must be exactly 10 digits.");
            return response;
        }
        string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        if (!Regex.IsMatch(employee.Email, emailPattern))
        {
            var response = req.CreateResponse(HttpStatusCode.BadRequest);
            await response.WriteStringAsync("Please enter a valid email address.");
            return response;
        }

        await _container.CreateItemAsync(
            employee,
            new PartitionKey(employee.id));

        var successResponse = req.CreateResponse(HttpStatusCode.Created);
        await successResponse.WriteAsJsonAsync(employee);

        return successResponse;
    }
}