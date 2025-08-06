using ActionToViewEx.Models;
using Microsoft.AspNetCore.Mvc;

namespace ActionToViewEx.Controllers
{
	public class HomeController : Controller
	{
		public IActionResult Index()
		{
			ViewBag.ProductID = 1;
			ViewBag.ProductName = "Mouse";
			ViewBag.MfgName = "Intex";
			ViewBag.Price = 450;
			//	return View();
			return RedirectToAction("GetViewBag");
		}

		public IActionResult GetViewBag()
		{
			return View();
		}

		public IActionResult GetViewData()
		{
			ViewData["BookID"] = 121;
			ViewData["BookName"] = "Inside Object";
			ViewData["AuthorName"] = "Scott Guru";
			ViewData["Price"] = 5550;
			//return View();
			return RedirectToAction("ShowViewData");
		}

		public IActionResult ShowViewData()
		{
			return View();
		}

		public IActionResult GetTempData()
		{
			TempData["ProjectID"] = 121;
			TempData["ProjectName"] = "Water Autoamtion";
			TempData["CityName"] = "PCMC";
			TempData["Budget"] = "40 Cr";
			//return View();
			return RedirectToAction("ShowTempData");
		}
		public IActionResult ShowTempData()
		{
			return View();
		}

		public IActionResult GetModel()
		{
			Emp e = new Emp();
			return View(e);
		}

		public IActionResult GetEmps()
		{
			var res = Emp.GetEmps();
			return View(res);
		}

		public IActionResult GetViewModel()
		{
			Emp e = new Emp();
			Product p = new Product();
			Customer c = new Customer();
			EmpProdCustVM rec = new EmpProdCustVM() { 
			 CreditLimit=c.CreditLimit,
			 CustomerName=c.CustomerName,
			 DeptName=e.DeptName,
			 EmpName=e.EmpName,
			 MobileNo=c.MobileNo,
			 Price=p.Price,
			 ProductName=p.ProductName,
			 Salary = e.Salary
		    };
			return View(rec);
		}
	}
}
