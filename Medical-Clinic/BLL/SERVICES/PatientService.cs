using System.Collections.Generic;
using System.Linq;
using Medical_Clinic.BLL.DTO;
using Medical_Clinic.DAL;

namespace Medical_Clinic.BLL.SERVICES
{
    public class PatientService
    {
        private HealthCareClinicDB_group3Entities dbContext = new HealthCareClinicDB_group3Entities();

        public List<Patient> GetAll()
        {
            return dbContext.Patients.ToList();
        }

        public List<PatientDTO> GetAllDTO()
        {
            return dbContext.Patients
                .Select(p => new PatientDTO
                {
                    PatientId = p.PatientId,
                    FullName = p.FirstName + " " + p.LastName,
                    DateOfBirth = p.DateOfBirth,
                    PhoneNumber = p.PhoneNumber,
                    Email = p.Email
                })
                .ToList();
        }

        public void Add(PatientDTO dto)
        {
            var patient = new Patient
            {
                FirstName = dto.FullName.Split(' ')[0],
                LastName = dto.FullName.Contains(" ") ? dto.FullName.Split(' ')[1] : "",
                DateOfBirth = dto.DateOfBirth,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Address = "N/A"
            };

            dbContext.Patients.Add(patient);
            dbContext.SaveChanges();
        }

        public void Update(PatientDTO dto)
        {
            var existing = dbContext.Patients.FirstOrDefault(p => p.PatientId == dto.PatientId);

            if (existing != null)
            {
                existing.FirstName = dto.FullName.Split(' ')[0];
                existing.LastName = dto.FullName.Contains(" ") ? dto.FullName.Split(' ')[1] : "";
                existing.DateOfBirth = dto.DateOfBirth;
                existing.PhoneNumber = dto.PhoneNumber;
                existing.Email = dto.Email;

                dbContext.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var patient = dbContext.Patients.FirstOrDefault(p => p.PatientId == id);

            if (patient != null)
            {
                dbContext.Patients.Remove(patient);
                dbContext.SaveChanges();
            }
        }

        public bool Exists(int id)
        {
            return dbContext.Patients.Any(p => p.PatientId == id);
        }

        public Patient Search(int id)
        {
            return dbContext.Patients.FirstOrDefault(p => p.PatientId == id);
        }
    }
}
