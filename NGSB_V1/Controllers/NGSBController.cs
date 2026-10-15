using NGSB.Models;
using NGSB.Models.Context;
using NGSB.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;

namespace NGSB.Controllers
{

    public class NGSBController : Controller
    {

        // Website ActionResults Section
        public ActionResult MainPage()
        {
            return View();
        }
        public ActionResult Register() 
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }
        public ActionResult Home()
        {
            ViewBag.WelcomeMessage = "Welcome to NGSB";
            ViewBag.WelcomeMessage2 = "Website View";
            return View();
        }

        public ActionResult Contact()
        {
            return View();
        }

        public ActionResult About()
        {
            return View();
        }

        public ActionResult Accounts()
        {
            return View();
        }

        public ActionResult Admin()
        {
            return View();
        }

        // Website ActionResult End Here




        // Class Code here
        public JsonResult ManipulateData(UserModel umodel)
        {

            umodel.FirstName = "Updated";
            umodel.MiddleName = "Updated";
            umodel.LastName = "Updated";

            return Json(umodel, JsonRequestBehavior.AllowGet);
        }

        public JsonResult CreateEmployee()
        {
            try
            {
                using (var db = new EmpContext())
                {
                    var empData = new TblEmployeesModel()
                    {
                        empFName = "Leonard",
                        empMName = "Escoto",
                        empLName = "Reforma",
                        postID = 1,
                        deptID = 1,
                        createAt = DateTime.Now,
                        updatedAt = DateTime.Now
                    };
                    
                    db.tblemployees.Add(empData);
                    db.SaveChanges();
                    
                    return Json("Employee successfully created", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(ex, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult UpdateEmployee(int id, string fname, string mname, string lname, int postId, int deptId)
        {
            try
            {
                using (var db = new EmpContext())
                {
                    var empData = db.tblemployees.Where(e => e.empID == id).FirstOrDefault();
                    
                    if (empData != null)
                    {
                        empData.empFName = fname;
                        empData.empMName = mname;
                        empData.empLName = lname;
                        empData.postID = postId;
                        empData.deptID = deptId;
                        empData.updatedAt = DateTime.Now;

                        db.tblemployees.Add(empData);
                        db.SaveChanges();

                        var allData = GetEmployeeData();
                        
                        return Json("Employee successfully updated", JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json("Employee not found", JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(ex, JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetEmployeeData()
        {
            try
            {
                using (var db = new EmpContext())
                {
                    var empdata = db.tblemployees.Select(x => x).ToList();
                    return Json(empdata, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(ex, JsonRequestBehavior.AllowGet);
            }
        }

    }





}
