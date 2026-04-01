using EmployeeManagementADONET.IRepository;
using EmployeeManagementADONET.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace EmployeeManagementADONET.Controllers
{
    public class DepartmentMasterController : Controller

    {
       private readonly IDepartmentMasterRepository_IQ _repository;

        public DepartmentMasterController(IDepartmentMasterRepository_IQ repository)
        {  _repository = repository; }

        //GET:DepartmentMaster

        public IActionResult Index()
        {
            //var department=_repository.GetAll();
            var departments = _repository.GetAllDepartments();
          
            return View(departments);
        }

        //GETDepartmentgMaster/Details/5
        public IActionResult Details(int id)
        {
            var department=_repository.GetDepartmentsById(id);
            if(department == null) 
                return NotFound();
            return View(department);
        }
        //GET:DepartmentMaster/Create
        public IActionResult Create()
        {
            return View();
        }
        //POST:DepartmentMaster/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DepartmentMaster department)
        {
            if(ModelState.IsValid)
            {
                _repository.AddDepartment(department);
                return RedirectToAction("Index");
            }
            return View();
        }

        //GET:DepartmentMaster/Edit
        public IActionResult Edit(int id)
        {
            var department = _repository.GetDepartmentsById(id);
            if (department == null)
                return NotFound();
            return View(department);
        }

        //POST:DepartmentMaster/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, DepartmentMaster department)
        {
            if (id != department.DepartmentId)
                return NotFound();

            if (ModelState.IsValid)
            {
                _repository.UpdateDepartment(department);
                return RedirectToAction("Index");
            }
            return View(department);

        }
        public IActionResult Delete(int id)
        {
            var department=_repository.GetDepartmentsById(id);
            if (department==null)
            {
                return NotFound();
            }
            return View(department);

        }

        [HttpPost,ActionName("Delete")]
        [ValidateAntiForgeryToken]

        public IActionResult DeleteConfirmed(int id)
        {
            _repository.DeleteDepartment(id);
            return RedirectToAction("Index");
        }

    }
}
