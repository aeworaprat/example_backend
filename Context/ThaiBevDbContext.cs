using System;
using System.Collections.Generic;
using ItemService.Models;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace ItemService.Context;

public partial class ThaiBevDbContext : DbContext
{
    public ThaiBevDbContext()
    {
    }

    public ThaiBevDbContext(DbContextOptions<ThaiBevDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<item> items { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb3_general_ci")
            .HasCharSet("utf8mb3");

        modelBuilder.Entity<item>(entity =>
        {
            entity.HasKey(e => e.item_id).HasName("PRIMARY");

            entity.ToTable("item");

            entity.Property(e => e.item_id).ValueGeneratedNever();
            entity.Property(e => e.date_create).HasColumnType("datetime");
            entity.Property(e => e.date_update).HasColumnType("datetime");
            entity.Property(e => e.name).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
