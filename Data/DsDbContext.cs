using DS0.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;

namespace DS0.Data;

public partial class DsDbContext : DbContext
{
    public DsDbContext()
    {
    }

    public DsDbContext(DbContextOptions<DsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cargo> Cargos { get; set; }

    public virtual DbSet<CargoTipe> CargoTipes { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Courier> Couriers { get; set; }

    public virtual DbSet<Departure> Departures { get; set; }

    public virtual DbSet<Manager> Managers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Rate> Rates { get; set; }

    public virtual DbSet<Transport> Transports { get; set; }

    public virtual DbSet<TransportTipe> TransportTipes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=LAPTOP-DRVF74P1\\SQLEXPRESS;Database=DS;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cargo>(entity =>
        {
            entity.ToTable("Cargo");

            entity.Property(e => e.CargoTipeId).HasColumnName("cargo_tipe_id");
            entity.Property(e => e.Description)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.Volume).HasColumnName("volume");
            entity.Property(e => e.Weight).HasColumnName("weight");

            entity.HasOne(d => d.CargoTipe).WithMany(p => p.Cargos)
                .HasForeignKey(d => d.CargoTipeId)
                .HasConstraintName("FK_Cargo_Cargo_tipe1");

            entity.HasOne(d => d.Order).WithMany(p => p.Cargos)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK_Cargo_Order");
        });

        modelBuilder.Entity<CargoTipe>(entity =>
        {
            entity.ToTable("Cargo_tipe");

            entity.Property(e => e.Description)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.SpecialConditions)
                .IsUnicode(false)
                .HasColumnName("special_conditions");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("Client");

            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.Discount).HasColumnName("discount");
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("login");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("phone");

            entity.HasOne(d => d.Manager).WithMany(p => p.Clients)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK_Client_Manager");
        });

        modelBuilder.Entity<Courier>(entity =>
        {
            entity.ToTable("Courier");

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("login");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.Salary).HasColumnName("salary");
        });

        modelBuilder.Entity<Departure>(entity =>
        {
            entity.ToTable("Departure");

            entity.Property(e => e.CourierId).HasColumnName("courier_id");
            entity.Property(e => e.Distance).HasColumnName("distance");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("status");
            entity.Property(e => e.TimeOver)
                .HasColumnType("datetime")
                .HasColumnName("time_over");
            entity.Property(e => e.TimeStart)
                .HasColumnType("datetime")
                .HasColumnName("time_start");
            entity.Property(e => e.TransportId).HasColumnName("transport_id");

            entity.HasOne(d => d.Courier).WithMany(p => p.Departures)
                .HasForeignKey(d => d.CourierId)
                .HasConstraintName("FK_Departure_Courier");

            entity.HasOne(d => d.Transport).WithMany(p => p.Departures)
                .HasForeignKey(d => d.TransportId)
                .HasConstraintName("FK_Departure_Transport");
        });

        modelBuilder.Entity<Manager>(entity =>
        {
            entity.ToTable("Manager");

            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("login");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("password");
            entity.Property(e => e.Salary).HasColumnName("salary");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Order");

            entity.Property(e => e.AddressFrom)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("address_from");
            entity.Property(e => e.AddressTo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("address_to");
            entity.Property(e => e.ClientId).HasColumnName("client_id");
            entity.Property(e => e.Cost).HasColumnName("cost");
            entity.Property(e => e.Date).HasColumnName("date");
            entity.Property(e => e.DeliveryTipe)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("delivery_tipe");
            entity.Property(e => e.DepartureId).HasColumnName("departure_id");
            entity.Property(e => e.RateId).HasColumnName("rate_id");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("status");
            entity.Property(e => e.TimeOver)
                .HasColumnType("datetime")
                .HasColumnName("time_over");
            entity.Property(e => e.TimeStart)
                .HasColumnType("datetime")
                .HasColumnName("time_start");

            entity.HasOne(d => d.Client).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("FK_Order_Client");

            entity.HasOne(d => d.Departure).WithMany(p => p.Orders)
                .HasForeignKey(d => d.DepartureId)
                .HasConstraintName("FK_Order_Departure");

            entity.HasOne(d => d.Rate).WithMany(p => p.Orders)
                .HasForeignKey(d => d.RateId)
                .HasConstraintName("FK_Order_Rate");
        });

        modelBuilder.Entity<Rate>(entity =>
        {
            entity.ToTable("Rate");

            entity.Property(e => e.Description)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Ratio).HasColumnName("ratio");
        });

        modelBuilder.Entity<Transport>(entity =>
        {
            entity.ToTable("Transport");

            entity.Property(e => e.IsAviable)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("is_aviable");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.RegistrationNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("registration_number");
            entity.Property(e => e.TransportTipeId).HasColumnName("transport_tipe_id");

            entity.HasOne(d => d.TransportTipe).WithMany(p => p.Transports)
                .HasForeignKey(d => d.TransportTipeId)
                .HasConstraintName("FK_Transport_Transport_tipe");
        });

        modelBuilder.Entity<TransportTipe>(entity =>
        {
            entity.ToTable("Transport_tipe");

            entity.Property(e => e.Capacity).HasColumnName("capacity");
            entity.Property(e => e.Description)
                .IsUnicode(false)
                .HasColumnName("description");
            entity.Property(e => e.Model)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("model");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
