using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MetacortexITAdminPanel.Domain.DataModels;

namespace MetacortexITAdminPanel.Domain.DataContext;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AspAspNetUser> AspAspNetUsers { get; set; }

    public virtual DbSet<AspAspNetUserRole> AspAspNetUserRoles { get; set; }

    public virtual DbSet<AspAspNetUserWiseRole> AspAspNetUserWiseRoles { get; set; }

    public virtual DbSet<BlgBlog> BlgBlogs { get; set; }

    public virtual DbSet<CarCareerFormLog> CarCareerFormLogs { get; set; }

    public virtual DbSet<CatCollectionCategory> CatCollectionCategories { get; set; }

    public virtual DbSet<ColCollection> ColCollections { get; set; }

    public virtual DbSet<ColCollectionDownloadLog> ColCollectionDownloadLogs { get; set; }

    public virtual DbSet<ConContactUsLog> ConContactUsLogs { get; set; }

    public virtual DbSet<SecAdmin> SecAdmins { get; set; }

    public virtual DbSet<SeoPageMetum> SeoPageMeta { get; set; }

    public virtual DbSet<SldSlider> SldSliders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("User ID = passero_user;Password=PasseroProject@1234;Server=168.231.120.235;Port=5432;Database=PasseroProject_DB;Pooling=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AspAspNetUser>(entity =>
        {
            entity.HasKey(e => e.AspNetUserId).HasName("ASP_AspNetUser_pkey");

            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<AspAspNetUserRole>(entity =>
        {
            entity.HasKey(e => e.AspNetUserRoleId).HasName("ASP_AspNetUserRole_pkey");

            entity.Property(e => e.IsDeleted).HasDefaultValue(false);
        });

        modelBuilder.Entity<AspAspNetUserWiseRole>(entity =>
        {
            entity.HasKey(e => e.AspNetUserWiseRoleId).HasName("ASP_AspNetUserWiseRole_pkey");

            entity.HasOne(d => d.AspNetUser).WithMany(p => p.AspAspNetUserWiseRoles).HasConstraintName("FK_UserWiseRole_User");

            entity.HasOne(d => d.AspNetUserRole).WithMany(p => p.AspAspNetUserWiseRoles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserWiseRole_Role");
        });

        modelBuilder.Entity<BlgBlog>(entity =>
        {
            entity.HasKey(e => e.BlogId).HasName("BLG_Blogs_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.BlgBlogCreatedByNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Blogs_CreatedBy");

            entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.BlgBlogDeletedByNavigations).HasConstraintName("FK_Blogs_DeletedBy");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.BlgBlogModifiedByNavigations).HasConstraintName("FK_Blogs_ModifiedBy");
        });

        modelBuilder.Entity<CarCareerFormLog>(entity =>
        {
            entity.HasKey(e => e.CareerFormLogId).HasName("CAR_CareerFormLogs_pkey");
        });

        modelBuilder.Entity<CatCollectionCategory>(entity =>
        {
            entity.HasKey(e => e.CollectionCategoryId).HasName("CAT_CollectionCategory_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CatCollectionCategoryCreatedByNavigations).HasConstraintName("FK_Category_CreatedBy");

            entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.CatCollectionCategoryDeletedByNavigations).HasConstraintName("FK_Category_DeletedBy");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.CatCollectionCategoryModifiedByNavigations).HasConstraintName("FK_Category_ModifiedBy");
        });

        modelBuilder.Entity<ColCollection>(entity =>
        {
            entity.HasKey(e => e.CollectionId).HasName("COL_Collections_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.CollectionCategory).WithMany(p => p.ColCollections)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Collections_Category");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.ColCollectionCreatedByNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Collections_CreatedBy");

            entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.ColCollectionDeletedByNavigations).HasConstraintName("FK_Collections_DeletedBy");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.ColCollectionModifiedByNavigations).HasConstraintName("FK_Collections_ModifiedBy");
        });

        modelBuilder.Entity<ColCollectionDownloadLog>(entity =>
        {
            entity.HasKey(e => e.CollectionDownloadLogId).HasName("COL_CollectionDownloadLog_pkey");
        });

        modelBuilder.Entity<ConContactUsLog>(entity =>
        {
            entity.HasKey(e => e.ContactUsLogId).HasName("CON_ContactUsLogs_pkey");
        });

        modelBuilder.Entity<SecAdmin>(entity =>
        {
            entity.HasKey(e => e.AdminId).HasName("SEC_Admin_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.AspNetUser).WithMany(p => p.SecAdmins)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Admin_AspNetUser");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.InverseCreatedByNavigation).HasConstraintName("FK_Admin_CreatedBy");

            entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.InverseDeletedByNavigation).HasConstraintName("FK_Admin_DeletedBy");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.InverseModifiedByNavigation).HasConstraintName("FK_Admin_ModifiedBy");
        });

        modelBuilder.Entity<SeoPageMetum>(entity =>
        {
            entity.HasKey(e => e.PageMetaId).HasName("SEO_PageMeta_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SeoPageMetumCreatedByNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PageMeta_CreatedBy");

            entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.SeoPageMetumDeletedByNavigations).HasConstraintName("FK_PageMeta_DeletedBy");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.SeoPageMetumModifiedByNavigations).HasConstraintName("FK_PageMeta_ModifiedBy");
        });

        modelBuilder.Entity<SldSlider>(entity =>
        {
            entity.HasKey(e => e.SliderId).HasName("SLD_Sliders_pkey");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()");
            entity.Property(e => e.IsDeleted).HasDefaultValue(false);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.SldSliderCreatedByNavigations)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sliders_CreatedBy");

            entity.HasOne(d => d.DeletedByNavigation).WithMany(p => p.SldSliderDeletedByNavigations).HasConstraintName("FK_Sliders_DeletedBy");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.SldSliderModifiedByNavigations).HasConstraintName("FK_Sliders_ModifiedBy");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
