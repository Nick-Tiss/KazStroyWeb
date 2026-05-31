using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KazStroyWeb.Models;

public partial class SupplyItem
{
    [Key]
    [Column("SupplyItemID")]
    public int SupplyItemId { get; set; }

    [Column("SupplyID")]
    public int SupplyId { get; set; }

    [Column("ProductID")]
    public int ProductId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal Quantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Price { get; set; }

    [ForeignKey("ProductId")]
    [InverseProperty("SupplyItems")]
    public virtual Product Product { get; set; } = null!;

    [ForeignKey("SupplyId")]
    [InverseProperty("SupplyItems")]
    public virtual Supply Supply { get; set; } = null!;
}
