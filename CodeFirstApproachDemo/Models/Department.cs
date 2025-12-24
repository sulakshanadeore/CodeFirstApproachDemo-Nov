using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CodeFirstApproachDemo.Models
{
    public class Department
    {
        [Key]
        public int DeptID { get; set; }


        
        public string Dname { get; set; }
        public string Location { get; set; }
        
        //1 dept -m emp//Navigation Property
      //  public  ICollection<Employee> Employees { get; set; }
    }
}
