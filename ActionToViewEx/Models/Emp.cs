using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;

namespace ActionToViewEx.Models
{
	public class Emp
	{
		public Int64 EmpID { get; set; }
		public string EmpName { get; set; }
		public string DeptName { get; set; }
		public string MobileNo { get; set; }
		public string EmailID { get; set; }
		public decimal Salary { get; set; }
		public Emp()
		{
			this.EmpID = 121;
			this.EmpName = "Sunil";
			this.DeptName = "Computer";
			this.Salary = 45000;
			this.EmailID = "sunil@hotmail.com";
			this.MobileNo = "78978978978";
		}

		public static List<Emp> GetEmps()
		{ 
		    List<Emp> emps = new List<Emp>();
			emps.Add(new Emp() { EmpID = 1, EmpName = "Amit", DeptName = "Computer", EmailID = "Amit@hotmail.com", MobileNo = "987878767",Salary=89000});

			emps.Add(new Emp() { EmpID = 2, EmpName = "Ajit", DeptName = "Sales", EmailID = "ajit@gmail.com", MobileNo = "878788898",Salary=87000});

			emps.Add(new Emp() { EmpID = 3, EmpName = "Manish", DeptName = "Sales", EmailID = "manish@gmail.com", MobileNo = "878765675",Salary=19000});

			emps.Add(new Emp() { EmpID = 4, EmpName = "Nilesh", DeptName = "Purchase", EmailID = "nilesh@gmail.com", MobileNo = "786776567", Salary = 29000 });
			return emps;
		}

		

	}
}
