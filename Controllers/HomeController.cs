
using Lost_Find.Models;
using Lost_Find.Controllers;
using Lost_Find.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lost_Find.Controllers
{
    public class HomeController : Controller
    {
       LostFoundEntities1 db = new LostFoundEntities1();
        

        // GET: Home
        public ActionResult Home()
        {
            List<NotificationMaster>
                lst= db.NotificationMasters.OrderByDescending(X => X.NotiId).Take(3).ToList();
            return View(lst);
        }
        public ActionResult AboutUs()
        {
            return View();
        }
        public ActionResult ReportLostItem()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ReportLostItem(ReportLostItem ob)
        {
            String msg = "";
            try
            {
                ob.ReportDate = DateTime.Now;
                ob.IsFound = false;
                ob.Status = "Pending";
                db.ReportLostItems.Add(ob);
                db.SaveChanges();
                msg = "Data Successfully Added";
            }
            catch
            {
                msg = "Sorry some technical issu occured";
            }
            ViewBag.Result = msg;
            return View();
        }
        public ActionResult LostItemGallery()
        {
            return View();
        }
        public ActionResult Enquiry()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Enquiry(Enquiry ob)
        {
            String msg = "";
            try
            {
                ob.EnquiryDate = DateTime.Now;
                db.Enquiries.Add(ob);
                db.SaveChanges();
                Mailer m = new Mailer();
                ob.Message = "Thank you for mailing i will connect you shortly.";
                m.SendMyEmail(ob.Email, ob.Subject, ob.Message);
                msg = "Data Successfully Added ";
            }
            catch
            {
                msg = "Sorry data not added some technical issu occured";
            }
            ViewBag.Result1 = msg;
            return View();
            
        }
        public ActionResult ContactUs()
        {
            return View();
        }

        public ActionResult AdminLogin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult AdminLogin(Adminlogin ob)
        {
            Adminlogin lmbd = db.Adminlogins.SingleOrDefault(x =>x.Email == ob.Email && x.Password == ob.Password);
            if (lmbd != null) {
                Session["Admin"] = ob.Email;
                return RedirectToAction("Dashbord", "Admin");
            }
            else
            {
                ViewBag.Message = "Invalide Username Or Password";
                return View();
            }
                
        }
    }
}