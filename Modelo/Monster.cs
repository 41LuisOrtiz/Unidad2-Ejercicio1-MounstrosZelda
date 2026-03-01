using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tarea1_Unidad2_ConexionAPI.Modelo
{
    internal class Monster
    {
        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;

        [JsonPropertyName("common_locations")]
        public List<string> CommonLocations { get; set; } = new List<string>();

        [JsonPropertyName("description")]
        public string Description { get; set; } = string.Empty;

        [JsonPropertyName("dlc")]
        public bool Dlc { get; set; }

        // Use JsonElement for drops to tolerate varied shapes (strings or objects)
        [JsonPropertyName("drops")]
        public List<JsonElement> Drops { get; set; } = new List<JsonElement>();

        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("image")] 
        public string Image { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
    }
}
