using LogicLayer.Container;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class Employee
    {

        //private int id;
        //private string nameS;
        //private string email;
        public int employeeId { get; set; }
        public string name { get; set; }
        public string employeeEmail { get; set; }
        [Browsable(false)]
        public string employeePassword { get; set; }
        [Browsable(false)]
        public string employeePasswordSalt { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Country { get; set; }
        public string? Zipcode { get; set; }
        public DateTime? HireDate { get; set; }
        public long BSN { get; set; }
        public string Phone { get; set; }
        public int Salary { get; set; }
        public string EmployeeStatus { get; set; }
        public string EmployeeIBAN { get; set; }
        public string emergencyCont { get; set; }
        public EnumTypeOfUser EnumUserType { get; set; }
        public string EmpDepartment { get; set; }
        public int WorkLoad { get; set; }
        public bool isManager { get; set; }
      
        public string DateTime { get; set; }

        public DateTime DateOnly { get; set; }

        public Employee(int _id, string _name, string _email)
        {
            employeeId = _id;
            name = _name;
            employeeEmail = _email;
        }
        public Employee(string _name, string _email)
        {
            this.name = _name;
            this.employeeEmail = _email;
        }
        public int Id
        {
            get { return employeeId; }
            set { employeeId = value; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public Employee()
        {

        }
        public override string ToString()
        {
            
            if (EmployeeStatus == null)
            {
                return $"Name: {name} | Mail: {employeeEmail}";
            }
            else if(DateTime != null)
            {
                
                return $"Id: {employeeId}, Name: {name}, Mail: {employeeEmail}, Department: {EmpDepartment}, Status: {EmployeeStatus}, WorkLoad in hours: {WorkLoad}, Submit Sick: {DateTime}";
                
               
            }
            else
            {
                return $"Id: {employeeId}, Name: {name}, Mail: {employeeEmail}, Department: {EmpDepartment}, Status: {EmployeeStatus}, WorkLoad in hours: {WorkLoad}";
            }
            
        }


       
    }
}
