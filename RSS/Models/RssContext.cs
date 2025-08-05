using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RSS.Models;

public partial class RssContext : DbContext
{
    public RssContext()
    {
    }

    public RssContext(DbContextOptions<RssContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Scan> Scans { get; set; }

    public virtual DbSet<ScanType> ScanTypes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=JASSER\\SQLEXPRESS;Database=RSS;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Scan>(entity =>
        {
            entity.ToTable("Scan");

            entity.Property(e => e.EndDatetime).HasColumnType("datetime");
            entity.Property(e => e.Result)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.StartDatetime).HasColumnType("datetime");
            entity.Property(e => e.Summary)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.UsedCommand)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.ScanType).WithMany(p => p.Scans)
                .HasForeignKey(d => d.ScanTypeId)
                .HasConstraintName("FK_Scan_ScanType");
        });

        modelBuilder.Entity<ScanType>(entity =>
        {
            entity.ToTable("ScanType");

            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.AccessKey).HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.JoiningDate).HasColumnType("datetime");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
