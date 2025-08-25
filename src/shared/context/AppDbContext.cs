using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ExamenCSharp.src.shared.context;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /* Configuraciones de entidades */
    /* // en esta parte deben de ir los DbSet de cada entidad, este es un ejemplo 
    // public DbSet<User> Users => Set<User>();
    public DbSet<Administrador> Administradors => Set<Administrador>();
    public DbSet<Altitud> Altitudes => Set<Altitud>();
    public DbSet<AtributoAgronomico> AtributosAgronomicos => Set<AtributoAgronomico>();
    public DbSet<CalidadAltitud> CalidadesAltitudes => Set<CalidadAltitud>();
    public DbSet<HistoriaGenetica> HistoriasGeneticas => Set<HistoriaGenetica>();
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Porte> Portes => Set<Porte>();
    public DbSet<Rendimiento> Rendimientos => Set<Rendimiento>();
    public DbSet<Resistencia> Resistencias => Set<Resistencia>();
    public DbSet<TamanioGrano> TamaniosGranos => Set<TamanioGrano>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<VariedadResistencia> VariedadResistencias => Set<VariedadResistencia>();
    public DbSet<Variedad> Variedades => Set<Variedad>();*/
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }    
}


/*dotnet add package Microsoft.EntityFrameworkCore
   dotnet add package Pomelo.EntityFrameworkCore.MySql --version 9.0.0-rc.1.efcore.9.0.0
   dotnet add package Microsoft.EntityFrameworkCore.Design
   dotnet add package Microsoft.Extensions.Configuration
   dotnet add package Microsoft.Extensions.Configuration.Json
   dotnet add package Microsoft.Extensions.Configuration.EnvironmentVariables*/
   // Para introducir las configuraciones