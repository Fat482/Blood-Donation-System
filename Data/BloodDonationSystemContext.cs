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
<<<<<<< HEAD

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }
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
=======

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(local);uid=sa;pwd=12345;database=BloodDonationSystem;TrustServerCertificate=True;");
>>>>>>> giang

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Article>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.ArticleId).HasName("PK__Articles__9C6270C82716C216");
=======
            entity.HasKey(e => e.ArticleId).HasName("PK__Articles__9C6270C838CB0421");
>>>>>>> giang

            entity.ToTable(tb => tb.HasTrigger("TRG_Articles_RoleCheck"));

            entity.Property(e => e.ArticleId).HasColumnName("ArticleID");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.Title).HasMaxLength(255);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");

            entity.HasOne(d => d.User)  // Navigation property
            .WithMany(p => p.Articles)
            .HasForeignKey(d => d.UserId)
            .HasConstraintName("FK_Articles_Users");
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
<<<<<<< HEAD
            entity.HasKey(e => e.RequestId).HasName("PK__BloodReq__33A8519A7D0CC730");
=======
            entity.HasKey(e => e.RequestId).HasName("PK__BloodReq__33A8519A2746BEAF");
>>>>>>> giang

            entity.ToTable("BloodRequest", tb => tb.HasTrigger("TRG_BloodRequest_RoleCheck"));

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
<<<<<<< HEAD
            entity.HasKey(e => e.TransfusionId).HasName("PK__BloodTra__36A644DE7351C163");
=======
            entity.HasKey(e => e.TransfusionId).HasName("PK__BloodTra__36A644DE3D63AF11");
>>>>>>> giang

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
<<<<<<< HEAD
            entity.HasKey(e => e.BloodUnitId).HasName("PK__BloodUni__AC1C2FAB28E0C381");
=======
            entity.HasKey(e => e.BloodUnitId).HasName("PK__BloodUni__AC1C2FABB99B050D");
>>>>>>> giang

            entity.ToTable("BloodUnit", tb => tb.HasTrigger("TRG_BloodUnit_RoleCheck"));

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
<<<<<<< HEAD
            entity.HasKey(e => e.DonationId).HasName("PK__Donation__C5082EDB3F35D2BB");
=======
            entity.HasKey(e => e.DonationId).HasName("PK__Donation__C5082EDBA3247EEF");
>>>>>>> giang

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
<<<<<<< HEAD
            entity.HasKey(e => e.UserId).HasName("PK__Donors__1788CCACF899F081");
=======
            entity.HasKey(e => e.UserId).HasName("PK__Donors__1788CCAC9252338C");
>>>>>>> giang

            entity.ToTable(tb => tb.HasTrigger("TRG_Donors_RoleCheck"));

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("UserID");
            entity.Property(e => e.BloodType).HasMaxLength(3);

            entity.HasOne(d => d.User).WithOne(p => p.Donor)
                .HasForeignKey<Donor>(d => d.UserId)
                .HasConstraintName("FK_Donors_Users");
        });

        modelBuilder.Entity<HealthScreening>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.ScreeningId).HasName("PK__HealthSc__7734E46C10352FF3");
=======
            entity.HasKey(e => e.ScreeningId).HasName("PK__HealthSc__7734E46CC0C3922E");
>>>>>>> giang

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
<<<<<<< HEAD
            entity.HasKey(e => e.UserId).HasName("PK__Recipien__1788CCAC2797B8F9");
=======
            entity.HasKey(e => e.UserId).HasName("PK__Recipien__1788CCACF3D3CA79");
>>>>>>> giang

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
<<<<<<< HEAD
            entity.HasKey(e => e.ReminderId).HasName("PK__Reminder__01A830A712C7611C");
=======
            entity.HasKey(e => e.ReminderId).HasName("PK__Reminder__01A830A7F2AEBBB0");
>>>>>>> giang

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
<<<<<<< HEAD
            entity.HasKey(e => e.ScheduleId).HasName("PK__Schedule__9C8A5B6918CCDF7C");
=======
            entity.HasKey(e => e.ScheduleId).HasName("PK__Schedule__9C8A5B6910F29C81");
>>>>>>> giang

            entity.ToTable("Schedule", tb => tb.HasTrigger("TRG_Schedule_RoleCheck"));

            entity.Property(e => e.ScheduleId).HasColumnName("ScheduleID");
            entity.Property(e => e.DonorId).HasColumnName("DonorID");
            entity.Property(e => e.Location).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(255);
            entity.Property(e => e.StaffId).HasColumnName("StaffID");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Scheduled");
            entity.Property(e => e.Type).HasMaxLength(20);

            entity.HasOne(d => d.Donor).WithMany(p => p.ScheduleDonors)
                .HasForeignKey(d => d.DonorId)
                .HasConstraintName("FK_Schedule_Donor");

            entity.HasOne(d => d.Staff).WithMany(p => p.ScheduleStaffs)
                .HasForeignKey(d => d.StaffId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Schedule_Staff");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
<<<<<<< HEAD
            entity.HasKey(e => e.UserId).HasName("PK__Staffs__1788CCACD4675C39");
=======
            entity.HasKey(e => e.UserId).HasName("PK__Staffs__1788CCAC91FB45E1");
>>>>>>> giang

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
<<<<<<< HEAD
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC16319BDA");
=======
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC8573B8D7");
>>>>>>> giang

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("UserID");
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Latitude).HasColumnType("decimal(10, 8)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(10, 8)");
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
