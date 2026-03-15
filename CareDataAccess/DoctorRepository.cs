using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CareBusiness;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.EntityFrameworkCore;

namespace CareDataAccess;

public class DoctorRepository : IDoctorRepository
{
    private readonly HealthcareDbContext _context;

    public DoctorRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    public async Task<Doctor?> GetDoctorByIdAsync(int id)
    {
        return await _context.Doctors.FindAsync(id);
    }

    public async Task<IEnumerable<Doctor>> GetAllDoctorsAsync()
    {
        return await _context.Doctors.ToListAsync();
    }

    public async Task<IEnumerable<Doctor>> SearchDoctorsAsync(string search)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return await GetAllDoctorsAsync();
        }

        search = search.ToLower();
        return await _context.Doctors
            .Where(d => d.DoctorName.ToLower().Contains(search) 
                     || d.Specialty.ToLower().Contains(search) 
                     || d.LicenseNumber.ToLower().Contains(search))
            .ToListAsync();
    }

    public async Task<bool> AddDoctorAsync(Doctor doctor)
    {
        if (await IsLicenseNumberUniqueAsync(doctor.LicenseNumber))
        {
            await _context.Doctors.AddAsync(doctor);
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }

    public async Task<bool> IsLicenseNumberUniqueAsync(string licenseNumber)
    {
        return !await _context.Doctors.AnyAsync(d => d.LicenseNumber == licenseNumber);
    }

    public async Task<Doctor?> GetDoctorByNameAsync(string name)
    {
        return await _context.Doctors.FirstOrDefaultAsync(d => d.DoctorName == name);
    }
}
