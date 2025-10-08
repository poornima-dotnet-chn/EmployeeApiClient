using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EmployeeApiClient
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        //[StringLength(30, MinimumLength = 3)]
        public string Name { get; set; }

        public string Department { get; set; }

        //[RegularExpression("^\\d{10}$")]
        public string MobileNo { get; set; }

        //[EmailAddress]
        public string Email { get; set; }
    }
}
