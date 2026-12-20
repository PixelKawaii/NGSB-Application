using NGSB.Models;
using NGSB.Models.Context;
using NGSB.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using NGSB.Services;
using System.Threading.Tasks;
using System.Web.Services.Description;
using System.IO;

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

        public ActionResult Dashboard()
        {
            return View();
        }

        public ActionResult Contacts()
        {
            return View();
        }

        public ActionResult Settings()
        {
            return View();
        }

        public ActionResult Admin()
        {
            return View();
        }

        public ActionResult Admin_cms()
        {
            return View();
        }

        // Website ActionResult End Here

        // USER CRUD METHODS 

        // 1. GET ALL USERS Register/Login

        // FireBase

        [HttpPost]
        public async Task<JsonResult> RegisterFirebase(string fname, string lname, string email, string password)
        {
            try
            {
                var firebase = new FirebaseService();
                var result = await firebase.RegeisterUserAsync(fname, lname, email, password);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { Success = false, Message = e.Message }, JsonRequestBehavior.AllowGet);
            }

        }

        [HttpPost]
        public async Task<JsonResult> LoginFirebase(string email, string password)
        {
            try
            {
                var firebase = new FirebaseService();
                var result = await firebase.LoginUserAsync(email, password);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new { Success = false, Message = e.Message }, JsonRequestBehavior.AllowGet);

            }
        }
        public async Task<JsonResult> GetAccountsFirebase(string uid)
        {
            try
            {
                if (string.IsNullOrEmpty(uid))
                    return Json(new List<object>(), JsonRequestBehavior.AllowGet);
                var firebase = new FirebaseService();
                var accounts = await firebase.GetAccountsAsync(uid);

                var result = accounts.Select(a => new
                {
                    id = a.Id,
                    bankName = a.BankName,
                    label = a.Label,
                    type = a.Type,
                    accountNumber = a.AccountNumber,
                    balance = a.Balance,
                    cardColor = a.CardColor,
                    hasQr = a.HasQr,
                    isPinned = a.IsPinned

                }).ToList();

                return Json(result, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // 2. CREATE ACCOUNT
        [HttpPost]
        public async Task<JsonResult> CreateAccountFirebase(
            string uid, string bankName, string label, string type,
            string accountNumber, double balance, string cardColor, bool isPinned = false)
        {
            try
            {
                var firebase = new FirebaseService();
                await firebase.CreateAccountAsync(uid, bankName, label, type, accountNumber, balance, cardColor, isPinned);
                return Json("Account successfully linked", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        // 3. UPDATE ACCOUNT
        [HttpPost]
        public async Task<JsonResult> UpdateAccountFirebase(
            string uid, string accountId, string bankName, string label, string type,
            string accountNumber, double balance, string cardColor, bool isPinned = false, string logNote = "")
        {
            try
            {
                var firebase = new FirebaseService();
                bool updated = await firebase.UpdateAccountAsync(uid, accountId, bankName, label, type, accountNumber, balance, cardColor, isPinned, logNote);
                return Json(updated ? "Account successfully updated" : "Account not found", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        // 4. DELETE ACCOUNT
        [HttpPost]
        public async Task<JsonResult> DeleteAccountFirebase(string uid, string accountId)
        {
            try
            {
                var firebase = new FirebaseService();
                await firebase.DeleteAccountAsync(uid, accountId);
                return Json("Account successfully deleted", JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        // FIREBASE IMAGE STORING FUNCTION

        //VIEW QR IMAGE
        public async Task<JsonResult> GetQrFirebase(string uid, string qrId)
        {
            try
            {
                var firebase = new FirebaseService();
                var qr = await firebase.GetQrImageAsync(uid, qrId);

                if (qr == null)
                {
                    return Json(new { found = false, message = "No QR image found." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    found = true,
                    ownerType = qr.OwnerType,
                    qrBase64 = qr.QrBase64
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { found = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //UPLOAD QR IMAGE (Uses your prof's HttpPostedFileBase pattern!)
        [HttpPost]
        public async Task<JsonResult> UploadQrFirebase(HttpPostedFileBase file, string uid, string qrId, string ownerType = "account", string contactId = null)
        {
            try
            {
                if (file == null || file.ContentLength == 0)
                {
                    return Json(new { success = false, message = "No file selected." }, JsonRequestBehavior.AllowGet);
                }

                // Read uploaded 1:1 cropped JPEG into bytes -> RAW Base64 (no prefix)
                byte[] bytes;
                using (var ms = new MemoryStream())
                {
                    file.InputStream.CopyTo(ms);
                    bytes = ms.ToArray();
                }
                string qrBase64 = Convert.ToBase64String(bytes);

                var firebase = new FirebaseService();
                await firebase.SaveQrImageAsync(uid, qrId, ownerType, qrBase64, contactId);

                return Json(new { success = true, message = "QR code successfully uploaded!" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //DELETE QR IMAGE
        [HttpPost]
        public async Task<JsonResult> DeleteQrFirebase(string uid, string qrId, string ownerType = "account", string contactId = null)
        {
            try
            {
                var firebase = new FirebaseService();
                await firebase.DeleteQrImageAsync(uid, qrId, ownerType, contactId);
                return Json(new { success = true, message = "QR code deleted." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<JsonResult> GetAdminDashboardFirebase()
        {
            try
            {
                var firebase = new FirebaseService();
                var data = await firebase.GetAdminDashboardDataAsync();
                return Json(data, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        }

        // Old mySQL Code
        /*
        public JsonResult GetUserData()
        {
            try
            {
                using (var db = new NGSB_Context())
                {
                    var userdata = (from u in db.tbl_users
                                    join r in db.tbl_roles on u.role_id equals r.id
                                    select new
                                    {
                                        id = u.id,
                                        FirstName = u.first_name,
                                        LastName = u.last_name,
                                        Email = u.email,
                                        Contact = u.contact,
                                        Password = u.password,
                                        role_id = u.role_id,
                                        role = r.role_name
                                    }).ToList();

                    return Json(userdata, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        // 2. CREATE USER (Used by Register and RegisterAccount)
        // [HttpPost]

        //DASHBOARD CARD
        public JsonResult GetCardData()
        {
            try
            {
                using (var db = new NGSB_Context())
                {
                    var cards = new CardViewModel
                    {
                        TotalUsers = db.tbl_users.Count(),
                        TotalAccountCreated = db.tbl_user_accounts.Count(),
                        ActiveAccount = db.tbl_user_accounts.Count(a => a.is_active)
                    };

                    return Json(cards, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult CreateUser(string fname, string lname, string email, string contact, string password, string role)
        {
            try
            {
                using (var db = new NGSB_Context())
                {
                    string roleName = string.IsNullOrEmpty(role) ? "user" : role;
                    var roleData = db.tbl_roles.Where(r => r.role_name == roleName).FirstOrDefault();

                    var userData = new Tbl_users_Model()
                    {
                        role_id = roleData != null ? roleData.id : 2,
                        first_name = fname,
                        last_name = lname,
                        email = email,
                        contact = contact,
                        password = password,
                        created_at = DateTime.Now,
                        updated_at = DateTime.Now
                    };

                    db.tbl_users.Add(userData);
                    db.SaveChanges();

                    return Json("User successfully created", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        // 3. UPDATE USER (Used by editFuncAccount)
        public JsonResult UpdateUser(int id, string fname, string lname, string email, string contact, string password, string role)
        {
            try
            {
                using (var db = new NGSB_Context())
                {
                    var userData = db.tbl_users.Where(e => e.id == id).FirstOrDefault();

                    if (userData != null)
                    {
                        userData.first_name = fname;
                        userData.last_name = lname;
                        userData.email = email;
                        userData.contact = contact;
                        userData.password = password;
                        userData.updated_at = DateTime.Now;

                        var roleData = db.tbl_roles.Where(r => r.role_name == role).FirstOrDefault();
                        if (roleData != null)
                        {
                            userData.role_id = roleData.id;
                        }

                        db.SaveChanges();

                        return Json("User successfully updated", JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json("User not found", JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        // 4. DELETE USER (Used by delFuncAccount)
        public JsonResult DeleteUser(int id)
        {
            try
            {
                using (var db = new NGSB_Context())
                {
                    var userData = db.tbl_users.Where(e => e.id == id).FirstOrDefault();

                    if (userData != null)
                    {
                        db.tbl_users.Remove(userData);
                        db.SaveChanges();

                        return Json("User successfully deleted", JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json("User not found", JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        // ACCOUNT PART
        public JsonResult GetAccountData()
        {
            try
            {
                using (var db = new NGSB_Context())
                {
                    var accdata = (from a in db.tbl_user_accounts
                                   join b in db.tbl_banks on a.bank_id equals b.id
                                   join c in db.tbl_account_categories on b.category_id equals c.id
                                   select new
                                   {
                                       id = a.id,
                                       user_id = a.user_id,
                                       bank_id = a.bank_id,
                                       account_name = b.bank_name,
                                       theme_gradient = b.theme_gradient,
                                       category_id = b.category_id,
                                       category_name = c.category_name,
                                       account_number = a.account_number,
                                       balance = a.balance,
                                       currency = a.currency,
                                       note = a.note,
                                       is_active = a.is_active
                                   }).ToList();

                    return Json(accdata, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        // GET ALL BANKS (fills the Bank / Wallet dropdown in Accounts.cshtml)
        public JsonResult GetBankData()
        {
            try
            {
                using (var db = new NGSB_Context())
                {
                    var bankdata = (from b in db.tbl_banks
                                    join c in db.tbl_account_categories on b.category_id equals c.id
                                    select new
                                    {
                                        id = b.id,
                                        bank_name = b.bank_name,
                                        theme_gradient = b.theme_gradient,
                                        category_id = b.category_id,
                                        category_name = c.category_name
                                    }).ToList();

                    return Json(bankdata, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }

        // 2. CREATE ACCOUNT / WALLET
        public JsonResult CreateAccount(int userId, int bankId, string accNum, decimal balance, string note)
        {
            try
            {
                using (var db = new NGSB_Context())
                {
                    var newAcc = new Tbl_user_accounts_Model()
                    {
                        user_id = userId,
                        bank_id = bankId,
                        account_number = accNum,
                        balance = balance,
                        currency = "PHP",
                        note = note,
                        is_active = true,
                        created_at = DateTime.Now,
                        updated_at = DateTime.Now
                    };
                    db.tbl_user_accounts.Add(newAcc);
                    db.SaveChanges();
                    return Json("Account successfully linked", JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        // 3. UPDATE ACCOUNT / WALLET
        public JsonResult UpdateAccount(int id, int bankId, string accNum, decimal balance, string note)
        {
            try
            {
                using (var db = new NGSB_Context())
                {
                    var accData = db.tbl_user_accounts.Where(e => e.id == id).FirstOrDefault();
                    if (accData != null)
                    {
                        accData.bank_id = bankId;
                        accData.account_number = accNum;
                        accData.balance = balance;
                        accData.note = note;
                        accData.updated_at = DateTime.Now;
                        db.SaveChanges();
                        return Json("Account successfully updated", JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json("Account not found", JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        // 4. DELETE ACCOUNT / WALLET
        public JsonResult DeleteAccount(int id)
        {
            try
            {
                using (var db = new NGSB_Context())
                {
                    var accData = db.tbl_user_accounts.Where(e => e.id == id).FirstOrDefault();
                    if (accData != null)
                    {
                        db.tbl_user_accounts.Remove(accData);
                        db.SaveChanges();
                        return Json("Account successfully deleted", JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json("Account not found", JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message, JsonRequestBehavior.AllowGet);
            }
        }
        */
    }
