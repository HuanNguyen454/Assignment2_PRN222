using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CareBusiness.Entities;

namespace CareRepositories;

public interface IAppointmentRepository
{
    Task<Appointment?> GetAppointmentByIdAsync(int id);
    Task<IEnumerable<Appointment>> GetAllAppointmentsAsync();
    Task<IEnumerable<Appointment>> GetAppointmentsByPatientIdAsync(int patientId);
    Task<int> GetDailyAppointmentCountForDoctorAsync(int doctorId, DateTime date);
    Task<bool> HasPatientBookedDoctorOnDateAsync(int patientId, int doctorId, DateTime date);
    Task AddAppointmentAsync(Appointment appointment);
    Task<IEnumerable<Appointment>> GetAppointmentsByDoctorIdAsync(int doctorId);
}
