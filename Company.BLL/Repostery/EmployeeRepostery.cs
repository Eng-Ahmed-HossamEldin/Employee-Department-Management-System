using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Company.BLL.Interfaces;
using Company.DAL.Data.DbContext;
using Company.DAL.Entity;

namespace Company.BLL.Repostery
{
    public class EmployeeRepostery : IEmployeeRepostery
    {
        private readonly CompanyDBContext dBContext;


        public EmployeeRepostery()
        {

            dBContext = new CompanyDBContext();

        }
        public IEnumerable<Employee> GetAll()
        {

            return dBContext.employees.ToList();

        }

        public Employee? GetById(int id)
        {

            return dBContext.employees.Find(id);
        }

        public int Add(Employee model)
        {

            dBContext.employees.Add(model);
            return dBContext.SaveChanges();

        }


        public int Update(Employee model)
        {

            dBContext.employees.Update(model);
            return dBContext.SaveChanges();
        }

        public int Delete(Employee model)
        {

            dBContext.employees.Remove(model);
            return dBContext.SaveChanges();
        }



    }
}
