using Medical_Clinic.BLL.DTO;

using Medical_Clinic.DAL;

using System;

using System.Collections.Generic;

using System.Linq;

namespace Medical_Clinic.BLL.SERVICES

{

    public class AppointmentService

    {

        private HealthCareClinicDB_group3Entities dbContext = new HealthCareClinicDB_group3Entities();

        // ADD THIS METHOD: Check for scheduling conflicts

        public bool HasSchedulingConflict(int doctorId, DateTime appointmentDate, int durationMinutes, int? excludeAppointmentId = null)

        {

            // Calculate end time in MEMORY, not in query

            DateTime appointmentEnd = appointmentDate.AddMinutes(durationMinutes);

            var conflictingAppointments = dbContext.Appointments

                .Where(a => a.DoctorId == doctorId)

                .Where(a => a.AppointmentId != excludeAppointmentId) // For updates

                .Where(a => a.Status != "Cancelled") // Don't check cancelled appointments

                .ToList() // Execute query here - bring to memory

                .Where(a =>

                {

                    // Calculate appointment end time in memory

                    DateTime existingAppointmentEnd = a.AppointmentDate.AddMinutes(30); // Assuming 30 min default

                    // Or get duration from your Appointment model if it exists

                    // DateTime existingAppointmentEnd = a.AppointmentDate.AddMinutes(a.Duration);

                    // Check for time overlap

                    return a.AppointmentDate < appointmentEnd &&

                           appointmentDate < existingAppointmentEnd;

                })

                .Any();

            return conflictingAppointments;

        }

        // UPDATE THIS METHOD: Add validation before saving

        public bool AddWithValidation(int patientId, int doctorId, int roomId, DateTime date, string reason, int durationMinutes = 30)

        {

            // Check for conflicts

            if (HasSchedulingConflict(doctorId, date, durationMinutes))

            {

                return false; // Conflict found

            }

            var a = new Appointment

            {

                PatientId = patientId,

                DoctorId = doctorId,

                RoomId = roomId,

                AppointmentDate = date,

                Reason = reason,

                Status = "Scheduled"

                // Add Duration property if your model has it

                // Duration = durationMinutes

            };

            dbContext.Appointments.Add(a);

            dbContext.SaveChanges();

            return true;

        }

        // UPDATE: Method to check if appointment can be completed

        public bool CanCompleteAppointment(int appointmentId)

        {

            var appointment = dbContext.Appointments.Find(appointmentId);

            if (appointment == null) return false;

            // Calculate in memory, not in query

            DateTime appointmentEnd = appointment.AppointmentDate.AddMinutes(30); // Or use appointment.Duration

            return appointmentEnd <= DateTime.Now;

        }

        // Original methods remain the same...

        public List<AppointmentDTO> GetAllDTO()

        {

            return dbContext.Appointments

                .Select(a => new AppointmentDTO

                {

                    AppointmentId = a.AppointmentId,

                    AppointmentDate = a.AppointmentDate,

                    Reason = a.Reason,

                    Status = a.Status,

                    PatientName = a.Patient.FirstName + " " + a.Patient.LastName,

                    DoctorName = a.Doctor.User.FirstName + " " + a.Doctor.User.LastName

                })

                .ToList();

        }

        // Original Add method (consider using AddWithValidation instead)

        public void Add(int patientId, int doctorId, int roomId, DateTime date, string reason)

        {

            var a = new Appointment

            {

                PatientId = patientId,

                DoctorId = doctorId,

                RoomId = roomId,

                AppointmentDate = date,

                Reason = reason,

                Status = "Scheduled"

            };

            dbContext.Appointments.Add(a);

            dbContext.SaveChanges();

        }

        public bool Exists(int id)

        {

            return dbContext.Appointments.Any(a => a.AppointmentId == id);

        }

        public Appointment Search(int id)

        {

            return dbContext.Appointments.FirstOrDefault(a => a.AppointmentId == id);

        }

        public void Delete(int id)

        {

            var a = dbContext.Appointments.FirstOrDefault(a2 => a2.AppointmentId == id);

            if (a != null)

            {

                dbContext.Appointments.Remove(a);

                dbContext.SaveChanges();

            }

        }

    }

}
