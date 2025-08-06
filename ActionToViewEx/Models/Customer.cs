using System;

namespace ActionToViewEx.Models
{
	public class Customer
	{
		public Int64 CustomerID { get; set; }
		public string CustomerName { get; set; }
		public string Address { get; set; }
		public string MobileNo { get; set; }
		public decimal CreditLimit { get; set; }
		public Customer()
		{
			this.CustomerID = 121;
			this.CustomerName = "Anil";
			this.Address = "Nigdi Pune";
			this.MobileNo = "989878767";
			this.CreditLimit = 13000;
		}
	}
}
