using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using AnimalHelthManagementSystem_Doc.Models;
using System.Data.Entity;

namespace AnimalHelthManagementSystem_Doc.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult About()
        {
            return View();
        }
        public ActionResult Services()
        {
            return View();
        }
        public ActionResult Gallery()
        {
            return View();
        }
        public ActionResult Contact()
        {
            return View();
        }
        public ActionResult Registration()
        {
            return View();
        }
        public ActionResult Appointment()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Contact(FeedbackData feedbackData)
        {
            using (HelthCheckupDataEntities entities = new HelthCheckupDataEntities())
            {
                if (ModelState.IsValid)
                {
                    entities.FeedbackDatas.Add(feedbackData);
                    entities.SaveChanges();
                    Response.Write("<script>alert('Feedback Send Sucessfully')</script>");
                    ModelState.Clear();
                }
            }
            return View();
        }
        [HttpPost]
        public ActionResult Registration(UserData userData)
        {
            using (HelthCheckupDataEntities entities = new HelthCheckupDataEntities())
            {
                if (ModelState.IsValid)
                {
                    entities.UserDatas.Add(userData);
                    entities.SaveChanges();
                    Response.Write("<script>alert('Registration Sucessfully')</script>");
                    ModelState.Clear();
                }
            }
            return View(userData);
        }
        [HttpPost]
        public ActionResult Appointment(AppointmentData appointmentData)
        {
            using (HelthCheckupDataEntities entities = new HelthCheckupDataEntities())
            {
                if (ModelState.IsValid)
                {
                    entities.AppointmentDatas.Add(appointmentData);
                    entities.SaveChanges();
                    Response.Write("<script>alert('Appoinment Confirm')</script>");
                    ModelState.Clear();
                }
            }
            return View(appointmentData);

        }
        [HttpPost]
        public ActionResult Login(UserData userData)
        {
            {
                using (HelthCheckupDataEntities entities = new HelthCheckupDataEntities())
                {
                    var obj = entities.UserDatas.Where(a => a.email.Equals(userData.email) && a.pass.Equals(userData.pass)).FirstOrDefault();
                    if (obj != null)
                    {
                        //Session["UserID"] = obj.UserId.ToString();
                        //Session["UserName"] = obj.email.ToString();
                        return RedirectToAction("Home/Appointment");
                    }
                }
            }
            return View(userData);
        }

    }
}