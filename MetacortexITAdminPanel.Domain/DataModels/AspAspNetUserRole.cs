using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("ASP_AspNetUserRole")]
public partial class AspAspNetUserRole
{
    [Key]
    [Column("AspNetUserRoleID")]
    public int AspNetUserRoleId { get; set; }

    [StringLength(100)]
    public string RoleName { get; set; } = null!;

    public bool IsDeleted { get; set; }

    [InverseProperty("AspNetUserRole")]
    public virtual ICollection<AspAspNetUserWiseRole> AspAspNetUserWiseRoles { get; set; } = new List<AspAspNetUserWiseRole>();
}
