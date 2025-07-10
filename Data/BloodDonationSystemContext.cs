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

    public virtual DbSet<EmailTemplate> EmailTemplates { get; set; }

    public virtual DbSet<HealthScreening> HealthScreenings { get; set; }

    public virtual DbSet<Recipient> Recipients { get; set; }

    public virtual DbSet<Reminder> Reminders { get; set; }

    public virtual DbSet<Schedule> Schedules { get; set; }

    public virtual DbSet<Staff> Staffs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }
    public virtual DbSet<Comment> Comments { get; set; }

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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(e => e.ArticleId).HasName("PK__Articles__9C6270C8514A7C05");

            entity.ToTable(tb => tb.HasTrigger("TRG_Articles_RoleCheck"));

            entity.Property(e => e.ArticleId).HasColumnName("ArticleID");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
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
            entity.HasKey(e => e.RequestId).HasName("PK__BloodReq__33A8519A0CC892C2");

            entity.ToTable("BloodRequest", tb => tb.HasTrigger("TRG_BloodRequest_RoleCheck"));

            entity.Property(e => e.RequestId).HasColumnName("RequestID");
            entity.Property(e => e.BloodType).HasMaxLength(3);
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .HasDefaultValue("No description provided.");
            entity.Property(e => e.EmergencyLevel)
                .HasMaxLength(20)
                .HasDefaultValue("Normal");
            entity.Property(e => e.IsAvailable).HasDefaultValue(true);
            entity.Property(e => e.RecipientId).HasColumnName("RecipientID");
            entity.Property(e => e.RequestDate).HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Recipient).WithMany(p => p.BloodRequests)
                .HasForeignKey(d => d.RecipientId)
                .HasConstraintName("FK_BloodRequest_Recipient");
        });

        modelBuilder.Entity<BloodTransfusion>(entity =>
        {
            entity.HasKey(e => e.TransfusionId).HasName("PK__BloodTra__36A644DECA59BC20");

            entity.ToTable("BloodTransfusion", tb => tb.HasTrigger("TRG_BloodTransfusion_RoleCheck"));

            entity.Property(e => e.TransfusionId).HasColumnName("TransfusionID");
            entity.Property(e => e.BloodUnitId).HasColumnName("BloodUnitID");
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.RecipientId).HasColumnName("RecipientID");
            entity.Property(e => e.StaffId).HasColumnName("StaffID");

            entity.HasOne(d => d.BloodUnit).WithMany(p => p.BloodTransfusions)
                .HasForeignKey(d => d.BloodUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BloodTransfusion_BloodUnit");

            entity.HasOne(d => d.Recipient).WithMany(p => p.BloodTransfusionRecipients)
                .HasForeignKey(d => d.RecipientId)
                .HasConstraintName("FK_BloodTransfusion_Recipient");

            entity.HasOne(d => d.Staff).WithMany(p => p.BloodTransfusionStaffs)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BloodTransfusion_Staff");
        });

        modelBuilder.Entity<BloodUnit>(entity =>
        {
            entity.HasKey(e => e.BloodUnitId).HasName("PK__BloodUni__AC1C2FABE4C40707");

            entity.ToTable("BloodUnit", tb => tb.HasTrigger("TRG_BloodUnit_RoleCheck"));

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
        });

        modelBuilder.Entity<DonationProcess>(entity =>
        {
            entity.HasKey(e => e.DonationId).HasName("PK__Donation__C5082EDBFB33CA77");

            entity.ToTable("DonationProcess", tb => tb.HasTrigger("TRG_DonationProcess_RoleCheck"));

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
            entity.HasKey(e => e.UserId).HasName("PK__Donors__1788CCAC7056D997");

            entity.ToTable(tb => tb.HasTrigger("TRG_Donors_RoleCheck"));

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
            entity.HasKey(e => e.Id).HasName("PK__EmailTem__3214EC07168731B7");

            entity.HasIndex(e => e.Name, "UQ__EmailTem__737584F61359EA91").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Subject).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
        });

        modelBuilder.Entity<HealthScreening>(entity =>
        {
            entity.HasKey(e => e.ScreeningId).HasName("PK__HealthSc__7734E46CE0CAF2D1");

            entity.ToTable("HealthScreening", tb => tb.HasTrigger("TRG_HealthScreening_RoleCheck"));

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
            entity.HasKey(e => e.UserId).HasName("PK__Recipien__1788CCACE26D838D");

            entity.ToTable(tb => tb.HasTrigger("TRG_Recipients_RoleCheck"));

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
            entity.HasKey(e => e.ReminderId).HasName("PK__Reminder__01A830A714A5B5CF");

            entity.ToTable("Reminder", tb => tb.HasTrigger("TRG_Reminder_RoleCheck"));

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
            entity.HasKey(e => e.ScheduleId).HasName("PK__Schedule__9C8A5B695D59F367");

            entity.ToTable("Schedule", tb => tb.HasTrigger("TRG_Schedule_RoleCheck"));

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
            entity.HasKey(e => e.UserId).HasName("PK__Staffs__1788CCACBF8D794E");

            entity.ToTable(tb => tb.HasTrigger("TRG_Staffs_RoleCheck"));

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
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCACFE2BA796");

            //entity.Property(e => e.UserId)
            //    .ValueGeneratedNever()
            //    .HasColumnName("UserID");

            entity.Property(e => e.UserId)
           .ValueGeneratedOnAdd()
           .HasColumnName("UserID");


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
        
        modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(e => e.CommentId);

                entity.Property(e => e.Content)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.IsActive)
                    .HasDefaultValue(true);

                entity.HasOne(d => d.Article)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(d => d.ArticleId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Comments)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull);
            });

        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
