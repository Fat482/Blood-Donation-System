using System;
using System.Collections.Generic;
using DuyBranch.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace DuyBranch.Data;

public partial class BloodDonationSystemContext : DbContext
{
    public BloodDonationSystemContext()
    {
    }

    public BloodDonationSystemContext(DbContextOptions<BloodDonationSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Article> Articles { get; set; }

    public virtual DbSet<BloodCompatibility> BloodCompatibilities { get; set; }

    public virtual DbSet<BloodInventory> BloodInventories { get; set; }

    public virtual DbSet<BloodRequest> BloodRequests { get; set; }

    public virtual DbSet<BloodTransfusion> BloodTransfusions { get; set; }

    public virtual DbSet<BloodUnit> BloodUnits { get; set; }

    public virtual DbSet<DonationProcess> DonationProcesses { get; set; }

    public virtual DbSet<Donor> Donors { get; set; }

    public virtual DbSet<HealthScreening> HealthScreenings { get; set; }

    public virtual DbSet<Recipient> Recipients { get; set; }

    public virtual DbSet<Reminder> Reminders { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Staff> Staffs { get; set; }
    private string GetConnectionString()
    {
        IConfiguration config = new ConfigurationBuilder()
             .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", true, true)
                    .Build();
        var strConn = config["ConnectionStrings:DefaultConnection"];

        return strConn;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer(GetConnectionString());

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(e => e.ArticleId).HasName("PK__Articles__9C6270C8C23CE983");

            entity.Property(e => e.ArticleId).HasColumnName("ArticleID");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.Staff).WithMany(p => p.Articles)
                .HasForeignKey(d => d.StaffId)
                .HasConstraintName("FK_Articles_Staff");
        });

        modelBuilder.Entity<BloodCompatibility>(entity =>
        {
            entity.HasKey(e => new { e.BloodTypeDonor, e.BloodTypeRecipient });

            entity.ToTable("BloodCompatibility");

            entity.Property(e => e.BloodTypeDonor).HasMaxLength(3);
            entity.Property(e => e.BloodTypeRecipient).HasMaxLength(3);
        });

        modelBuilder.Entity<BloodInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BloodInventory");

