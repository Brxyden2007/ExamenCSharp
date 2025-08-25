using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenCSharp.src.modules.ejemplocarpeta1.Application.Interfaces
{
    public interface IEjemploCarpeta1Service
    {
        // Aqui iran metodos de servicio:
        // Ejemplo:

        Task RegistrarEjemploCarpeta1Async(string data);
        Task<IEnumerable<string>> ObtenerTodosEjemploCarpeta1Async();
        Task<string> ObtenerEjemploCarpeta1PorIdAsync(int id);
        Task ActualizarEjemploCarpeta1Async(int id, string data);
        Task EliminarEjemploCarpeta1Async(int id);   
    }
}