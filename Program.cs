using ExamenCSharp.src.modules.ejemplocarpeta1.Application.Services;
using ExamenCSharp.src.modules.ejemplocarpeta1.Domain.Entities;
using ExamenCSharp.src.modules.ejemplocarpeta1.UI;
using ExamenCSharp.src.shared.helpers;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var context = DbContextFactory.Create();
        var carpetaService = new EjemploCarpeta1Service(context);
        var ejemploCarpeta1 = new MenuEjemploCarpeta1(carpetaService);
        await ejemploCarpeta1.MostrarMenu();

    }
}