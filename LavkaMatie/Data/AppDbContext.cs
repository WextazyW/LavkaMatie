using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LavkaMatie.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<Collection> Collections { get; set; }

    public virtual DbSet<Direction> Directions { get; set; }

    public virtual DbSet<MasterService> MasterServices { get; set; }

    public virtual DbSet<QualificationLevel> QualificationLevels { get; set; }

    public virtual DbSet<QualificationRequest> QualificationRequests { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<ServiceCollection> ServiceCollections { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=LavkaMatie;Username=postgres;Password=password");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("appointments_pkey");

            entity.ToTable("appointments");

            entity.HasIndex(e => new { e.MasterServiceId, e.AppointmentAt }, "appointments_master_service_id_appointment_at_key").IsUnique();

            entity.HasIndex(e => new { e.MasterServiceId, e.QueueDate, e.QueueNumber }, "appointments_master_service_id_queue_date_queue_number_key").IsUnique();

            entity.Property(e => e.AppointmentId).HasColumnName("appointment_id");
            entity.Property(e => e.AppointmentAt).HasColumnName("appointment_at");
            entity.Property(e => e.ClientUserId).HasColumnName("client_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.MasterServiceId).HasColumnName("master_service_id");
            entity.Property(e => e.QueueDate).HasColumnName("queue_date");
            entity.Property(e => e.QueueNumber).HasColumnName("queue_number");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'booked'::text")
                .HasColumnName("status");

            entity.HasOne(d => d.ClientUser).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.ClientUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("appointments_client_user_id_fkey");

            entity.HasOne(d => d.MasterService).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.MasterServiceId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("appointments_master_service_id_fkey");
        });

        modelBuilder.Entity<Collection>(entity =>
        {
            entity.HasKey(e => e.CollectionId).HasName("collections_pkey");

            entity.ToTable("collections");

            entity.HasIndex(e => e.CollectionName, "collections_collection_name_key").IsUnique();

            entity.Property(e => e.CollectionId).HasColumnName("collection_id");
            entity.Property(e => e.CollectionName).HasColumnName("collection_name");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.PhotoPath).HasColumnName("photo_path");
        });

        modelBuilder.Entity<Direction>(entity =>
        {
            entity.HasKey(e => e.DirectionId).HasName("directions_pkey");

            entity.ToTable("directions");

            entity.HasIndex(e => e.DirectionName, "directions_direction_name_key").IsUnique();

            entity.Property(e => e.DirectionId).HasColumnName("direction_id");
            entity.Property(e => e.DirectionName).HasColumnName("direction_name");
        });

        modelBuilder.Entity<MasterService>(entity =>
        {
            entity.HasKey(e => e.MasterServiceId).HasName("master_services_pkey");

            entity.ToTable("master_services");

            entity.HasIndex(e => new { e.MasterUserId, e.ServiceId }, "master_services_master_user_id_service_id_key").IsUnique();

            entity.Property(e => e.MasterServiceId).HasColumnName("master_service_id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.MasterUserId).HasColumnName("master_user_id");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");

            entity.HasOne(d => d.MasterUser).WithMany(p => p.MasterServices)
                .HasForeignKey(d => d.MasterUserId)
                .HasConstraintName("master_services_master_user_id_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.MasterServices)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("master_services_service_id_fkey");
        });

        modelBuilder.Entity<QualificationLevel>(entity =>
        {
            entity.HasKey(e => e.LevelId).HasName("qualification_levels_pkey");

            entity.ToTable("qualification_levels");

            entity.HasIndex(e => e.LevelName, "qualification_levels_level_name_key").IsUnique();

            entity.HasIndex(e => e.LevelRank, "qualification_levels_level_rank_key").IsUnique();

            entity.Property(e => e.LevelId).HasColumnName("level_id");
            entity.Property(e => e.LevelName).HasColumnName("level_name");
            entity.Property(e => e.LevelRank).HasColumnName("level_rank");
        });

        modelBuilder.Entity<QualificationRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("qualification_requests_pkey");

            entity.ToTable("qualification_requests");

            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.MasterUserId).HasColumnName("master_user_id");
            entity.Property(e => e.ReviewedAt).HasColumnName("reviewed_at");
            entity.Property(e => e.ReviewedBy).HasColumnName("reviewed_by");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'pending'::text")
                .HasColumnName("status");
            entity.Property(e => e.TargetLevelId).HasColumnName("target_level_id");

            entity.HasOne(d => d.MasterUser).WithMany(p => p.QualificationRequestMasterUsers)
                .HasForeignKey(d => d.MasterUserId)
                .HasConstraintName("qualification_requests_master_user_id_fkey");

            entity.HasOne(d => d.ReviewedByNavigation).WithMany(p => p.QualificationRequestReviewedByNavigations)
                .HasForeignKey(d => d.ReviewedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("qualification_requests_reviewed_by_fkey");

            entity.HasOne(d => d.TargetLevel).WithMany(p => p.QualificationRequests)
                .HasForeignKey(d => d.TargetLevelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("qualification_requests_target_level_id_fkey");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("reviews_pkey");

            entity.ToTable("reviews");

            entity.Property(e => e.ReviewId).HasColumnName("review_id");
            entity.Property(e => e.AuthorUserId).HasColumnName("author_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.MasterUserId).HasColumnName("master_user_id");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.ReviewText).HasColumnName("review_text");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");

            entity.HasOne(d => d.AuthorUser).WithMany(p => p.ReviewAuthorUsers)
                .HasForeignKey(d => d.AuthorUserId)
                .HasConstraintName("reviews_author_user_id_fkey");

            entity.HasOne(d => d.MasterUser).WithMany(p => p.ReviewMasterUsers)
                .HasForeignKey(d => d.MasterUserId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("reviews_master_user_id_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("reviews_service_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.RoleName, "roles_role_name_key").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleName).HasColumnName("role_name");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.ServiceId).HasName("services_pkey");

            entity.ToTable("services");

            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DirectionId).HasColumnName("direction_id");
            entity.Property(e => e.DurationMin).HasColumnName("duration_min");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.PhotoPath).HasColumnName("photo_path");
            entity.Property(e => e.Price)
                .HasPrecision(12, 2)
                .HasColumnName("price");
            entity.Property(e => e.ServiceName).HasColumnName("service_name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");

            entity.HasOne(d => d.Direction).WithMany(p => p.Services)
                .HasForeignKey(d => d.DirectionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("services_direction_id_fkey");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.Services)
                .HasForeignKey(d => d.UpdatedBy)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("services_updated_by_fkey");
        });

        modelBuilder.Entity<ServiceCollection>(entity =>
        {
            entity.HasKey(e => e.ServiceCollectionId).HasName("service_collections_pkey");

            entity.ToTable("service_collections");

            entity.HasIndex(e => new { e.ServiceId, e.CollectionId }, "service_collections_service_id_collection_id_key").IsUnique();

            entity.Property(e => e.ServiceCollectionId).HasColumnName("service_collection_id");
            entity.Property(e => e.CollectionId).HasColumnName("collection_id");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");

            entity.HasOne(d => d.Collection).WithMany(p => p.ServiceCollections)
                .HasForeignKey(d => d.CollectionId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("service_collections_collection_id_fkey");

            entity.HasOne(d => d.Service).WithMany(p => p.ServiceCollections)
                .HasForeignKey(d => d.ServiceId)
                .HasConstraintName("service_collections_service_id_fkey");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "users_email_key").IsUnique();

            entity.HasIndex(e => e.Phone, "users_phone_key").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Balance)
                .HasPrecision(12, 2)
                .HasColumnName("balance");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.FirstName).HasColumnName("first_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LastName).HasColumnName("last_name");
            entity.Property(e => e.MiddleName).HasColumnName("middle_name");
            entity.Property(e => e.PasswordText).HasColumnName("password_text");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.PhotoPath).HasColumnName("photo_path");
            entity.Property(e => e.QualificationLevelId).HasColumnName("qualification_level_id");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Specialization).HasColumnName("specialization");

            entity.HasOne(d => d.QualificationLevel).WithMany(p => p.Users)
                .HasForeignKey(d => d.QualificationLevelId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("users_qualification_level_id_fkey");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("users_role_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
