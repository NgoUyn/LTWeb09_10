using LTWeb09_Bai1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTWeb09_Bai1.Controllers
{
    public class HomeController : Controller
    {

        QL_SachDataContext data = new QL_SachDataContext();
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult DS_Menu_ChuDe()
        {
            List<ChuDe> dsCD = data.ChuDes.Take(10).ToList();
            return PartialView(dsCD);
        }
    }
}