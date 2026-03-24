using Lost_Find.Controllers;
using Lost_Find.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lost_Find.Controllers 
{
    public class AdminController : Controller
    {
        LostFoundEntities1 db = new LostFoundEntities1();
        // GET: Admin
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Notification()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Notification(NotificationMaster nm)
        {
            String msg = "";
            try
            {
                nm.AddedOn = DateTime.Now;
                    db.NotificationMasters.Add(nm);
                db.SaveChanges();
                msg = "Notification Added successfully";
            }
            catch
            {
                msg = "Sorry Some technical issu occured";

            }
            return View();
        }

        public ActionResult ManageEnquiry()
        {
            List<Enquiry> lst = db.Enquiries.ToList();
            return View(lst);
        }

        public ActionResult Dashbord()
        {
            return View();
        }

        public ActionResult DeleteEnquiry(int id)
        {
            String msg = "";
            try
            {
            Enquiry em = db.Enquiries.Find(id);
                if (em != null)
                {
                    db.Enquiries.Remove(em);
                    db.SaveChanges();
                    msg = "Record Deleted Successfully";
                }
                else
                {
                    msg = "Soory not deleted";
                }
            }
            catch
            {
                msg = "Sorry Technical issu occured";
            }
            TempData["Message"] = msg;
            return RedirectToAction("ManageEnquiry");
        
        }

        public ActionResult ManageReportLostItem()
        {
            List<ReportLostItem> lst = db.ReportLostItems.ToList();
            return View(lst);
        }

        public ActionResult UpdateReportLostItem(int id)
        {
            ReportLostItem oneItem = db.ReportLostItems.Find(id);
            return View(oneItem);
        }
        [HttpPost]
        public ActionResult UpdateReportLostItem(ReportLostItem ob)
        {
            String msg = "";
            try
            {
                ReportLostItem em = db.ReportLostItems.SingleOrDefault(x=> x.ItemId == ob.ItemId);
                if (em != null)
                {
                    em.ItemName = ob.ItemName;
                    em.ItemId = ob.ItemId;
                    em.ReportDate = ob.ReportDate;
                    em.Name = ob.Name;
                    em.IsFound = Convert.ToBoolean(ob.IsFound);
                    em.Status = ob.Status;
                    em.Location = ob.Location;
                    em.MobileNo = ob.MobileNo;
                    db.SaveChanges();
                    msg = "Record Update Successfully";
                }
                else
                {
                    msg = "Soory not Updated";
                }
            }
            catch
            {
                msg = "Sorry Technical issu occured";
            }
            TempData["Message"] = msg;
            return RedirectToAction("ManageReportLostItem");

        }


    }
}