using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("SLD_Sliders")]
public partial class SldSlider
{
    [Key]
    public int SliderId { get; set; }

    public string SliderImagePath { get; set; } = null!;

    [StringLength(255)]
    public string? AlternateText { get; set; }

    public int Sequence { get; set; }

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
    [InverseProperty("SldSliderCreatedByNavigations")]
    public virtual SecAdmin CreatedByNavigation { get; set; } = null!;

    [ForeignKey("DeletedBy")]
    [InverseProperty("SldSliderDeletedByNavigations")]
    public virtual SecAdmin? DeletedByNavigation { get; set; }

    [ForeignKey("ModifiedBy")]
    [InverseProperty("SldSliderModifiedByNavigations")]
    public virtual SecAdmin? ModifiedByNavigation { get; set; }
}
