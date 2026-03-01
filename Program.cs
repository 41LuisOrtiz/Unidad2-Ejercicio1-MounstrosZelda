using System;
using System.Linq;
using System.Threading.Tasks;
using Tarea1_Unidad2_ConexionAPI.AppService;
using Tarea1_Unidad2_ConexionAPI.Modelo;

internal class Program
{
    private static async Task Main(string[] args)
    {
        // Luis Felipe Ortiz López # cuenta: 20231900242
        
        System.Console.WriteLine("Mounstros de The Legend Of Zelda Breath of the wild");
        System.Console.WriteLine("Obteniendo monstruos de la API...");
        var personajeService = new MonsterService();
        List<Monster> monsters = await personajeService.GetMonstersAsync();

        Console.WriteLine($"Monstruos encontrados: {monsters.Count}");

        

        foreach (var m in monsters.Take(10))
        {
            Console.WriteLine(m.Name);
        }
    }
}
