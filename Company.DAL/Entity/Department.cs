using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.DAL.Entity
{
    public class Department
    {
        public int Id { get; set; }
        public String Code { get; set; }
        public String name { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<Employee> Employees { get; set; }

    }
}
