using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace MDiscretas.Models.Entities;

public partial class EjerciciosContext : DbContext
{
    public EjerciciosContext()
    {
    }

    public EjerciciosContext(DbContextOptions<EjerciciosContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Conversion> Conversion { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;database=ejercicios;password=root;port=3306", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.36-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Conversion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("conversion");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nconvertido)
                .HasMaxLength(255)
                .HasColumnName("nconvertido");
            entity.Property(e => e.Ndecimal).HasColumnName("ndecimal");
            entity.Property(e => e.Tipoconversion)
                .HasMaxLength(50)
                .HasColumnName("tipoconversion");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
