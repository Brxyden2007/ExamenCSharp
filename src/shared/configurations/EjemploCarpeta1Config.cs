using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamenCSharp.src.modules.ejemplocarpeta1.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamenCSharp.src.shared.configurations
{
    public class EjemploCarpeta1Config : IEntityTypeConfiguration<EjemploCarpeta1>
    {
        // Aqui iran los builders de las entidades
        // Ejemplo:
        public void Configure(EntityTypeBuilder<EjemploCarpeta1> builder)
        {
            builder.ToTable("ejemplo_carpeta1"); // nombre real en MySQL

            builder.HasKey(ad => ad.Id);
            builder.Property(ad => ad.Id)
            .HasColumnName("id_ejemplo_carpeta1");

            builder.Property(ad => ad.Data)
                .IsRequired()
                .HasMaxLength(255)
                .HasColumnName("data");

            builder.Property(ad => ad.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnName("created_at");

            builder.Property(ad => ad.UpdatedAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP")
                .HasColumnName("updated_at");

                    
            // nombre real en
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