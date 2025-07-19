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

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<DonationProcess> DonationProcesses { get; set; }

    public virtual DbSet<Donor> Donors { get; set; }

    public virtual DbSet<EmailTemplate> EmailTemplates { get; set; }

    public virtual DbSet<HealthScreening> HealthScreenings { get; set; }

    public virtual DbSet<Recipient> Recipients { get; set; }

    public virtual DbSet<Reminder> Reminders { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Staff> Staffs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    //private string GetConnectionString()
    //{
    //    IConfiguration config = new ConfigurationBuilder()
    //         .SetBasePath(Directory.GetCurrentDirectory())
    //                .AddJsonFile("appsettings.json", true, true)
    //                .Build();
    //    var strConn = config["ConnectionStrings:DefaultConnection"];

    //    return strConn;
    //}

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //    => optionsBuilder.UseSqlServer(GetConnectionString());
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(local);uid=sa;pwd=12345;database=BloodDonationSystem;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Article>(entity =>
        {
            entity.Property(e => e.ArticleId).HasColumnName("ArticleID");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Articles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Articles_Users");
        });

        modelBuilder.Entity<BloodCompatibility>(entity =>
        {
            entity.HasKey(e => new { e.BloodTypeDonor, e.BloodTypeRecipient });

            entity.ToTable("BloodCompatibility");

            entity.Property(e => e.BloodTypeDonor).HasMaxLength(3);
            entity.Property(e => e.BloodTypeRecipient).HasMaxLength(3);
            entity.Property(e => e.IsPlasmaCompatible).HasColumnName("isPlasmaCompatible");
            entity.Property(e => e.IsPlateletsCompatible).HasColumnName("isPlateletsCompatible");
        });

        modelBuilder.Entity<BloodInventory>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BloodInventory");

            entity.Property(e => e.BloodType).HasMaxLength(3);
            entity.Property(e => e.ComponentType).HasMaxLength(50);
        });

        modelBuilder.Entity<BloodRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId);

            entity.ToTable("BloodRequest");

            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.BloodType).HasMaxLength(3);
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasDefaultValue("No description provided.");
            entity.Property(e => e.EmergencyLevel)
                .HasMaxLength(20)
                .HasDefaultValue("Normal");
            entity.Property(e => e.RecipientId).HasColumnName("RecipientID");
            entity.Property(e => e.RequestDate).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Recipient).WithMany(p => p.BloodRequests)
                .HasForeignKey(d => d.RecipientId)
                .HasConstraintName("FK_BloodRequest_Recipient");
        });

        modelBuilder.Entity<BloodTransfusion>(entity =>
        {
            entity.HasKey(e => e.TransfusionId);

            entity.ToTable("BloodTransfusion");

            entity.Property(e => e.TransfusionId).HasColumnName("TransfusionID");
            entity.Property(e => e.BloodUnitId).HasColumnName("BloodUnitID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.RecipientId).HasColumnName("RecipientID");
            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.TransfusionDate).HasColumnType("datetime");

            entity.HasOne(d => d.BloodUnit).WithMany(p => p.BloodTransfusions)
                .HasForeignKey(d => d.BloodUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BloodTransfusion_BloodUnit");

            entity.HasOne(d => d.Recipient).WithMany(p => p.BloodTransfusionRecipients)
                .HasForeignKey(d => d.RecipientId)
                .HasConstraintName("FK_BloodTransfusion_Recipient");

            entity.HasOne(d => d.Request).WithMany(p => p.BloodTransfusions)
                .HasForeignKey(d => d.RequestId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BloodTransfusion_Request");

            entity.HasOne(d => d.Staff).WithMany(p => p.BloodTransfusionStaffs)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BloodTransfusion_Staff");
        });

        modelBuilder.Entity<BloodUnit>(entity =>
        {
            entity.ToTable("BloodUnit");

            entity.Property(e => e.BloodUnitId).HasColumnName("BloodUnitID");
            entity.Property(e => e.BloodType).HasMaxLength(3);
            entity.Property(e => e.ComponentType)
                .HasMaxLength(50)
                .HasDefaultValue("Whole Blood");
            entity.Property(e => e.DonorId).HasColumnName("DonorID");
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Donor).WithMany(p => p.BloodUnits)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_BloodUnit_Donor");

            //phat
            entity.Property(e => e.ReservedForRequestId).HasColumnName("ReservedForRequestId");

            entity.HasOne(d => d.ReservedForRequest)
                .WithMany()
                .HasForeignKey(d => d.ReservedForRequestId)
                .OnDelete(DeleteBehavior.SetNull) 
                .HasConstraintName("FK_BloodUnit_ReservedForRequest");

        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.ToTable("Comment");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.Article).WithMany(p => p.Comments)
                .HasForeignKey(d => d.ArticleId)
                .HasConstraintName("FK__Comment__Article__73BA3083");

            entity.HasOne(d => d.User).WithMany(p => p.Comments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Comment__UserId__74AE54BC");
        });

        modelBuilder.Entity<DonationProcess>(entity =>
        {
            entity.HasKey(e => e.DonationId);

            entity.ToTable("DonationProcess");

            entity.Property(e => e.DonationId).HasColumnName("DonationID");
            entity.Property(e => e.DonorId).HasColumnName("DonorID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");

            entity.HasOne(d => d.Donor).WithMany(p => p.DonationProcessDonors)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_DonationProcess_Donor");

            entity.HasOne(d => d.Schedule).WithMany(p => p.DonationProcesses)
                .HasForeignKey(d => d.ScheduleId)
                .HasConstraintName("FK_DonationProcess_Schedule");

            entity.HasOne(d => d.Staff).WithMany(p => p.DonationProcessStaffs)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DonationProcess_Staff");
        });

        modelBuilder.Entity<Donor>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("UserID");
            entity.Property(e => e.BloodType).HasMaxLength(3);

            entity.HasOne(d => d.User).WithOne(p => p.Donor)
                .HasForeignKey<Donor>(d => d.UserId)
                .HasConstraintName("FK_Donors_Users");
        });

        modelBuilder.Entity<EmailTemplate>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ__EmailTem__737584F64D9B4A61").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Subject).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<HealthScreening>(entity =>
        {
            entity.HasKey(e => e.ScreeningId);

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

            entity.HasOne(d => d.Donor).WithMany(p => p.HealthScreeningDonors)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_HealthScreening_Donor");

            entity.HasOne(d => d.Staff).WithMany(p => p.HealthScreeningStaffs)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HealthScreening_Staff");
        });

        modelBuilder.Entity<Recipient>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("UserID");
            entity.Property(e => e.BloodType).HasMaxLength(3);
            entity.Property(e => e.MedicalCondition).HasMaxLength(255);

            entity.HasOne(d => d.User).WithOne(p => p.Recipient)
                .HasForeignKey<Recipient>(d => d.UserId)
                .HasConstraintName("FK_Recipients_Users");
        });

        modelBuilder.Entity<Reminder>(entity =>
        {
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
            entity.ToTable("Schedule");

            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.DonorId).HasColumnName("DonorID");
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.RecipientId).HasColumnName("RecipientID");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Scheduled");
            entity.Property(e => e.Type).HasMaxLength(20);

            entity.HasOne(d => d.Donor).WithMany(p => p.ScheduleDonors)
                .HasForeignKey(d => d.DonorId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Schedule_Donor");

            entity.HasOne(d => d.Recipient).WithMany(p => p.ScheduleRecipients)
                .HasForeignKey(d => d.RecipientId)
                .HasConstraintName("FK_Schedule_Recipient");

            entity.HasOne(d => d.Staff).WithMany(p => p.ScheduleStaffs)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Schedule_Staff");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("UserID");
            entity.Property(e => e.Position).HasMaxLength(50);

            entity.HasOne(d => d.User).WithOne(p => p.Staff)
                .HasForeignKey<Staff>(d => d.UserId)
                .HasConstraintName("FK_Staffs_Users");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Email, "UQ__Users__A9D1053408F0C1FE").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Latitude).HasColumnType("decimal(11, 8)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(11, 8)");
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.Role });

            entity.HasIndex(e => new { e.UserId, e.Role }, "IX_UserRoles_UserID_Role");

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Role).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_UserRoles_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
