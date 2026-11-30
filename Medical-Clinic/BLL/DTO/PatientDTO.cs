using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical_Clinic.BLL.DTO
{

    public class PatientDTO
    {
        public int PatientId { get; set; }
        public string FullName { get; set; }  // FirstName + LastName
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }
}
