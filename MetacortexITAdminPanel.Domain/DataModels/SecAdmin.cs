using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("SEC_Admin")]
public partial class SecAdmin
{
    [Key]
    public int AdminId { get; set; }

    [StringLength(200)]
    public string UserName { get; set; } = null!;

    [StringLength(200)]
    public string Email { get; set; } = null!;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(200)]
    public string Password { get; set; } = null!;

    [Column("AspNetUserID")]
    public int AspNetUserId { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? ModifiedAt { get; set; }

    public int? ModifiedBy { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime? DeletedAt { get; set; }

    public int? DeletedBy { get; set; }

    public bool IsDeleted { get; set; }

    [ForeignKey("AspNetUserId")]
    [InverseProperty("SecAdmins")]
    public virtual AspAspNetUser AspNetUser { get; set; } = null!;

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<BlgBlog> BlgBlogCreatedByNavigations { get; set; } = new List<BlgBlog>();

    [InverseProperty("DeletedByNavigation")]
    public virtual ICollection<BlgBlog> BlgBlogDeletedByNavigations { get; set; } = new List<BlgBlog>();

    [InverseProperty("ModifiedByNavigation")]
    public virtual ICollection<BlgBlog> BlgBlogModifiedByNavigations { get; set; } = new List<BlgBlog>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<CatCollectionCategory> CatCollectionCategoryCreatedByNavigations { get; set; } = new List<CatCollectionCategory>();

    [InverseProperty("DeletedByNavigation")]
    public virtual ICollection<CatCollectionCategory> CatCollectionCategoryDeletedByNavigations { get; set; } = new List<CatCollectionCategory>();

    [InverseProperty("ModifiedByNavigation")]
    public virtual ICollection<CatCollectionCategory> CatCollectionCategoryModifiedByNavigations { get; set; } = new List<CatCollectionCategory>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<ColCollection> ColCollectionCreatedByNavigations { get; set; } = new List<ColCollection>();

    [InverseProperty("DeletedByNavigation")]
    public virtual ICollection<ColCollection> ColCollectionDeletedByNavigations { get; set; } = new List<ColCollection>();

    [InverseProperty("ModifiedByNavigation")]
    public virtual ICollection<ColCollection> ColCollectionModifiedByNavigations { get; set; } = new List<ColCollection>();

    [ForeignKey("CreatedBy")]
    [InverseProperty("InverseCreatedByNavigation")]
    public virtual SecAdmin? CreatedByNavigation { get; set; }

    [ForeignKey("DeletedBy")]
    [InverseProperty("InverseDeletedByNavigation")]
    public virtual SecAdmin? DeletedByNavigation { get; set; }

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<SecAdmin> InverseCreatedByNavigation { get; set; } = new List<SecAdmin>();

    [InverseProperty("DeletedByNavigation")]
    public virtual ICollection<SecAdmin> InverseDeletedByNavigation { get; set; } = new List<SecAdmin>();

    [InverseProperty("ModifiedByNavigation")]
    public virtual ICollection<SecAdmin> InverseModifiedByNavigation { get; set; } = new List<SecAdmin>();

    [ForeignKey("ModifiedBy")]
    [InverseProperty("InverseModifiedByNavigation")]
    public virtual SecAdmin? ModifiedByNavigation { get; set; }

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<SeoPageMetum> SeoPageMetumCreatedByNavigations { get; set; } = new List<SeoPageMetum>();

    [InverseProperty("DeletedByNavigation")]
    public virtual ICollection<SeoPageMetum> SeoPageMetumDeletedByNavigations { get; set; } = new List<SeoPageMetum>();

    [InverseProperty("ModifiedByNavigation")]
    public virtual ICollection<SeoPageMetum> SeoPageMetumModifiedByNavigations { get; set; } = new List<SeoPageMetum>();

    [InverseProperty("CreatedByNavigation")]
    public virtual ICollection<SldSlider> SldSliderCreatedByNavigations { get; set; } = new List<SldSlider>();

    [InverseProperty("DeletedByNavigation")]
    public virtual ICollection<SldSlider> SldSliderDeletedByNavigations { get; set; } = new List<SldSlider>();

    [InverseProperty("ModifiedByNavigation")]
    public virtual ICollection<SldSlider> SldSliderModifiedByNavigations { get; set; } = new List<SldSlider>();
}
