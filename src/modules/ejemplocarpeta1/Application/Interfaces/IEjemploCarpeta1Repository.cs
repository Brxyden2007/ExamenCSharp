using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamenCSharp.src.modules.ejemplocarpeta1.Domain.Entities;

namespace ExamenCSharp.src.modules.ejemplocarpeta1.Application.Interfaces
{
    public interface IEjemploCarpeta1Repository
    {
        // Aqui iran los metodos del repositorio
        // Ejemplo:
        Task<IEnumerable<string>> GetAllAsync();
        Task<string> GetByIdAsync(int id);
        void Add(string entity);
        void Update(string entity);
        void Delete(string entity);
        Task SaveAsync();

        // Ejemplo de otras cosas
        Task<IEnumerable<string>> FindByConditionAsync(Func<string, bool> predicate);
        /*Task<EjemploCarpeta1?> GetByEmailAsync(string email);
        Task<EjemploCarpeta1?> GetByEmailAndPasswordAsync(string email, string password);*/

    }
}