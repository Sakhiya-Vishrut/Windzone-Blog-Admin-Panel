using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("CON_ContactUsLogs")]
public partial class ConContactUsLog
{
    [Key]
    [Column("ContactUsLogID")]
    public int ContactUsLogId { get; set; }

    [StringLength(150)]
    public string FullName { get; set; } = null!;

    [StringLength(20)]
    public string PhoneNumber { get; set; } = null!;

    [StringLength(250)]
    public string Subject { get; set; } = null!;

    public string Message { get; set; } = null!;

    [Column(TypeName = "timestamp without time zone")]
    public DateTime CreatedTime { get; set; }

    public string Email { get; set; } = null!;
}
