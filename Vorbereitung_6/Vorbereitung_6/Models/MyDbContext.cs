using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Vorbereitung_6.Models;

public partial class MyDbContext : DbContext
{
    public MyDbContext()
    {
    }

    public MyDbContext(DbContextOptions<MyDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Konzert> Konzerts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=KonzertDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Konzert>(entity =>
        {
            entity.HasKey(e => e.KonzertId).HasName("PK__Konzert__D1834B620D12B53B");

            entity.ToTable("Konzert");

            entity.Property(e => e.KonzertId).HasColumnName("KonzertID");
            entity.Property(e => e.Kuenstler)
                .HasMaxLength(80)
                .IsUnicode(false);
            entity.Property(e => e.Ort)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.TicketPreisChf)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("TicketPreisCHF");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
