using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("BLG_Blogs")]
public partial class BlgBlog
{
    [Key]
    public int BlogId { get; set; }

    [StringLength(900)]
    public string BlogTitle { get; set; } = null!;

    public string? ThumbnailPath { get; set; }

    [StringLength(900)]
    public string? ThumbnailAltText { get; set; }

    public string? BlogContent { get; set; }

    [StringLength(900)]
    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }

    public string? MetaKeywords { get; set; }

    [StringLength(900)]
    public string? CanonicalUrl { get; set; }

    [StringLength(900)]
    public string? OgTitle { get; set; }

    public string? OgDescription { get; set; }

    public string? OgImagePath { get; set; }

    [StringLength(900)]
    public string? TwitterCard { get; set; }

    [StringLength(900)]
    public string? TwitterTitle { get; set; }

    public string? TwitterDescription { get; set; }

    public string? TwitterImagePath { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    public int? ModifiedBy { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? DeletedAt { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    [ForeignKey("CreatedBy")]
    [InverseProperty("BlgBlogCreatedByNavigations")]
    public virtual SecAdmin CreatedByNavigation { get; set; } = null!;

    [ForeignKey("DeletedBy")]
    [InverseProperty("BlgBlogDeletedByNavigations")]
    public virtual SecAdmin? DeletedByNavigation { get; set; }

    [ForeignKey("ModifiedBy")]
    [InverseProperty("BlgBlogModifiedByNavigations")]
    public virtual SecAdmin? ModifiedByNavigation { get; set; }
}
