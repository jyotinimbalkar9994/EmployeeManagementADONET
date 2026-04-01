using EmployeeManagementADONET.Models;

namespace EmployeeManagementADONET.IRepository
{
    public interface IEmployeeMasterUSP
    {

        IEnumerable<EmployeeMaster> GetAllEmployees();

        DepartmentMaster GetEmployeeById(int id);

        void addEmployee(EmployeeMaster employee);

        void updateEmployee(EmployeeMaster employee);

        void deleteEmployee(int id);
    }
}
