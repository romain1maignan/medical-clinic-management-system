using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Medical_Clinic.BLL.DTO
{
    public class AuthDTO
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
    }
}
