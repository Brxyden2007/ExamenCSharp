using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamenCSharp.src.modules.ejemplocarpeta1.Application.Interfaces;
using ExamenCSharp.src.shared.context;

namespace ExamenCSharp.src.modules.ejemplocarpeta1.Infrastructure.Repositories;

public class EjemploCarpeta1Repository : IEjemploCarpeta1Repository
{
    // Aqui iran los repositorios del sistema
    // Ejemplo:
    private readonly AppDbContext _context;
    public EjemploCarpeta1Repository(AppDbContext context)
    {
        _context = context;
    }
    public Task<IEnumerable<string>> GetAllAsync()
    {
        throw new NotImplementedException();
    }
    public Task<string> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }
    public void Add(string entity)
    {
        throw new NotImplementedException();
    }
    public void Update(string entity)
    {
        throw new NotImplementedException();
    }
    public void Delete(string entity)
    {
        throw new NotImplementedException();
    }
    public Task SaveAsync()
    {
        throw new NotImplementedException();
    }
    public Task<IEnumerable<string>> FindByConditionAsync(Func<string, bool> predicate)
    {
        throw new NotImplementedException();
    }
    
}