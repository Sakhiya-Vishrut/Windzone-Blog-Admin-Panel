using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("COL_Collections")]
public partial class ColCollection
{
    [Key]
    public int CollectionId { get; set; }

    public int CollectionCategoryId { get; set; }

    [StringLength(300)]
    public string? ProductName { get; set; }

    public string? ProductThumbnailPath { get; set; }

    [StringLength(255)]
    public string? ProductThumbnailAltText { get; set; }

    public string? ProductCataloguePath { get; set; }

    [StringLength(255)]
    public string? ProductCatalogueAltText { get; set; }

    public string? ProductDescription { get; set; }

    public decimal Sequence { get; set; }

    [StringLength(300)]
    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }

    public string? MetaKeywords { get; set; }

    [StringLength(500)]
    public string? CanonicalUrl { get; set; }

    [StringLength(300)]
    public string? SocialTitle { get; set; }

    public string? SocialDescription { get; set; }

    public string? SocialImagePath { get; set; }

    [StringLength(50)]
    public string? TwitterCardType { get; set; }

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

    public string? CollectionSize { get; set; }

    [ForeignKey("CollectionCategoryId")]
    [InverseProperty("ColCollections")]
    public virtual CatCollectionCategory CollectionCategory { get; set; } = null!;

    [ForeignKey("CreatedBy")]
    [InverseProperty("ColCollectionCreatedByNavigations")]
    public virtual SecAdmin CreatedByNavigation { get; set; } = null!;

    [ForeignKey("DeletedBy")]
    [InverseProperty("ColCollectionDeletedByNavigations")]
    public virtual SecAdmin? DeletedByNavigation { get; set; }

    [ForeignKey("ModifiedBy")]
    [InverseProperty("ColCollectionModifiedByNavigations")]
    public virtual SecAdmin? ModifiedByNavigation { get; set; }
}
