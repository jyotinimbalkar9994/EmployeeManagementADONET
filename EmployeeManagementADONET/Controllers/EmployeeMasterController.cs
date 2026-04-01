using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementADONET.Controllers
{
    public class EmployeeMasterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
