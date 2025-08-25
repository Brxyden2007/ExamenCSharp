using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamenCSharp.src.modules.ejemplocarpeta1.Application.Services;

namespace ExamenCSharp.src.modules.ejemplocarpeta1.UI;
    public class MenuEjemploCarpeta1
    {
        // Aqui iran los metodos del menu
        // Ejemplo:
        private readonly EjemploCarpeta1Service _carpetaService;
        public MenuEjemploCarpeta1(EjemploCarpeta1Service carpetaService) => _carpetaService = carpetaService;    
        public async Task MostrarMenu()
        {
            Console.WriteLine("=== Menú Ejemplo Carpeta 1 ===");
            Console.WriteLine("1. Agregar una Data");
            Console.WriteLine("2. Opción 2");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine() ?? "";
            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Has seleccionado la Agregar una Data");
                    try
                    {
                        Console.Write("Ingrese la data a agregar: ");
                        string Data = Console.ReadLine() ?? "";
                    // Aquí llamarías al servicio para agregar la data
                    // Simula la llamada al servicio
                    await _carpetaService.RegistrarEjemploCarpeta1Async(Data);
                        Console.WriteLine($"✅ Data '{Data}' agregada correctamente.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"❌ Error al agregar la data: {ex.Message}");
                    }
                    break;
                case "2":
                    Console.WriteLine("Has seleccionado la Opción 2");
                    await Task.Delay(500); // Simula alguna operación asíncrona
                    break;
                case "3":
                    Console.WriteLine("Saliendo del menú...");
                    await Task.Delay(500);
                    break;
                default:
                    Console.WriteLine("Opción no válida, intente de nuevo.");
                    await Task.Delay(500);
                    break;
            }
        }
        // Usado del proyecto pasado:
        /* private readonly AdministradorService _adminService;
    public MenuAdministradores(AdministradorService adminService) =>_adminService = adminService;
    public async Task RegistrarAdministradorAsync()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine() ?? "";

        Console.Write("Apellido: ");
        string apellido = Console.ReadLine() ?? "";

        Console.Write("Edad: ");
        int edad = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Nacionalidad: ");
        string nacionalidad = Console.ReadLine() ?? "";

        Console.Write("Documento de identidad: ");
        int documento = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Género: ");
        string genero = Console.ReadLine() ?? "";

        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Contraseña: ");
        string password = LeerPassword();

        await _adminService.RegistrarAdministradorAsync(
            nombre, apellido, edad, nacionalidad, documento, genero, email, password
        );

        Console.WriteLine("✅ Administrador registrado correctamente.");
    }

    private string LeerPassword()
    {
        string pass = "";
        ConsoleKey key;
        do
        {
            var keyInfo = Console.ReadKey(intercept: true);
            key = keyInfo.Key;

            if (key == ConsoleKey.Backspace && pass.Length > 0)
            {
                pass = pass[0..^1];
                Console.Write("\b \b");
            }
            else if (!char.IsControl(keyInfo.KeyChar))
            {
                pass += keyInfo.KeyChar;
                Console.Write("*");
            }
        } while (key != ConsoleKey.Enter);
        Console.WriteLine();
        return pass;
    }
    public async Task LoginAdministradorAsync()
    {
        Console.Write("Email: ");
        string email = Console.ReadLine() ?? "";

        Console.Write("Contraseña: ");
        string password = LeerPassword();

        bool loginOk = await _adminService.LoginAdministradorAsync(email, password);

        if (loginOk)
            Console.WriteLine("✅ Login exitoso, bienvenido administrador!");
        else
            Console.WriteLine("❌ Credenciales incorrectas.");
    }*/   
    }