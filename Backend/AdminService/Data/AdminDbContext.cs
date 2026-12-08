using AdminService.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace AdminService.Data;

public partial class AdminDbContext : DbContext
{
    public AdminDbContext()
    {
    }

    public AdminDbContext(DbContextOptions<AdminDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<AdminNotification> AdminNotifications { get; set; }

    public virtual DbSet<Auditlog> Auditlogs { get; set; }

    public virtual DbSet<ServiceHealthLog> ServiceHealthLogs { get; set; }

    public virtual DbSet<ServiceRegistry> ServiceRegistries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("PRIMARY");

            entity.ToTable("admin");

            entity.HasIndex(e => e.ContactNo, "uq_admin_contact").IsUnique();

            entity.HasIndex(e => e.Email, "uq_admin_email").IsUnique();

            entity.Property(e => e.AdminId).HasColumnName("AdminID");
            entity.Property(e => e.AccountStatus)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Active'");
            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.ContactNo).HasMaxLength(15);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.ProfilePic).HasMaxLength(255);
        });

        modelBuilder.Entity<AdminNotification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PRIMARY");

            entity.ToTable("admin_notification");

            entity.HasIndex(e => e.AdminId, "idx_admin_notif_admin");

            entity.HasIndex(e => e.IsRead, "idx_admin_notif_read");

            entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
            entity.Property(e => e.AdminId).HasColumnName("AdminID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Link).HasMaxLength(255);
            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.ReferenceId).HasColumnName("ReferenceID");
            entity.Property(e => e.ReferenceType).HasMaxLength(50);
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .HasDefaultValueSql("'Notification'");

            entity.HasOne(d => d.Admin).WithMany(p => p.AdminNotifications)
                .HasForeignKey(d => d.AdminId)
                .HasConstraintName("fk_admin_notif_admin");
        });

        modelBuilder.Entity<Auditlog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PRIMARY");

            entity.ToTable("auditlog");

            entity.HasIndex(e => e.AdminId, "idx_auditlog_admin");

            entity.HasIndex(e => e.UserRole, "idx_auditlog_role");

            entity.HasIndex(e => e.Timestamp, "idx_auditlog_time");

            entity.Property(e => e.LogId).HasColumnName("LogID");
            entity.Property(e => e.ActionType).HasMaxLength(255);
            entity.Property(e => e.ActorName).HasMaxLength(120);
            entity.Property(e => e.AdminId).HasColumnName("AdminID");
            entity.Property(e => e.Details).HasColumnType("text");
            entity.Property(e => e.Timestamp)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.UserRole).HasMaxLength(50);

            entity.HasOne(d => d.Admin).WithMany(p => p.Auditlogs)
                .HasForeignKey(d => d.AdminId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_auditlog_admin");
        });

        modelBuilder.Entity<ServiceHealthLog>(entity =>
        {
            entity.HasKey(e => e.HealthLogId).HasName("PRIMARY");

            entity.ToTable("service_health_log");

            entity.HasIndex(e => e.CheckedAt, "idx_healthlog_checked");

            entity.HasIndex(e => e.ServiceId, "idx_healthlog_service");

            entity.Property(e => e.HealthLogId).HasColumnName("HealthLogID");
            entity.Property(e => e.CheckedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.ErrorMessage).HasMaxLength(255);
            entity.Property(e => e.ServiceId).HasColumnName("ServiceID");
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Service).WithMany(p => p.ServiceHealthLogs)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("fk_healthlog_service");
        });

        modelBuilder.Entity<ServiceRegistry>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("PRIMARY");

            entity.ToTable("service_registry");

            entity.HasIndex(e => e.ManagedByAdminId, "idx_service_admin");

            entity.HasIndex(e => e.ServiceName, "uq_service_name").IsUnique();

            entity.Property(e => e.ServiceId).HasColumnName("ServiceID");
            entity.Property(e => e.BaseUrl).HasMaxLength(255);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.HealthEndpoint)
                .HasMaxLength(100)
                .HasDefaultValueSql("'/health'");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.ManagedByAdminId).HasColumnName("ManagedByAdminID");
            entity.Property(e => e.ServiceName).HasMaxLength(100);

            entity.HasOne(d => d.ManagedByAdmin).WithMany(p => p.ServiceRegistries)
                .HasForeignKey(d => d.ManagedByAdminId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_service_admin");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}