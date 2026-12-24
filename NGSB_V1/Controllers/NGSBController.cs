using Newtonsoft.Json;
using NGSB.Models;
using NGSB.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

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


        // FIREBASE CONTACTS & PAYMENT CHANNELS CRUD

        public async Task<JsonResult> GetContactsFirebase(string uid)
        {
            try
            {
                if (string.IsNullOrEmpty(uid))
                    return Json(new List<object>(), JsonRequestBehavior.AllowGet);

                var firebase = new FirebaseService();
                var contacts = await firebase.GetContactsAsync(uid);

                var result = contacts.Select(c => new
                {
                    id = c.Id,
                    name = c.Name,
                    phoneNumber = c.PhoneNumber ?? "",
                    isFavorite = c.IsFavorite,
                    banksSummary = c.BanksSummary ?? new List<string>()
                }).ToList();

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> CreateContactFirebase(string uid, string name, string phoneNumber = "", bool isFavorite = false)
        {
            try
            {
                var firebase = new FirebaseService();
                string id = await firebase.CreateContactAsync(uid, name, phoneNumber, isFavorite);
                return Json(new { success = true, id = id, message = "Contact added." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> UpdateContactFirebase(string uid, string contactId, string name, string phoneNumber = "", bool isFavorite = false)
        {
            try
            {
                var firebase = new FirebaseService();
                bool ok = await firebase.UpdateContactAsync(uid, contactId, name, phoneNumber, isFavorite);
                return Json(new { success = ok, message = ok ? "Contact updated." : "Contact not found." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteContactFirebase(string uid, string contactId)
        {
            try
            {
                var firebase = new FirebaseService();
                await firebase.DeleteContactAsync(uid, contactId);
                return Json(new { success = true, message = "Contact deleted." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<JsonResult> GetChannelsFirebase(string uid, string contactId)
        {
            try
            {
                if (string.IsNullOrEmpty(uid) || string.IsNullOrEmpty(contactId))
                    return Json(new List<object>(), JsonRequestBehavior.AllowGet);

                var firebase = new FirebaseService();
                var channels = await firebase.GetChannelsAsync(uid, contactId);

                var result = channels.Select(ch => new
                {
                    id = ch.Id,
                    bankName = ch.BankName,
                    type = ch.Type,
                    accountNumber = ch.AccountNumber,
                    accountName = ch.AccountName,
                    hasQr = ch.HasQr
                }).ToList();

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> CreateChannelFirebase(string uid, string contactId, string bankName, string type, string accountNumber, string accountName = "")
        {
            try
            {
                var firebase = new FirebaseService();
                string id = await firebase.CreateChannelAsync(uid, contactId, bankName, type, accountNumber, accountName);
                return Json(new { success = true, id = id, message = "Channel added." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> UpdateChannelFirebase(string uid, string contactId, string channelId, string bankName, string type, string accountNumber, string accountName = "")
        {
            try
            {
                var firebase = new FirebaseService();
                bool ok = await firebase.UpdateChannelAsync(uid, contactId, channelId, bankName, type, accountNumber, accountName);
                return Json(new { success = ok, message = ok ? "Channel updated." : "Channel not found." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> DeleteChannelFirebase(string uid, string contactId, string channelId)
        {
            try
            {
                var firebase = new FirebaseService();
                await firebase.DeleteChannelAsync(uid, contactId, channelId);
                return Json(new { success = true, message = "Channel deleted." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // FIREBASE USER BALANCE LOGS (Logged-in user only)
        public async Task<JsonResult> GetBalanceLogsFirebase(string uid)
        {
            try
            {
                if (string.IsNullOrEmpty(uid))
                    return Json(new List<object>(), JsonRequestBehavior.AllowGet);

                var firebase = new FirebaseService();
                var logs = await firebase.GetBalanceLogsAsync(uid);

                var result = logs.Select(l => new
                {
                    id = l.Id,
                    accountId = l.AccountId,
                    bankName = l.BankName,
                    previousBalance = l.PreviousBalance,
                    newBalance = l.NewBalance,
                    delta = l.Delta,
                    note = l.Note,
                    timestamp = l.Timestamp.ToDateTime().ToLocalTime().ToString("o")
                }).ToList();

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // FIREBASE PROFILE, CHANGE PASSWORD & RESET EMAIL

        public async Task<JsonResult> GetProfileFirebase(string uid)
        {
            try
            {
                if (string.IsNullOrEmpty(uid))
                    return Json(new { found = false }, JsonRequestBehavior.AllowGet);

                var firebase = new FirebaseService();
                var profile = await firebase.GetUserProfileAsync(uid);
                if (profile == null)
                    return Json(new { found = false }, JsonRequestBehavior.AllowGet);

                return Json(new { found = true, profile = profile }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { found = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> UpdateProfileFirebase(string uid, string firstName, string lastName)
        {
            try
            {
                var firebase = new FirebaseService();
                bool ok = await firebase.UpdateUserProfileAsync(uid, firstName, lastName);
                return Json(new { success = ok, message = ok ? "Profile updated!" : "Profile not found." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> ChangePasswordFirebase(string email, string currentPassword, string newPassword)
        {
            try
            {
                var firebase = new FirebaseService();
                var result = await firebase.ChangePasswordAsync(email, currentPassword, newPassword);
                return Json(new { success = result.Success, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> SendPasswordResetFirebase(string email)
        {
            try
            {
                var firebase = new FirebaseService();
                var result = await firebase.SendPasswordResetEmailAsync(email);
                return Json(new { success = result.Success, message = result.Message }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // FIREBASE ADMIN CMS & PUBLIC CONTENT

        // Load ALL 8 CMS sections for Admin_cms.cshtml in parallel
        public async Task<JsonResult> GetAllCmsFirebase()
        {
            try
            {
                var firebase = new FirebaseService();
                var keys = new[] { "announcements", "hero", "shortcuts", "contactInfo", "socials", "quotes", "story", "faqs" };
                var tasks = keys.ToDictionary(k => k, k => firebase.GetCmsItemsAsync(k, false));
                await Task.WhenAll(tasks.Values);

                var result = tasks.ToDictionary(kv => kv.Key, kv => kv.Value.Result);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Load only ACTIVE CMS content for public pages (Home, Accounts, Contact, About)
        public async Task<JsonResult> GetPublicCmsFirebase()
        {
            try
            {
                var firebase = new FirebaseService();
                var keys = new[] { "announcements", "hero", "shortcuts", "contactInfo", "socials", "quotes", "story", "faqs" };
                var tasks = keys.ToDictionary(k => k, k => firebase.GetCmsItemsAsync(k, true));
                await Task.WhenAll(tasks.Values);

                var result = tasks.ToDictionary(kv => kv.Key, kv => kv.Value.Result);
                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Create or Update any CMS item
        [HttpPost]
        public async Task<JsonResult> SaveCmsItemFirebase(string sectionKey, string docId, string dataJson)
        {
            try
            {
                var fields = JsonConvert.DeserializeObject<Dictionary<string, object>>(dataJson);
                var firebase = new FirebaseService();
                string savedId = await firebase.SaveCmsItemAsync(sectionKey, docId, fields);
                return Json(new { success = true, id = savedId, message = "CMS entry saved!" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Quick Active / Inactive toggle
        [HttpPost]
        public async Task<JsonResult> ToggleCmsItemFirebase(string sectionKey, string docId, bool isActive)
        {
            try
            {
                var firebase = new FirebaseService();
                await firebase.ToggleCmsItemAsync(sectionKey, docId, isActive);
                return Json(new { success = true, message = "Status updated." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Delete a CMS item
        [HttpPost]
        public async Task<JsonResult> DeleteCmsItemFirebase(string sectionKey, string docId)
        {
            try
            {
                var firebase = new FirebaseService();
                await firebase.DeleteCmsItemAsync(sectionKey, docId);
                return Json(new { success = true, message = "Entry deleted." }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // Old mySQL Code gone, transition to firebase

    }
}

