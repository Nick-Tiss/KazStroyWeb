using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KazStroyWeb.Models;

public partial class Sale
{
    [Key]
    [Column("SaleID")]
    public int SaleId { get; set; }

    [Column("ClientID")]
    public int ClientId { get; set; }

    [Column("WarehouseID")]
    public int WarehouseId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    public DateOnly SaleDate { get; set; }

    [StringLength(30)]
    public string? Status { get; set; }

    [ForeignKey("ClientId")]
    [InverseProperty("Sales")]
    public virtual Client Client { get; set; } = null!;

    [InverseProperty("Sale")]
    public virtual ICollection<SaleItem> SaleItems { get; set; } = new List<SaleItem>();

    [ForeignKey("UserId")]
    [InverseProperty("Sales")]
    public virtual User User { get; set; } = null!;

    [ForeignKey("WarehouseId")]
    [InverseProperty("Sales")]
    public virtual Warehouse Warehouse { get; set; } = null!;
}
