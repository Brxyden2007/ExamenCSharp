using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenCSharp.src.modules.ejemplocarpeta1.Domain.Entities
{
    public class EjemploCarpeta1
    {
        // Aqui iran los atributos y relaciones
        // Ejemplo:
        public int Id { get; set; }
        public string Data { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}