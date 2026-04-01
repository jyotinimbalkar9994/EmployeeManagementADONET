using EmployeeManagementADONET.Models;

namespace EmployeeManagementADONET.IRepository
{
    public interface IDepartmentMasterRepository_IQ
    {
        IEnumerable<DepartmentMaster> GetAllDepartments();

        DepartmentMaster GetDepartmentsById(int id);

        void AddDepartment(DepartmentMaster department);

        void UpdateDepartment(DepartmentMaster department); 

        void DeleteDepartment(int id);

        List<DepartmentMaster> GetAllDepartmentsUsingDataAdapter();

    }
}
