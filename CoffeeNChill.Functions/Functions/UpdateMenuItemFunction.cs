using CoffeeNChill.Functions.DTOs;
using CoffeeNChill.Functions.Interface;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace CoffeeNChill.Functions.Functions
{
    public class UpdateMenuItemFunction
    {
        private readonly ITableStorageService _tableStorageService;
        private readonly ILogger<UpdateMenuItemFunction> _logger;

        public UpdateMenuItemFunction(
            ITableStorageService tableStorageService,
            ILogger<UpdateMenuItemFunction> logger)
        {
            _tableStorageService = tableStorageService;
            _logger = logger;
        }

        [Function("UpdateMenuItem")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(
                AuthorizationLevel.Function,
                "put",
                Route = "menuitems/{category}/{sku}")]
            HttpRequestData req,
            string category,
            string sku)
        {
            _logger.LogInformation(
                "Updating menu item. Category: {Category}, SKU: {SKU}",
                category,
                sku);

            try
            {
                var request =
                    await JsonSerializer.DeserializeAsync<UpdateMenuItemRequest>(
                        req.Body,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (request == null)
                {
                    var badRequest =
                        req.CreateResponse(HttpStatusCode.BadRequest);

                    await badRequest.WriteStringAsync("Invalid request body.");

                    return badRequest;
                }

                var updatedMenuItem =
                    await _tableStorageService.UpdateMenuItemAsync(
                        category,
                        sku,
                        request);

                if (updatedMenuItem == null)
                {
                    var notFound =
                        req.CreateResponse(HttpStatusCode.NotFound);

                    await notFound.WriteStringAsync("Menu item not found.");

                    return notFound;
                }

                var response =
                    req.CreateResponse(HttpStatusCode.OK);

                await response.WriteAsJsonAsync(updatedMenuItem);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating menu item.");

                var response =
                    req.CreateResponse(HttpStatusCode.InternalServerError);

                await response.WriteStringAsync(
                    "An error occurred while updating the menu item.");

                return response;
            }
        }
    }
}