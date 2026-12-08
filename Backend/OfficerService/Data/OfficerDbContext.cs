using Microsoft.EntityFrameworkCore;
using OfficerService.Models;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace OfficerService.Data;

public partial class OfficerDbContext : DbContext
{
    public OfficerDbContext()
    {
    }

    public OfficerDbContext(DbContextOptions<OfficerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Advisory> Advisories { get; set; }

    public virtual DbSet<Approval> Approvals { get; set; }

    public virtual DbSet<Officer> Officers { get; set; }

    public virtual DbSet<OfficerNotification> OfficerNotifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Advisory>(entity =>
        {
            entity.HasKey(e => e.AdvisoryId).HasName("PRIMARY");

            entity.ToTable("advisory");

            entity.HasIndex(e => e.OfficerId, "idx_advisory_officer");

            entity.HasIndex(e => e.RequestId, "idx_advisory_request");

            entity.Property(e => e.AdvisoryId).HasColumnName("AdvisoryID");
            entity.Property(e => e.AdvisoryType)
                .HasMaxLength(30)
                .HasDefaultValueSql("'PublicGuideline'");
            entity.Property(e => e.AttachmentImage).HasMaxLength(255);
            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.OfficerId).HasColumnName("OfficerID");
            entity.Property(e => e.PublishedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.SeverityLevel)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Medium'");
            entity.Property(e => e.TargetCrop)
                .HasMaxLength(100)
                .HasDefaultValueSql("'General'");
            entity.Property(e => e.Topic)
                .HasMaxLength(150)
                .HasDefaultValueSql("'Officer Recommendation'");

            entity.HasOne(d => d.Officer).WithMany(p => p.Advisories)
                .HasForeignKey(d => d.OfficerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_advisory_officer");
        });

        modelBuilder.Entity<Approval>(entity =>
        {
            entity.HasKey(e => e.ApprovalId).HasName("PRIMARY");

            entity.ToTable("approval");

            entity.HasIndex(e => e.OfficerId, "idx_approval_officer");

            entity.HasIndex(e => e.QuotationId, "idx_approval_quotation");

            entity.HasIndex(e => e.RequestId, "idx_approval_request");

            entity.HasIndex(e => e.SupplierId, "idx_approval_supplier");

            entity.Property(e => e.ApprovalId).HasColumnName("ApprovalID");
            entity.Property(e => e.ActionDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.ComplianceStatus)
                .HasMaxLength(30)
                .HasDefaultValueSql("'Pending'");
            entity.Property(e => e.OfficerId).HasColumnName("OfficerID");
            entity.Property(e => e.QuotationId).HasColumnName("QuotationID");
            entity.Property(e => e.Remarks).HasColumnType("text");
            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Pending'");
            entity.Property(e => e.SupplierId).HasColumnName("SupplierID");
            entity.Property(e => e.TotalChecks).HasDefaultValueSql("'3'");
            entity.Property(e => e.VerificationType).HasMaxLength(30);

            entity.HasOne(d => d.Officer).WithMany(p => p.Approvals)
                .HasForeignKey(d => d.OfficerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_approval_officer");
        });

        modelBuilder.Entity<Officer>(entity =>
        {
            entity.HasKey(e => e.OfficerId).HasName("PRIMARY");

            entity.ToTable("officer");

            entity.HasIndex(e => e.District, "idx_officer_district");

            entity.HasIndex(e => e.ContactNo, "uq_officer_contact").IsUnique();

            entity.HasIndex(e => e.Email, "uq_officer_email").IsUnique();

            entity.HasIndex(e => e.EmployeeId, "uq_officer_employee").IsUnique();

            entity.Property(e => e.OfficerId).HasColumnName("OfficerID");
            entity.Property(e => e.AccountStatus)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Active'");
            entity.Property(e => e.AddressLine1).HasMaxLength(300);
            entity.Property(e => e.AddressLine2).HasMaxLength(100);
            entity.Property(e => e.AddressLine3).HasMaxLength(100);
            entity.Property(e => e.ContactNo).HasMaxLength(15);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.District).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.ProfilePic).HasMaxLength(255);
        });

        modelBuilder.Entity<OfficerNotification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PRIMARY");

            entity.ToTable("officer_notification");

            entity.HasIndex(e => e.OfficerId, "idx_officer_notif_officer");

            entity.HasIndex(e => e.IsRead, "idx_officer_notif_read");

            entity.Property(e => e.NotificationId).HasColumnName("NotificationID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.Link).HasMaxLength(255);
            entity.Property(e => e.Message).HasColumnType("text");
            entity.Property(e => e.OfficerId).HasColumnName("OfficerID");
            entity.Property(e => e.ReferenceId).HasColumnName("ReferenceID");
            entity.Property(e => e.ReferenceType).HasMaxLength(50);
            entity.Property(e => e.Title)
                .HasMaxLength(150)
                .HasDefaultValueSql("'Notification'");

            entity.HasOne(d => d.Officer).WithMany(p => p.OfficerNotifications)
                .HasForeignKey(d => d.OfficerId)
                .HasConstraintName("fk_officer_notif_officer");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}