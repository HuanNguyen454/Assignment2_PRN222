using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBusiness.Entities;

public class Doctor
{
    [Key]
    public int ID { get; set; }

    [Required]
    [MaxLength(100)]
    public string DoctorName { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Specialty { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string LicenseNumber { get; set; } = null!;

    public int MaxPatients { get; set; }
    
    public bool Active { get; set; }

    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
