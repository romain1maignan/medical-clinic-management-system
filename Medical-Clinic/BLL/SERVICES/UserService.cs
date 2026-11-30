using System.Collections.Generic;
using System.Linq;
using Medical_Clinic.BLL.DTO;
using Medical_Clinic.DAL;

namespace Medical_Clinic.BLL.SERVICES
{
    public class UserService
    {
        private HealthCareClinicDB_group3Entities dbContext = new HealthCareClinicDB_group3Entities();

        // Return all users (entities)
        public List<User> GetAll()
        {
            return dbContext.Users.ToList();
        }

        // Return all users as DTO
        public List<UserDTO> GetAllDTO()
        {
            return dbContext.Users
                .Select(u => new UserDTO
                {
                    UserId = u.UserId,
                    FullName = u.FirstName + " " + u.LastName,
                    Role = u.Role
                })
                .ToList();
        }

        // Add a new user
        public void Add(UserDTO dto, string username, string password)
        {
            var user = new User
            {
                Username = username,
                Password = password,
                FirstName = dto.FullName.Split(' ')[0],
                LastName = dto.FullName.Contains(" ") ? dto.FullName.Split(' ')[1] : "",
                Role = dto.Role,
                Email = ""  // can be updated in UI
            };

            dbContext.Users.Add(user);
            dbContext.SaveChanges();
        }

        // Update existing user
        public void Update(UserDTO dto)
        {
            var existing = dbContext.Users.FirstOrDefault(u => u.UserId == dto.UserId);

            if (existing != null)
            {
                existing.FirstName = dto.FullName.Split(' ')[0];
                existing.LastName = dto.FullName.Contains(" ") ? dto.FullName.Split(' ')[1] : "";
                existing.Role = dto.Role;

                dbContext.SaveChanges();
            }
        }

        // Delete user
        public void Delete(int id)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.UserId == id);

            if (user != null)
            {
                dbContext.Users.Remove(user);
                dbContext.SaveChanges();
            }
        }

        // Check if user exists
        public bool Exists(int id)
        {
            return dbContext.Users.Any(u => u.UserId == id);
        }

        // Search user by ID
        public User Search(int id)
        {
            return dbContext.Users.FirstOrDefault(u => u.UserId == id);
        }
    }
}
