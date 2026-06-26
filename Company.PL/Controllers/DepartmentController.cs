using Company.BLL.Repostery;
using Company.DAL.Entity;
using Company.PL.Models;
using Microsoft.AspNetCore.Mvc;

namespace Company.PL.Controllers
{
    
    public class DepartmentController : Controller
    {
        private readonly DepartmentRepostery repostery;

        public DepartmentController() {

            repostery = new DepartmentRepostery();

        }


        public IActionResult Index()
        {
           var departments = repostery.GetAll();
            return View(departments);
        }

        public IActionResult Create()
        {
            
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateDepartmentDto depDTO)
        {
            if (ModelState.IsValid)
            {

            
            var department = new Department() {
              Code = depDTO.Code,
              name = depDTO.name,
              CreatedAt = depDTO.CreatedAt,

            };
                var count = repostery.Add(department);
                if (count > 0)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(depDTO);
        }



        public IActionResult Details(int id)
        {
            var department = repostery.GetById(id);

            return View(department);
        }




        public IActionResult Details2(int id)
        {
            var department = repostery.GetById(id);

            return View(department);
        }
        public IActionResult Edit(int id)
        {
            var department = repostery.GetById(id);

            return View(department);
        }
        [HttpPost]
        public IActionResult Edit(Department department)
        {
            if (ModelState.IsValid)
            {


              
                var count = repostery.Update(department);
                if (count > 0)
                {
                    return RedirectToAction("Index");
                }
            }
            return View(department);
        }

        public IActionResult Delete(int id)
        {
            var department = repostery.GetById(id);

            return View(department);
        }


        [HttpPost]
        public IActionResult Delete(Department department)
        {
            var count = repostery.Delete(department);
            if (count > 0) {
                return RedirectToAction("Index");
            }
            return View(department);
        }

    }
}
