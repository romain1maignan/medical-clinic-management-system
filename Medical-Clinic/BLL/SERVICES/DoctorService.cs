using System;
using System.Collections.Generic;
using System.Linq;
using Medical_Clinic.BLL.DTO;
using Medical_Clinic.DAL;
using System.Data.Entity;

namespace Medical_Clinic.BLL.SERVICES
{
    public class DoctorService
    {
        private HealthCareClinicDB_group3Entities db;

        public DoctorService()
        {
            db = new HealthCareClinicDB_group3Entities();
        }

        // ✅ FORCE CONTEXT REFRESH
        private void ResetContext()
        {
            if (db != null)
                db.Dispose();

            db = new HealthCareClinicDB_group3Entities();
        }

        // ========================
        // ✅ LOAD / REFRESH
        // ========================
        public List<DoctorDTO> GetAllDTO()
        {
            ResetContext();

            return db.Doctors
                .Include(d => d.User)   // ✅ REQUIRED
                .OrderBy(d => d.DoctorId)
                .Select(d => new DoctorDTO
                {
                    DoctorId = d.DoctorId,
                    FullName = d.User.FirstName + " " + d.User.LastName,
                    Specialization = d.Specialization
                })
                .ToList();
        }

        // ========================
        // ✅ ADD
        // ========================
        public void Add(DoctorDTO dto)
        {
            try
            {
                ResetContext();

                if (string.IsNullOrWhiteSpace(dto.FullName))
                    throw new Exception("Doctor name required.");

                if (string.IsNullOrWhiteSpace(dto.Specialization))
                    throw new Exception("Specialization required.");

                var names = dto.FullName.Trim().Split(' ');

                if (names.Length < 2)
                    throw new Exception("Enter first and last name.");

                // ✅ UNIQUE USERNAME
                string baseUsername = names[0].ToLower() + "." + names[1].ToLower();
                string username = baseUsername;
                int counter = 1;

                while (db.Users.Any(u => u.Username == username))
                {
                    username = baseUsername + counter;
                    counter++;
                }

                string email = username + "@clinic.com";
                string phone = "555" + DateTime.Now.Ticks.ToString().Substring(8);

                var user = new User
                {
                    FirstName = names[0],
                    LastName = names[1],
                    Username = username,
                    Password = "1234",
                    Role = "Doctor",
                    Email = email,
                    Phone = phone,
                    IsActive = true,
                    CreatedOn = DateTime.Now
                };

                db.Users.Add(user);
                db.SaveChanges();

                var doctor = new Doctor
                {
                    UserId = user.UserId,
                    Specialization = dto.Specialization,
                    CreatedOn = DateTime.Now,
                    IsAvailable = true
                };

                db.Doctors.Add(doctor);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.InnerException?.Message ?? ex.Message);
            }
        }

        // ========================
        // ✅ UPDATE
        // ========================
        public void Update(DoctorDTO dto)
        {
            try
            {
                ResetContext();

                var doctor = db.Doctors
                               .Include(d => d.User)
                               .FirstOrDefault(d => d.DoctorId == dto.DoctorId);

                if (doctor == null)
                    throw new Exception("Doctor not found.");

                var names = dto.FullName.Trim().Split(' ');

                if (names.Length < 2)
                    throw new Exception("Enter first and last name.");

                doctor.User.FirstName = names[0];
                doctor.User.LastName = names[1];
                doctor.Specialization = dto.Specialization;

                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.InnerException?.Message ?? ex.Message);
            }
        }

        // ========================
        // ✅ DELETE
        // ========================
        public void Delete(int id)
        {
            try
            {
                ResetContext();

                var doctor = db.Doctors.FirstOrDefault(d => d.DoctorId == id);

                if (doctor == null)
                    throw new Exception("Doctor not found.");

                var user = db.Users.FirstOrDefault(u => u.UserId == doctor.UserId);

                db.Doctors.Remove(doctor);

                if (user != null)
                    db.Users.Remove(user);

                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
