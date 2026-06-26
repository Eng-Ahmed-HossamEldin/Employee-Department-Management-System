namespace Company.PL.Models
{
    public class CreateEmployeeDto
    {

        public String name { get; set; }

        public int age { get; set; }

        public decimal Salary { get; set; }
        public String Description { get; set; }

        public int DepartmentId { get; set; }
    }
}
