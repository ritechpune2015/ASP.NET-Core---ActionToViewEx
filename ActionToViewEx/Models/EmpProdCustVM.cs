using System.Drawing;
using System.Security.Permissions;

namespace ActionToViewEx.Models
{
	public class EmpProdCustVM
	{
		public string EmpName { get; set; }
		public string DeptName { get; set; }
		public decimal Salary { get; set; }
		public string CustomerName { get; set; }
		public string MobileNo { get; set; }
		public decimal CreditLimit { get; set; }

		public string ProductName { get; set; }
		public decimal Price { get; set; }
	}
}
