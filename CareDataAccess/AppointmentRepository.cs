using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CareBusiness;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.EntityFrameworkCore;

namespace CareDataAccess;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly HealthcareDbContext _context;

    public AppointmentRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    public async Task<Appointment?> GetAppointmentByIdAsync(int id)
    {
        return await _context.Appointments
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.ID == id);
    }

    public async Task<IEnumerable<Appointment>> GetAllAppointmentsAsync()
    {
        return await _context.Appointments
            .Include(a => a.Doctor)
            .Include(a => a.Patient)
            .ToListAsync();
    }

    public async Task<IEnumerable<Appointment>> GetAppointmentsByPatientIdAsync(int patientId)
    {
        return await _context.Appointments
            .Include(a => a.Doctor)
            .Where(a => a.PatientID == patientId)
            .ToListAsync();
    }

    public async Task<int> GetDailyAppointmentCountForDoctorAsync(int doctorId, DateTime date)
    {
        return await _context.Appointments
            .Where(a => a.DoctorID == doctorId && a.AppointmentDate.Date == date.Date && !a.IsCancelled)
            .CountAsync();
    }

    public async Task<bool> HasPatientBookedDoctorOnDateAsync(int patientId, int doctorId, DateTime date)
    {
        return await _context.Appointments
            .AnyAsync(a => a.PatientID == patientId && a.DoctorID == doctorId && a.AppointmentDate.Date == date.Date && !a.IsCancelled);
    }

    public async Task AddAppointmentAsync(Appointment appointment)
    {
        await _context.Appointments.AddAsync(appointment);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Appointment>> GetAppointmentsByDoctorIdAsync(int doctorId)
    {
        return await _context.Appointments
            .Include(a => a.Patient)
            .Where(a => a.DoctorID == doctorId && !a.IsCancelled)
            .OrderBy(a => a.AppointmentDate)
            .ToListAsync();
    }
}
