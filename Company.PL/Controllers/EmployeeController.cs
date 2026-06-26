using Company.BLL.Repostery;
using Company.DAL.Entity;
using Company.PL.Models;
using Microsoft.AspNetCore.Mvc;

namespace Company.PL.Controllers
{
    public class EmployeeController : Controller
    {

        private readonly DepartmentRepostery _departmentRepo;
        private readonly EmployeeRepostery repostery;

        public EmployeeController() {

            repostery = new EmployeeRepostery();
            _departmentRepo = new DepartmentRepostery();
        }
        public IActionResult IndexEmployee()
        {
            var employees = repostery.GetAll();
            return View(employees);
        }

        public IActionResult Create()
        {
            var departments = _departmentRepo.GetAll();
            ViewBag.Departments = departments;
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateEmployeeDto empDTO)
        {
            if (ModelState.IsValid)
            {
                var employee = new Employee
                {
                    name = empDTO.name,
                    age = empDTO.age,
                    Salary = empDTO.Salary,
                    Description = empDTO.Description,
                    DepartmentId = empDTO.DepartmentId
                };

                var count = repostery.Add(employee);
                if (count > 0)
                {
                    return RedirectToAction("IndexEmployee");
                }
            }

            // Reload departments if validation fails
            ViewBag.Departments = _departmentRepo.GetAll();
            return View(empDTO);
        }



        public IActionResult Details(int id)
        {
            var employee = repostery.GetById(id);
            return View(employee);
        }




        public IActionResult Edit(int id)
        {
            var employee = repostery.GetById(id);

            return View(employee);
        }
        [HttpPost]
        public IActionResult Edit(Employee employee)
        {

            if (ModelState.IsValid)
            {


                var count = repostery.Update(employee);
                if (count > 0)
                {

                    return RedirectToAction("IndexEmployee");
                }
            }
            return View(employee);
        }





        public IActionResult Delete(int id)
        {
            var employee = repostery.GetById(id);

            return View(employee);
        }
        [HttpPost]
        public IActionResult Delete(Employee employee)
        {
            var count = repostery.Delete(employee);
            if (count > 0)
            {
                return RedirectToAction("IndexEmployee");
            }
            return View(employee);
        }
    }
}
