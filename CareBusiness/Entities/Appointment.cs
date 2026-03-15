using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CareBusiness.Entities;

public class Appointment
{
    [Key]
    public int ID { get; set; }

    public int PatientID { get; set; }
    
    [ForeignKey("PatientID")]
    public User Patient { get; set; } = null!;

    public int DoctorID { get; set; }
    
    [ForeignKey("DoctorID")]
    public Doctor Doctor { get; set; } = null!;

    public DateTime BookingDate { get; set; }
    
    public DateTime AppointmentDate { get; set; }
    
    public bool IsCancelled { get; set; }
}
