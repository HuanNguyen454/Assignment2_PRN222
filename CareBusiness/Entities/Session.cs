using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBusiness.Entities;

public class Session
{
    [Key]
    [MaxLength(50)]
    public string SessionID { get; set; } = null!;

    public int UserID { get; set; }
    
    [ForeignKey("UserID")]
    public User User { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }
}
