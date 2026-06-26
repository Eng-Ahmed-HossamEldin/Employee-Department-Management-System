using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Company.DAL.Entity;

namespace Company.BLL.Interfaces
{
    internal interface IEmployeeRepostery
    {

        IEnumerable<Employee> GetAll();
        Employee? GetById(int id);
        int Add(Employee model);
        int Update(Employee model);
        int Delete(Employee model);

    }
}
