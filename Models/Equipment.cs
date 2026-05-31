using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KazStroyWeb.Models;

public partial class Equipment
{
    [Key]
    [Column("EquipmentID")]
    public int EquipmentId { get; set; }

    [Column("ProductID")]
    public int ProductId { get; set; }

    [Column("WarehouseID")]
    public int WarehouseId { get; set; }

    [StringLength(100)]
    public string? SerialNumber { get; set; }

    [StringLength(50)]
    public string Status { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("Equipment")]
    public virtual Product Product { get; set; } = null!;

    [InverseProperty("Equipment")]
    public virtual ICollection<Rental> Rentals { get; set; } = new List<Rental>();

    [ForeignKey("WarehouseId")]
    [InverseProperty("Equipment")]
    public virtual Warehouse Warehouse { get; set; } = null!;
}
