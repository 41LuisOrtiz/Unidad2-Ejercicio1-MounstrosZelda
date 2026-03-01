using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Tarea1_Unidad2_ConexionAPI.Modelo
{
    internal class ApiResponse
    {
        [JsonPropertyName("data")]
        public List<Monster>? Data { get; set; }
    }
}