            entity.Property(e => e.BloodType).HasMaxLength(3);
        });

        modelBuilder.Entity<BloodRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__BloodReq__33A8519A8D5F4567");

            entity.ToTable("BloodRequest");

            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.BloodType).HasMaxLength(3);
            entity.Property(e => e.RecipientId).HasColumnName("RecipientID");
            entity.Property(e => e.RequestDate).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Recipient).WithMany(p => p.BloodRequests)
                .HasForeignKey(d => d.RecipientId)
                .HasConstraintName("FK_BloodRequest_Recipient");
        });

        modelBuilder.Entity<BloodTransfusion>(entity =>
        {
            entity.HasKey(e => e.TransfusionId).HasName("PK__BloodTra__36A644DEE9468511");

            entity.ToTable("BloodTransfusion");

            entity.Property(e => e.TransfusionId).HasColumnName("TransfusionID");
            entity.Property(e => e.BloodUnitId).HasColumnName("BloodUnitID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.RecipientId).HasColumnName("RecipientID");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");

            entity.HasOne(d => d.BloodUnit).WithMany(p => p.BloodTransfusions)
                .HasForeignKey(d => d.BloodUnitId)
                .HasConstraintName("FK_BloodTransfusion_BloodUnit");

            entity.HasOne(d => d.Recipient).WithMany(p => p.BloodTransfusions)
                .HasForeignKey(d => d.RecipientId)
                .HasConstraintName("FK_BloodTransfusion_Recipient");

            entity.HasOne(d => d.Staff).WithMany(p => p.BloodTransfusions)
                .HasForeignKey(d => d.StaffId)
                .HasConstraintName("FK_BloodTransfusion_Staff");
        });

        modelBuilder.Entity<BloodUnit>(entity =>
        {
            entity.HasKey(e => e.BloodUnitId).HasName("PK__BloodUni__AC1C2FAB05CC1299");

            entity.ToTable("BloodUnit");

            entity.Property(e => e.BloodUnitId).HasColumnName("BloodUnitID");
            entity.Property(e => e.BloodType).HasMaxLength(3);
            entity.Property(e => e.DonorId).HasColumnName("DonorID");
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Donor).WithMany(p => p.BloodUnits)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_BloodUnit_Donor");
        });

        modelBuilder.Entity<DonationProcess>(entity =>
        {
            entity.HasKey(e => e.DonationId).HasName("PK__Donation__C5082EDB94A9676F");

            entity.ToTable("DonationProcess");

            entity.Property(e => e.DonationId).HasColumnName("DonationID");
            entity.Property(e => e.DonorId).HasColumnName("DonorID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");

            entity.HasOne(d => d.Donor).WithMany(p => p.DonationProcesses)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_DonationProcess_Donor");

            entity.HasOne(d => d.Schedule).WithMany(p => p.DonationProcesses)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK_DonationProcess_Schedule");

            entity.HasOne(d => d.Staff).WithMany(p => p.DonationProcesses)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DonationProcess_Staff");
        });

        modelBuilder.Entity<Donor>(entity =>
        {
            entity.HasKey(e => e.DonorId).HasName("PK__Donors__052E3F9868CAF764");

            entity.Property(e => e.DonorId)
                .ValueGeneratedNever()
                .HasColumnName("DonorID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.BloodType).HasMaxLength(3);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 8)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10, 8)");
            entity.Property(e => e.Password).HasMaxLength(256);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<HealthScreening>(entity =>
        {
            entity.HasKey(e => e.ScreeningId).HasName("PK__HealthSc__7734E46C9B931E6C");

            entity.ToTable("HealthScreening");

            entity.Property(e => e.ScreeningId).HasColumnName("ScreeningID");
            entity.Property(e => e.BloodPressure).HasMaxLength(20);
            entity.Property(e => e.DonorId).HasColumnName("DonorID");
            entity.Property(e => e.HemoglobinLevel).HasColumnType("decimal(4, 2)");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.Result).HasMaxLength(20);
            entity.Property(e => e.ScreeningDate).HasColumnType("datetime");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.Weight).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Donor).WithMany(p => p.HealthScreenings)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_HealthScreening_Donor");

            entity.HasOne(d => d.Staff).WithMany(p => p.HealthScreenings)
                .HasForeignKey(d => d.StaffId)
                .HasConstraintName("FK_HealthScreening_Staff");
        });

        modelBuilder.Entity<Recipient>(entity =>
        {
            entity.HasKey(e => e.RecipientId).HasName("PK__Recipien__F0A601AD75FC86A7");

            entity.Property(e => e.RecipientId)
                .ValueGeneratedNever()
                .HasColumnName("RecipientID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.BloodType).HasMaxLength(3);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 8)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10, 8)");
            entity.Property(e => e.MedicalCondition).HasMaxLength(255);
            entity.Property(e => e.Password).HasMaxLength(256);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<Reminder>(entity =>
        {
            entity.HasKey(e => e.ReminderId).HasName("PK__Reminder__01A830A790FC83DF");

            entity.ToTable("Reminder");

            entity.Property(e => e.ReminderId).HasColumnName("ReminderID");
            entity.Property(e => e.DonorId).HasColumnName("DonorID");
            entity.Property(e => e.Message).HasMaxLength(255);
            entity.Property(e => e.ReminderDate).HasColumnType("datetime");

            entity.HasOne(d => d.Donor).WithMany(p => p.Reminders)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_Reminder_Donor");
        });

        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.HasKey(e => e.ScheduleId).HasName("PK__Schedule__9C8A5B69DDABD69B");

            entity.ToTable("Schedule");

            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.DonorId).HasColumnName("DonorID");
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Scheduled");
            entity.Property(e => e.Type).HasMaxLength(20);

            entity.HasOne(d => d.Donor).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_Schedule_Donor");

            entity.HasOne(d => d.Staff).WithMany(p => p.Schedules)
                .HasForeignKey(d => d.StaffId)
                .HasConstraintName("FK_Schedule_Staff");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.StaffId).HasName("PK__Staff__96D4AAF764C42451");

            entity.Property(e => e.StaffId)
                .ValueGeneratedNever()
                .HasColumnName("StaffID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Password).HasMaxLength(256);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Position).HasMaxLength(50);
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasDefaultValue("Staff");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
