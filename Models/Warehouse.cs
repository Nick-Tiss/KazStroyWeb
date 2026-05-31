using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KazStroyWeb.Models;

public partial class Warehouse
{
    [Key]
    [Column("WarehouseID")]
    public int WarehouseId { get; set; }

    [StringLength(100)]
    public string WarehouseName { get; set; } = null!;

    [StringLength(200)]
    public string Address { get; set; } = null!;

    [InverseProperty("Warehouse")]
    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();

    [InverseProperty("Warehouse")]
    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    [InverseProperty("Warehouse")]
    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();

    [InverseProperty("Warehouse")]
    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
