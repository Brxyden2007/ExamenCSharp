using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenCSharp.src.ui
{
    public class MenuPrincipal
    {
        // Cosas de prueba que nos podran servir:
        /*private async Task<Administrador?> RealizarLoginAdministrador()
    {
        Console.Clear();
        Console.WriteLine("🔐 Login ADMINISTRADOR");
        Console.Write("Email: ");
        string email = Console.ReadLine()!;
        Console.Write("Contraseña: ");
        string password = LeerPassword();

        try
        {
            bool loginExitoso = await _administradorService.LoginAdministradorAsync(email, password);
            
            if (loginExitoso)
            {
                var admin = await _context.Administradors
                    .Include(a => a.Persona)
                    .FirstOrDefaultAsync(a => a.Email == email);
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✅ Inicio de sesión exitoso.");
                Console.ResetColor();
                Thread.Sleep(1000);
                return admin;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n❌ Email o contraseña incorrectos.");
                Console.ResetColor();
                Console.ReadKey();
                return null;
            }
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n❌ Error: {ex.Message}");
            Console.ResetColor();
            Console.ReadKey();
            return null;
        }
    }*/
    }
}