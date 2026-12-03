using System;
using System.Collections.Generic;
using DSWI_T2_API.Models;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_API.Data;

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

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
