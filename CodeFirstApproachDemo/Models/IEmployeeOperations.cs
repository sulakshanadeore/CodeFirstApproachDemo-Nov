namespace CodeFirstApproachDemo.Models
{
    public interface IEmployeeOperations
    {
        IEnumerable<Employee> ListAllEmployess();

        Employee FindEmployeeByID(int id);  
        Employee FindEmployeeByName(string name);

        void CreateEmployee(Employee employee);

        void DeleteEmployee(int id);

        void UpdateEmployee(int id,Employee employee);
    }

    public class EmployeeRepository : IEmployeeOperations
    {

        private readonly HRContext _context;
        public EmployeeRepository(HRContext context)
        {
                _context=context;
        }
        public void CreateEmployee(Employee employee)
        {
            _context.Add(employee);
            _context.SaveChanges();
        }

        public void DeleteEmployee(int id)
        {
            Employee emp=_context.Employees.Find(id);
            _context.Remove(emp);
            _context.SaveChanges();
        }

        public Employee FindEmployeeByID(int id)
        {
            Employee emp = _context.Employees.Find(id);
            return emp;
        }

        public Employee FindEmployeeByName(string name)
        {
            Employee emp=_context.Employees.Where(n=>n.EmpName==name).FirstOrDefault();
            return emp;
        }

        public IEnumerable<Employee> ListAllEmployess()
        {
            return _context.Employees.AsEnumerable();
        }

        public void UpdateEmployee(int id, Employee employee)
        {
            Employee emp = _context.Employees.Find(id);
            //emp.EmployeeID = employee.EmployeeID;--- this is identity field
            emp.EmpName = employee.EmpName;
            emp.Salary= employee.Salary; 
            emp.Deptno=employee.Deptno; 
         //   emp.Department.DeptID=employee.Department.DeptID;
            _context.SaveChanges();
        }
    }
}
