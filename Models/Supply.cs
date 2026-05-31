using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KazStroyWeb.Models;

[Table("Supply")]
public partial class Supply
{
    [Key]
    [Column("SupplyID")]
    public int SupplyId { get; set; }

    [Column("SupplierID")]
    public int SupplierId { get; set; }

    [Column("WarehouseID")]
    public int WarehouseId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    public DateOnly InvoiceDate { get; set; }

    [StringLength(30)]
    public string Status { get; set; } = "Черновик";

    [ForeignKey("SupplierId")]
    [InverseProperty("Supplies")]
    public virtual Supplier Supplier { get; set; } = null!;

    [InverseProperty("Supply")]
    public virtual ICollection<SupplyItem> SupplyItems { get; set; } = new List<SupplyItem>();

    [ForeignKey("UserId")]
    [InverseProperty("Supplies")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("WarehouseId")]
    [InverseProperty("Supplies")]
    public virtual Warehouse Warehouse { get; set; } = null!;
}
