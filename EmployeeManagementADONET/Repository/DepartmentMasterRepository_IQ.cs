using EmployeeManagementADONET.IRepository;
using EmployeeManagementADONET.Models;
using System.Data;


namespace EmployeeManagementADONET.Repository
{
    public class DepartmentMasterRepository_IQ: IDepartmentMasterRepository_IQ
    {
        private readonly string _connectionString;
        public DepartmentMasterRepository_IQ(IConfiguration configuration)
        {
            var connection = configuration.GetConnectionString("EMPwithADONET");
            if
        }


        public void AddDepartment(DepartmentMaster department)
        {
            using (var conn= new Sqlconnection(_connectionString))
            {
                var cmd = new SqlCommand("INSERT INTO DepartmentMasters (DepartmentName) VALUES (@DepartmentName)", conn);
                cmd.Parameters.AddWithValue("@DepartmentName", department.DepartmentName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateDepartment(DepartmentMaster department)
        {
            using (var conn=new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand("UPDATE DepartmentMasters SET DepartmentName=@DepartmentName WHERE DepartmentId", conn);
                cmd.Parameters.AddWithValue("@DepartmentName", department.DepartmentName);
                cmd.Parameters.AddWithValue("@DepartmentId", department.DepartmentId);
                conn.Open();    
                cmd.ExecuteNonQuery();

            }
        }

        public void DeleteDepartment(int id)
        {
            using (var conn= new SqlConnection(_connectionString))
            {
                var cmd=new SqlCommand("DELETE FROM DepartmentMasters WHERE DepartmentId=@Id",conn);
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<DepartmentMaster> GetAllDepartmentsUsingDataAdapter()
        {
            List<DepartmentMaster>departmentMasters = new List<DepartmentMaster>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT DepartmentId, DeparmentName FROM DepartmentMasters";
                SqlDataAdapter adapter=new SqlDataAdapter(query,conn);
                DataSet ds = new DataSet();
                adapter.Fill(ds,"DepartmentMasters");
                var table=ds.Tables["DepartmentMasters"];
                if(table != null)
                {
                    foreach (DataRow row )
                    {
                        
                    }
                }

            }

        }

    }
}
