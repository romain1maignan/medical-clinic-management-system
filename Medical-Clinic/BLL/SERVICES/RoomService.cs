using System.Collections.Generic;
using System.Linq;
using Medical_Clinic.BLL.DTO;
using Medical_Clinic.DAL;

namespace Medical_Clinic.BLL.SERVICES
{
    public class RoomService
    {
        private HealthCareClinicDB_group3Entities dbContext = new HealthCareClinicDB_group3Entities();

        public List<RoomDTO> GetAllDTO()
        {
            return dbContext.Rooms
                .Select(r => new RoomDTO
                {
                    RoomId = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    RoomType = r.RoomType
                })
                .ToList();
        }

        public List<Room> GetAll()
        {
            return dbContext.Rooms.ToList();
        }
    }
}
