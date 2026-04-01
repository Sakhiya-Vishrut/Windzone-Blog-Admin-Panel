using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MetacortexITAdminPanel.Domain.DataModels;

[Table("COL_CollectionDownloadLog")]
public partial class ColCollectionDownloadLog
{
    [Key]
    [Column("CollectionDownloadLogID")]
    public int CollectionDownloadLogId { get; set; }

    public int? CollectionId { get; set; }

    [StringLength(20)]
    public string MobileNumber { get; set; } = null!;

    [Column(TypeName = "timestamp without time zone")]
    public DateTime CreatedTime { get; set; }

    [Column(TypeName = "character varying")]
    public string? Page { get; set; }
}
