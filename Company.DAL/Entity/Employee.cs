using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.DAL.Entity
{
    public class Employee
    {
        public int Id { get; set; }
        public String name { get; set; }

        public int age { get; set; }

        public decimal Salary { get; set; }
        public String? Description { get; set; }
        
        public int? DepartmentId { get; set; }
        public Department Department { get; set; }
        

         


    }
}
