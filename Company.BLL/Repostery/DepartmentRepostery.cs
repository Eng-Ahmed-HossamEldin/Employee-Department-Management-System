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
    public class DepartmentRepostery : IDepartmentRepostery
    {
        private readonly CompanyDBContext dBContext;


        public DepartmentRepostery() {

            dBContext = new CompanyDBContext();

        }
        public IEnumerable<Department> GetAll()
        {
  
            return dBContext.departments.ToList();

        }

        public Department? GetById(int id)
        {
          
            return dBContext.departments.Find(id);
        }

        public int Add(Department model)
        {
          
            dBContext.departments.Add(model);
            return dBContext.SaveChanges();

        }

    
        public int Update(Department model)
        {
            
            dBContext.departments.Update(model);
            return dBContext.SaveChanges();
        }
        
        public int Delete(Department model)
        {
            
            dBContext.departments.Remove(model);
            return dBContext.SaveChanges();
        }
    }
}
