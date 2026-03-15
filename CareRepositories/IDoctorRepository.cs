using System.Collections.Generic;
using System.Threading.Tasks;
using CareBusiness.Entities;

namespace CareRepositories;

public interface IDoctorRepository
{
    Task<Doctor?> GetDoctorByIdAsync(int id);
    Task<IEnumerable<Doctor>> GetAllDoctorsAsync();
    Task<IEnumerable<Doctor>> SearchDoctorsAsync(string search);
    Task<bool> AddDoctorAsync(Doctor doctor);
    Task<bool> IsLicenseNumberUniqueAsync(string licenseNumber);
    Task<Doctor?> GetDoctorByNameAsync(string name);
}
