using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Advanced_1
{
    public class Employee : IEquatable<Employee> , IComparable<Employee>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public Employee(int id, string name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public override string ToString()
        {
            return $" Id = {Id} , Name = {Name} , Salary = {Salary:C}";
        }


        /// <summary>
        ///   Employee? employee = obj as Employee; -> تحت خالص شغاله  override لازم اسيب واحده من اللي انا عاملهم
        /// Employee فوق عند كلاس ال Employee : IEquatable<Employee> <- اللي تحت خالص دول هعمل بس كدا override دي احسن من كل ال
        /// 
        /// </summary>   
        public bool Equals(Employee? employee)
        {
            if (employee is not null)
                return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
            else
                return false;
           
        }

        public override bool Equals(object? obj)
        {

            #region UnSafe Casting - Explicit Casting

            //Employee employee = (Employee)obj;
            //if (employee != null)
            //    return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
            //else
            //    return false;

            #endregion

            #region Safe Way (Casting) - Is Operator

            if (obj is Employee employee)
                return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
            else
                return false;
            #endregion

            #region Safe Way ( Casting ) - As Operator

            //Employee? employee = obj as Employee;

            //if (employee != null)
            //    return employee.Id == Id && employee.Name == Name && employee.Salary == Salary;
            //else
            //    return false;

            #endregion

        }

        public int CompareTo(Employee? employee)
        {
          if (employee is null)
                return -1;
          else
                return employee.Salary.CompareTo(Salary);
        }
    }
}
