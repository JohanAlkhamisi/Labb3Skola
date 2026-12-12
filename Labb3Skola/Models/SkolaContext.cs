#nullable disable
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Labb3Skola.Models;

public partial class SkolaContext : DbContext
{
    public SkolaContext()
    {
    }

    public SkolaContext(DbContextOptions<SkolaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Betyg> Betygs { get; set; }

    public virtual DbSet<Elever> Elevers { get; set; }

    public virtual DbSet<Klasser> Klassers { get; set; }

    public virtual DbSet<Kurser> Kursers { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-C6P4B6I;Initial Catalog=Skola;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Betyg>(entity =>
        {
            entity.HasKey(e => e.BetygId).HasName("PK__Betyg__E90ED1A8C0C163AB");

            entity.ToTable("Betyg");

            entity.Property(e => e.BetygId).ValueGeneratedNever();
            entity.Property(e => e.Betygsdatum).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Betygsvarde)
                .IsRequired()
                .HasMaxLength(1);

            entity.HasOne(d => d.Elev).WithMany(p => p.Betygs)
                .HasForeignKey(d => d.ElevId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Betyg__ElevId__5AEE82B9");

            entity.HasOne(d => d.Kurs).WithMany(p => p.Betygs)
                .HasForeignKey(d => d.KursId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Betyg__KursId__5BE2A6F2");

            entity.HasOne(d => d.Larare).WithMany(p => p.Betygs)
                .HasForeignKey(d => d.LarareId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Betyg__LarareId__5CD6CB2B");
        });

        modelBuilder.Entity<Elever>(entity =>
        {
            entity.HasKey(e => e.ElevId).HasName("PK__Elever__4AE80D6351AD6484");

            entity.ToTable("Elever");

            entity.Property(e => e.ElevId).ValueGeneratedNever();
            entity.Property(e => e.Efternamn)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Fornamn)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.Personnummer)
                .IsRequired()
                .HasMaxLength(13);

            entity.HasOne(d => d.Klass).WithMany(p => p.Elevers)
                .HasForeignKey(d => d.KlassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Elever__KlassId__59FA5E80");
        });

        modelBuilder.Entity<Klasser>(entity =>
        {
            entity.HasKey(e => e.KlassId).HasName("PK__Klasser__CF47A62DC66548ED");

            entity.ToTable("Klasser");

            entity.Property(e => e.KlassId).ValueGeneratedNever();
            entity.Property(e => e.Klassnamn).HasMaxLength(50);

            entity.HasOne(d => d.AnsvarigLarare).WithMany(p => p.Klassers)
                .HasForeignKey(d => d.AnsvarigLarareId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Klasser__Ansvari__4D94879B");
        });

        modelBuilder.Entity<Kurser>(entity =>
        {
            entity.HasKey(e => e.KursId).HasName("PK__Kurser__BCCFFFDB32E8FAA1");

            entity.ToTable("Kurser");

            entity.Property(e => e.KursId).ValueGeneratedNever();
            entity.Property(e => e.Kursnamn)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.PersonalId).HasName("PK__Personal__283437F307B7827E");

            entity.ToTable("Personal");

            entity.Property(e => e.PersonalId).ValueGeneratedNever();
            entity.Property(e => e.Befattning)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Efternamn)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Fornamn)
                .IsRequired()
                .HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}