using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeNamespace
{
    public class Employee
    {
        public String employeeID { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string position { get; set; }

        public Employee(string employeeID)
        {
            this.employeeID = employeeID;
        }
        public Employee(string employeeID, string firstName) : this(employeeID)
        {
            this.firstName = firstName;
        }
        public Employee(string employeeID, string firstName, string lastName) : this(employeeID, firstName)
        {
            this.lastName = lastName;
        }
        public Employee(string employeeID, string firstName, string lastName, string position) : this(employeeID, firstName, lastName)
        {
            this.position = position;
        }

    }
 }

