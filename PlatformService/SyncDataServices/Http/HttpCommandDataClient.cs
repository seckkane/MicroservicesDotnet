using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using PlatformService.Dtos;

namespace PlatformService.SyncDataServices.Http
{
    public class HttpCommandDataClient : ICommandDataClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public HttpCommandDataClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration; // permet de lire l’URL de ton service
                                            // avec appsettings.json ou via des variables d’environnement
        }


        public async Task SendPlatformToCommand(PlatformReadDto plat)
        {
            var httpContent = new StringContent(
                JsonSerializer.Serialize(plat),
                Encoding.UTF8,
                "application/json");

            try
            {
                 //var response = await _httpClient.PostAsync($"http://localhost:6000/api/c/platforms/", httpContent); Local
                 //var response = await _httpClient.PostAsync("http://commandsservice:81/api/c/platforms/", httpContent); Docker
                 var response = await _httpClient.PostAsync("http://commands-clusterip-srv:80/api/c/platforms/", httpContent); // k8s
                 //var response = await _httpClient.PostAsync($"{_configuration["CommandService"]}", httpContent);

                if (response.IsSuccessStatusCode)
                    Console.WriteLine("--> Sync POST to CommandService was OK!");
                else
                    Console.WriteLine($"--> Sync POST NOT OK! StatusCode: {response.StatusCode}");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"--> Could not send synchronously: {ex.Message}");
            }

        }
    }
}