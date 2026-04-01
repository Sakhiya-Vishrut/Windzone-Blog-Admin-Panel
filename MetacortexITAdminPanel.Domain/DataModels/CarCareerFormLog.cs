using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("CAR_CareerFormLogs")]
public partial class CarCareerFormLog
{
    [Key]
    [Column("CareerFormLogID")]
    public int CareerFormLogId { get; set; }

    [StringLength(150)]
    public string FullName { get; set; } = null!;

    [StringLength(150)]
    public string Email { get; set; } = null!;

    [StringLength(20)]
    public string PhoneNumber { get; set; } = null!;

    [StringLength(150)]
    public string? Position { get; set; }

    [StringLength(50)]
    public string? YearsOfExperience { get; set; }

    [StringLength(500)]
    public string? ResumeFileLink { get; set; }

    public string? Message { get; set; }

    [Column(TypeName = "timestamp without time zone")]
    public DateTime CreatedTime { get; set; }
}
