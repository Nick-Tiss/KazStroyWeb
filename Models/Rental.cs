using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace KazStroyWeb.Models;

public partial class Rental
{
    [Key]
    [Column("RentalID")]
    public int RentalId { get; set; }

    [Column("EquipmentID")]
    public int EquipmentId { get; set; }

    [Column("ClientID")]
    public int ClientId { get; set; }

    [Column("UserID")]
    public int UserId { get; set; }

    public DateOnly RentalStartDate { get; set; }

    public DateOnly RentalEndDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    [ForeignKey("ClientId")]
    [InverseProperty("Rentals")]
    public virtual Client Client { get; set; } = null!;

    [ForeignKey("EquipmentId")]
    [InverseProperty("Rentals")]
    public virtual Equipment Equipment { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("Rentals")]
    public virtual User User { get; set; } = null!;
}
