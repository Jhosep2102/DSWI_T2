using System;
using System.Collections.Generic;
using DSWI_T2_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_MVC.Data;

public partial class DswiT2DbContext : DbContext
{
    public DswiT2DbContext()
    {
    }

    public DswiT2DbContext(DbContextOptions<DswiT2DbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<Student> Students { get; set; }

    public virtual DbSet<StudentCourse> StudentCourses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK_Courses");

            entity.HasIndex(e => e.Code, "UQ_Courses_Code").IsUnique();

            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(150);
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentId).HasName("PK_Students");

            entity.HasIndex(e => e.Email, "UQ_Students_Email").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(150);
            entity.Property(e => e.EnrollmentDate).HasDefaultValueSql("(cast(getdate() as date))", "DF_Students_EnrollmentDate");
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Students_IsActive");
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        modelBuilder.Entity<StudentCourse>(entity =>
        {
            entity.HasKey(e => e.StudentCourseId).HasName("PK_StudentCourses");

            entity.HasIndex(e => new { e.StudentId, e.CourseId }, "UQ_StudentCourses_Student_Course").IsUnique();

            entity.Property(e => e.EnrolledAt).HasDefaultValueSql("(getdate())", "DF_StudentCourses_EnrolledAt");
            entity.Property(e => e.Grade).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Course).WithMany(p => p.StudentCourses)
                .HasForeignKey(d => d.CourseId)
                .HasConstraintName("FK_StudentCourses_Courses");

            entity.HasOne(d => d.Student).WithMany(p => p.StudentCourses)
                .HasForeignKey(d => d.StudentId)
                .HasConstraintName("FK_StudentCourses_Students");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
