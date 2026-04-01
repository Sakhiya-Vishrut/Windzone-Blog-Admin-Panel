using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("CAT_CollectionCategory")]
public partial class CatCollectionCategory
{
    [Key]
    public int CollectionCategoryId { get; set; }

    [StringLength(100)]
    public string CategoryName { get; set; } = null!;

    public string? Description { get; set; }

    public int Sequence { get; set; }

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

    [InverseProperty("CollectionCategory")]
    public virtual ICollection<ColCollection> ColCollections { get; set; } = new List<ColCollection>();

    [ForeignKey("CreatedBy")]
    [InverseProperty("CatCollectionCategoryCreatedByNavigations")]
    public virtual SecAdmin? CreatedByNavigation { get; set; }

    [ForeignKey("DeletedBy")]
    [InverseProperty("CatCollectionCategoryDeletedByNavigations")]
    public virtual SecAdmin? DeletedByNavigation { get; set; }

    [ForeignKey("ModifiedBy")]
    [InverseProperty("CatCollectionCategoryModifiedByNavigations")]
    public virtual SecAdmin? ModifiedByNavigation { get; set; }
}
