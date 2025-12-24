using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CodeFirstApproachDemo.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }


        //[Required(ErrorMessage ="Name is required",AllowEmptyStrings =false)]
        [MaxLength(40,ErrorMessage ="Name cannot be greater than 40 characters")]
        //[MinLength(5,ErrorMessage ="min 5 chars")]
        public string EmpName { get; set; }


        [Range(10000,90000,ErrorMessage ="Salary not in range")]
        [Precision(15,2)]
        public decimal Salary { get; set; }
        //Only Navigation
     //   public Department Department { get; set; }


        public int Deptno { get; set; }
    }

}
