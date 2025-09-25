using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Malyshkins_beauty.Data.Models;

public partial class ManikContext : DbContext
{
    public ManikContext()
    {
    }

    public ManikContext(DbContextOptions<ManikContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CatalogService> CatalogServices { get; set; }

    public virtual DbSet<CategoryService> CategoryServices { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<Statusorder> Statusorders { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;password=9sQecrJCyhh;database=manik", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.32-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<CatalogService>(entity =>
        {
            entity.HasKey(e => e.IdcatalogServices).HasName("PRIMARY");

            entity.ToTable("catalog_services");

            entity.HasIndex(e => e.IdOrder, "Fk_IdOrder_idx");

            entity.HasIndex(e => e.IdService, "Fk_IdService_idx");

            entity.Property(e => e.IdcatalogServices).HasColumnName("idcatalog_services");
            entity.Property(e => e.IdOrder).HasColumnName("idOrder");
            entity.Property(e => e.IdService).HasColumnName("idService");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.CatalogServices)
                .HasForeignKey(d => d.IdOrder)
                .HasConstraintName("Fk_IdOrder");

            entity.HasOne(d => d.IdServiceNavigation).WithMany(p => p.CatalogServices)
                .HasForeignKey(d => d.IdService)
                .HasConstraintName("Fk_IdService");
        });

        modelBuilder.Entity<CategoryService>(entity =>
        {
            entity.HasKey(e => e.IdCategory).HasName("PRIMARY");

            entity.ToTable("category_service");

            entity.Property(e => e.IdCategory).ValueGeneratedNever();
            entity.Property(e => e.NameCategory).HasMaxLength(45);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.IdOrders).HasName("PRIMARY");

            entity.ToTable("orders");

            entity.HasIndex(e => e.IdEmployee, "FK_Employee_idx");

            entity.HasIndex(e => e.IdStatus, "FK_Status_idx");

            entity.Property(e => e.IdOrders).HasColumnName("idOrders");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FinalTimeOrder).HasColumnType("time");
            entity.Property(e => e.NameClient).HasMaxLength(100);
            entity.Property(e => e.NumberPhone).HasMaxLength(45);
            entity.Property(e => e.StartTimeOrder).HasColumnType("time");

            entity.HasOne(d => d.IdEmployeeNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdEmployee)
                .HasConstraintName("FK_Employee");

            entity.HasOne(d => d.IdStatusNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.IdStatus)
                .HasConstraintName("FK_Status");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRole).HasName("PRIMARY");

            entity.ToTable("role");

            entity.Property(e => e.IdRole)
                .ValueGeneratedNever()
                .HasColumnName("idRole");
            entity.Property(e => e.NameRole)
                .HasMaxLength(45)
                .HasColumnName("nameRole");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.IdService).HasName("PRIMARY");

            entity.ToTable("service");

            entity.HasIndex(e => e.IdCategory, "Fk_IdCategory_idx");

            entity.Property(e => e.IdService).HasColumnName("idService");
            entity.Property(e => e.DescriptionService).HasMaxLength(100);
            entity.Property(e => e.NameService).HasMaxLength(100);
            entity.Property(e => e.TimeService).HasColumnType("time");

            entity.HasOne(d => d.IdCategoryNavigation).WithMany(p => p.Services)
                .HasForeignKey(d => d.IdCategory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_IdCategory");
        });

        modelBuilder.Entity<Statusorder>(entity =>
        {
            entity.HasKey(e => e.IdStatusOrder).HasName("PRIMARY");

            entity.ToTable("statusorder");

            entity.Property(e => e.IdStatusOrder)
                .ValueGeneratedNever()
                .HasColumnName("idStatusOrder");
            entity.Property(e => e.NameStatusOrder).HasMaxLength(45);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.IdUser).HasName("PRIMARY");

            entity.ToTable("user");

            entity.HasIndex(e => e.Role, "FK_idRole_idx");

            entity.Property(e => e.IdUser).HasColumnName("idUser");
            entity.Property(e => e.Email).HasMaxLength(45);
            entity.Property(e => e.Login).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(45);
            entity.Property(e => e.NumberPhone).HasMaxLength(45);
            entity.Property(e => e.Password).HasMaxLength(100);
            entity.Property(e => e.Surname).HasMaxLength(45);

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.Role)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
