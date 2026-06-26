using Company.DAL.Entity;

namespace Company.PL.Models
{
    public class CreateDepartmentDto
    {
        public String Code { get; set; }
        public String name { get; set; }
        public DateTime CreatedAt { get; set; }
        


    }
}
