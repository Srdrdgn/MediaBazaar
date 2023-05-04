using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        [DisplayName("Identification number")]
        public int employeeId { get; set; }
        [DisplayName("Name")]
        public string name { get; set; }
        [DisplayName("Email address")]
        public string employeeEmail { get; set; }
        [Browsable(false)]
        public string employeePassword { get; set; }
        [Browsable(false)]
        public string employeePasswordSalt { get; set; }
        [DisplayName("Home address")]
        public string? Address { get; set; }
        [DisplayName("City name")]
        public string? City { get; set; }
        [DisplayName("State name")]
        public string? State { get; set; }
        [DisplayName("Country name")]
        public string? Country { get; set; }
        [DisplayName("Zip code")]
        public string? Zipcode { get; set; }

        [DisplayName("Date of hiring")]
        public DateTime? HireDate { get; set; }

        [DisplayName("Citizen service number")]
        public long BSN { get; set; }
        [DisplayName("Phone number")]
        public string Phone { get; set; }
        [DisplayName("Salary")]
        public int Salary { get; set; }
        [DisplayName("Status of employment")]
        public string EmployeeStatus { get; set; }

        [DisplayName("IBAN number")]
        public string EmployeeIBAN { get; set; }
        [DisplayName("Emergency contact phone number")]
        public string emergencyCont { get; set; }
        [DisplayName("Type of user")]
        public EnumTypeOfUser EnumUserType { get; set; }
        [DisplayName("Department")]
        public string EmpDepartment { get; set; }
        [DisplayName("Maximum allowed work hours per week")]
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
            if (DateTime == null)
            {
                return $"Id: {employeeId}, Name: {name}, Mail: {employeeEmail}, Department: {EmpDepartment}, Status: {EmployeeStatus}, WorkLoad in hours: {WorkLoad}";
            }
            else
            {
                return $"Id: {employeeId}, Name: {name}, Mail: {employeeEmail}, Department: {EmpDepartment}, Status: {EmployeeStatus}, WorkLoad in hours: {WorkLoad}, Submit Sick: {DateTime}";
            }
        }


        //public EnumTypeOfUser SetType(string type)
        //{
        //    EnumTypeOfUser setType = EnumTypeOfUser.EMPLOYEE;

        //    switch (type)
        //    {
        //        case "EMPLOYEE":
        //            setType = EnumTypeOfUser.EMPLOYEE;
        //            break;
        //        case "HR":
        //            setType = EnumTypeOfUser.HR;
        //            break;
        //        case "STOREMANAGER":
        //            setType = EnumTypeOfUser.STOREMANAGER;
        //            break;
        //        case "WAREHOUSEMANAGER":
        //            setType = EnumTypeOfUser.WAREHOUSEMANAGER;
        //            break;
        //        case "ADMIN":
        //            setType = EnumTypeOfUser.ADMIN;
        //            break;
        //    }
        //    return setType;
        //}
    }
}
