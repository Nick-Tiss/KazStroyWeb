using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KazStroyWeb.Models;

public partial class User
{
    [Key]
    [Column("UserID")]
    public int UserId { get; set; }

    [StringLength(100)]
    public string FullName { get; set; } = null!;

    [StringLength(50)]
    public string Role { get; set; } = null!;

    [StringLength(50)]
    public string Login { get; set; } = null!;

    [StringLength(200)]
    public string PasswordHash { get; set; } = null!;

    [Column("WarehouseID")]
    public int? WarehouseId { get; set; }

    [InverseProperty("User")]
    public virtual ICollection<Rental> Rentals { get; set; } = new List<Rental>();

    [InverseProperty("User")]
    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    [InverseProperty("User")]
    public virtual ICollection<Supply> Supplies { get; set; } = new List<Supply>();

    [ForeignKey("WarehouseId")]
    [InverseProperty("Users")]
    public virtual Warehouse? Warehouse { get; set; }
}
