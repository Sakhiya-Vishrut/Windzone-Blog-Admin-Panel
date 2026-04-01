using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("SEO_PageMeta")]
public partial class SeoPageMetum
{
    [Key]
    public int PageMetaId { get; set; }

    public int PageType { get; set; }

    [StringLength(900)]
    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }

    public string? MetaKeywords { get; set; }

    [StringLength(900)]
    public string? CanonicalUrl { get; set; }

    [StringLength(900)]
    public string? OgTitle { get; set; }

    public string? OgDescription { get; set; }

    [StringLength(900)]
    public string? OgUrl { get; set; }

    public string? OgImagePath { get; set; }

    [StringLength(50)]
    public string? OgType { get; set; }

    [StringLength(50)]
    public string? TwitterCardType { get; set; }

    [StringLength(900)]
    public string? TwitterTitle { get; set; }

    public string? TwitterDescription { get; set; }

    public string? TwitterImagePath { get; set; }

    [StringLength(900)]
    public string? TwitterHandle { get; set; }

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
    [InverseProperty("SeoPageMetumCreatedByNavigations")]
    public virtual SecAdmin CreatedByNavigation { get; set; } = null!;

    [ForeignKey("DeletedBy")]
    [InverseProperty("SeoPageMetumDeletedByNavigations")]
    public virtual SecAdmin? DeletedByNavigation { get; set; }

    [ForeignKey("ModifiedBy")]
    [InverseProperty("SeoPageMetumModifiedByNavigations")]
    public virtual SecAdmin? ModifiedByNavigation { get; set; }
}
