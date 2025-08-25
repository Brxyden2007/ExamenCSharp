using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamenCSharp.src.modules.ejemplocarpeta2.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamenCSharp.src.shared.configurations
{
    public class EjemploCarpeta2Config : IEntityTypeConfiguration<EjemploCarpeta2>
    {
        public void Configure(EntityTypeBuilder<EjemploCarpeta2> builder)
        {
            builder.ToTable("ejemplo_carpeta2"); // nombre real en MySQL

            // Aqui iran los atributos y relaciones
            
            /*builder.HasKey(ad => ad.Id);

            builder.Property(ad => ad.Id)
            .HasColumnName("id_administradores") // nombre real en MySQL
            .ValueGeneratedOnAdd();

            builder.Property(ad => ad.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(ad => ad.Apellido)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(ad => ad.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(ad => ad.PasswordHash)
                .HasColumnName("password_hash")
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(ad => ad.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne(ad => ad.Persona)
                .WithOne(pe => pe.Administrador)
                .HasForeignKey<EjemploCarpeta1>(ad => ad.Id);*/
        }
    }
}