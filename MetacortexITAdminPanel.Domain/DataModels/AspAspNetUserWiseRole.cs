using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("ASP_AspNetUserWiseRole")]
public partial class AspAspNetUserWiseRole
{
    [Key]
    [Column("AspNetUserWiseRoleID")]
    public int AspNetUserWiseRoleId { get; set; }

    [Column("AspNetUserID")]
    public int AspNetUserId { get; set; }

    [Column("AspNetUserRoleID")]
    public int AspNetUserRoleId { get; set; }

    [ForeignKey("AspNetUserId")]
    [InverseProperty("AspAspNetUserWiseRoles")]
    public virtual AspAspNetUser AspNetUser { get; set; } = null!;

    [ForeignKey("AspNetUserRoleId")]
    [InverseProperty("AspAspNetUserWiseRoles")]
    public virtual AspAspNetUserRole AspNetUserRole { get; set; } = null!;
}
