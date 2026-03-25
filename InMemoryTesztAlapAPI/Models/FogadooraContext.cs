using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace InMemoryTesztAlapAPI.Models;

public partial class FogadooraContext : DbContext
{
    public FogadooraContext()
    {
    }

    public FogadooraContext(DbContextOptions<FogadooraContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Talalkozo> Talalkozos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Talalkozo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("talalkozo");

            entity.Property(e => e.Id).HasColumnType("int(11)");
            entity.Property(e => e.Helyszin).HasMaxLength(256);
            entity.Property(e => e.Hossz).HasColumnType("int(11)");
            entity.Property(e => e.Kezdes).HasColumnType("datetime");
            entity.Property(e => e.Megnevezes).HasMaxLength(256);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
