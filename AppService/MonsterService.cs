using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using Tarea1_Unidad2_ConexionAPI.Modelo;
using System.Linq;
using System.Threading.Tasks;

namespace Tarea1_Unidad2_ConexionAPI.AppService
{
    internal class MonsterService
    {
        private readonly HttpClient _httpClient;

        public MonsterService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = 
                new Uri("https://botw-compendium.herokuapp.com/api/v3/");
        }

        public async Task<List<Monster>> GetMonstersAsync()
        {
            try
            {
                HttpResponseMessage httpResponse =
                    await _httpClient.GetAsync("compendium/category/monsters");

                

                if (!httpResponse.IsSuccessStatusCode)
                {
                    System.Console.WriteLine($"Error: {httpResponse.StatusCode}");
                    return new List<Monster>();
                }

                var apiResponse =
                    await httpResponse.Content.ReadFromJsonAsync<ApiResponse>();

                // pruuebs
                //var raw = await httpResponse.Content.ReadAsStringAsync();
                //Console.WriteLine(raw);

                if (apiResponse?.Data == null)
                {
                    System.Console.WriteLine("Error: No se pudo deserializar la respuesta o no contiene 'data'.");
                    return new List<Monster>();
                }

                List<Monster> mounstro = apiResponse.Data.ToList();
                System.Console.WriteLine("Monstruos obtenidos exitosamente.");
                return mounstro;

            }
            catch (Exception ex)
            {
                System.Console.WriteLine("Error al obtener los monstruos:");
                Console.WriteLine(ex.Message);
                return new List<Monster>();
            }
        }
    }
}
