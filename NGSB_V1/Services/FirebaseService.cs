using Google.Apis.Auth.OAuth2;
using Google.Cloud.Firestore;
using System;
using System.Configuration;
using System.IO;
using System.Web.Hosting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using NGSB.Models.Firestore;
using NGSB.Models;
using System.Linq;

namespace NGSB.Services
{
    public class FirebaseService
    {
        private static FirestoreDb _db;

        private FirestoreDb Initialize()
        {
            var credential = GoogleCredential.FromFile(Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS")
            );

            _db = new FirestoreDbBuilder
            {
                Credential = credential,
                ProjectId = Environment.GetEnvironmentVariable("FirebaseProjectID")
            }.Build();

            return _db;
        }

        public FirestoreDb GetDatabase()
        {
            if (_db == null)
            {
                Initialize();
            }

            return _db;
        }


        public static readonly HttpClient _http = new HttpClient();

        public async Task<FirebaseAuthResult> RegeisterUserAsync(string firstName, string lastName, string email, string password)
        {
            string apiKey = ConfigurationManager.AppSettings["FirebaseWebApiKey"];
            string signUpUrl = "https://identitytoolkit.googleapis.com/v1/accounts:signUp?key=" + apiKey;

            var payload = new { email = email, password = password, returnSecureToken = true };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(signUpUrl, content);
            var body = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(body);

            if (!response.IsSuccessStatusCode)
            {
                string err = json["error"]?["message"]?.ToString() ?? "Registation Failed.";
                return new FirebaseAuthResult { Success = false, Message = err };
            }
            string uid = json["localId"]?.ToString();
            string idToken = json["idToken"].ToString();

            string updateUrl = "https://identitytoolkit.googleapis.com/v1/accounts:update?key=" + apiKey;

            var updatePayload = new { idToken = idToken, displayName = firstName, returnSecureToken = false };
            var updateContent = new StringContent(JsonConvert.SerializeObject(updatePayload), Encoding.UTF8, "application/json");
            await _http.PostAsync(updateUrl, updateContent);

            var db = GetDatabase();
            var userDoc = new Dictionary<string, object>
            {
                { "firstName", firstName },
                { "lastName", lastName },
                { "email", email },
                { "createdAt", Timestamp.GetCurrentTimestamp() }
            };
            await db.Collection("users").Document(uid).SetAsync(userDoc);

            return new FirebaseAuthResult
            {
                Success = true,
                Uid = uid,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Message = "User successfully created"
            };
        }


        public async Task<FirebaseAuthResult> LoginUserAsync(string email, string password)
        {
            string apiKey = ConfigurationManager.AppSettings["FirebaseWebApiKey"];
            string signInUrl = "https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key=" + apiKey;

            var payload = new { email = email, password = password, returnSecureToken = true };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

            var response = await _http.PostAsync(signInUrl, content);
            var body = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(body);

            if (!response.IsSuccessStatusCode)
            {
                string err = json["error"]?["message"]?.ToString() ?? "Invalid Email or Password";
                return new FirebaseAuthResult { Success = false, Message = err };
            }

            string uid = json["localId"].ToString();

            // Load profile fields from users/{uid}
            var db = GetDatabase();
            var snap = await db.Collection("users").Document(uid).GetSnapshotAsync();

            string firstName = snap.Exists && snap.ContainsField("firstName") ? snap.GetValue<string>("firstName") : "";
            string lastName = snap.Exists && snap.ContainsField("lastName") ? snap.GetValue<string>("lastName") : "";

            return new FirebaseAuthResult
            {
                Success = true,
                Uid = uid,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Message = "Login successful"
            };
        }
        // 3. GET USER ACCOUNTS (users/{uid}/accounts — pinned cards first)
        public async Task<List<FirestoreAccountModel>> GetAccountsAsync(string uid)
        {
            var db = GetDatabase();
            var snapshot = await db.Collection("users")
                                   .Document(uid)
                                   .Collection("accounts")
                                   .GetSnapshotAsync();

            var list = snapshot.Documents
                               .Select(doc => doc.ConvertTo<FirestoreAccountModel>())
                               .OrderByDescending(a => a.IsPinned)
                               .ThenByDescending(a => a.UpdatedAt)
                               .ToList();

            return list;
        }

        // 4. CREATE ACCOUNT + INITIAL BALANCE LOG
        public async Task<string> CreateAccountAsync(
            string uid, string bankName, string label, string type,
            string accountNumber, double balance, string cardColor, bool isPinned)
        {
            var db = GetDatabase();
            var now = Timestamp.GetCurrentTimestamp();

            var newAccount = new FirestoreAccountModel
            {
                BankName = bankName,
                Label = label ?? "",
                Type = type, // "Bank", "E-Bank", or "E-Wallet"
                AccountNumber = accountNumber,
                Balance = balance,
                CardColor = cardColor, // "#RRGGBB"
                HasQr = false,
                IsPinned = isPinned,
                UpdatedAt = now
            };

            // AddAsync auto-generates bankCardId
            DocumentReference addedDoc = await db.Collection("users")
                                                 .Document(uid)
                                                 .Collection("accounts")
                                                 .AddAsync(newAccount);

            // Write initial balance log to users/{uid}/balanceLogs
            var log = new FirestoreBalanceLogModel
            {
                AccountId = addedDoc.Id,
                BankName = bankName,
                PreviousBalance = 0,
                NewBalance = balance,
                Delta = balance,
                Note = "Initial balance",
                Timestamp = now
            };
            await db.Collection("users").Document(uid).Collection("balanceLogs").AddAsync(log);

            return addedDoc.Id;
        }

        // 5. UPDATE ACCOUNT + LOG BALANCE CHANGE IF BALANCE CHANGED
        public async Task<bool> UpdateAccountAsync(
            string uid, string accountId, string bankName, string label, string type,
            string accountNumber, double balance, string cardColor, bool isPinned, string logNote)
        {
            var db = GetDatabase();
            var docRef = db.Collection("users").Document(uid).Collection("accounts").Document(accountId);
            var snap = await docRef.GetSnapshotAsync();

            if (!snap.Exists) return false;

            var oldAccount = snap.ConvertTo<FirestoreAccountModel>();
            double previousBalance = oldAccount.Balance;
            var now = Timestamp.GetCurrentTimestamp();

            // UpdateAsync keeps existing fields like hasQr intact
            var updates = new Dictionary<string, object>
            {
                { "bankName", bankName },
                { "label", label ?? "" },
                { "type", type },
                { "accountNumber", accountNumber },
                { "balance", balance },
                { "cardColor", cardColor },
                { "isPinned", isPinned },
                { "updatedAt", now }
            };
            await docRef.UpdateAsync(updates);

            // Android rule: log to balanceLogs whenever balance changes
            if (balance != previousBalance)
            {
                var log = new FirestoreBalanceLogModel
                {
                    AccountId = accountId,
                    BankName = bankName,
                    PreviousBalance = previousBalance,
                    NewBalance = balance,
                    Delta = balance - previousBalance,
                    Note = string.IsNullOrWhiteSpace(logNote) ? "Manual update" : logNote,
                    Timestamp = now
                };
                await db.Collection("users").Document(uid).Collection("balanceLogs").AddAsync(log);
            }

            return true;
        }

        // 6. DELETE ACCOUNT (+ CASCADE DELETE qrImages/{accountId} FOR ANDROID COMPATIBILITY)
        public async Task DeleteAccountAsync(string uid, string accountId)
        {
            var db = GetDatabase();

            await db.Collection("users").Document(uid).Collection("accounts").Document(accountId).DeleteAsync();

            // Safe even if no QR doc exists
            await db.Collection("users").Document(uid).Collection("qrImages").Document(accountId).DeleteAsync();
        }


        // FILE Upload Stuff and convert to Base64
        // Fetch QR Image
        public async Task<FirestoreQrImageModel> GetQrImageAsync(string uid,string qrId)
        {
            var db = GetDatabase();
            var snap = await db.Collection("users")
                               .Document(uid)
                               .Collection("qrImages")
                               .Document(qrId)
                               .GetSnapshotAsync();
            if (!snap.Exists) return null;
            return snap.ConvertTo<FirestoreQrImageModel>();
        }
        //Store the Image into the Firestore
        public async Task SaveQrImageAsync(string uid, string qrId, string ownerType, string qrBase64, string contactId = null)
        {

            var db = GetDatabase();
            var now = Timestamp.GetCurrentTimestamp();

            var qrDoc = new FirestoreQrImageModel
            {
                OwnerType = ownerType,
                QrBase64 = qrBase64,
                UpdateAt = now,
            };

            await db.Collection("users")
                    .Document(uid)
                    .Collection("qrImages")
                    .Document(qrId)
                    .SetAsync(qrDoc);

            if (ownerType == "account")
            {
                await db.Collection("users")
                        .Document(uid)
                        .Collection("accounts")
                        .Document(qrId)
                        .UpdateAsync(new Dictionary<string, object>
                        {
                            {"hasQr", true },
                            {"updatedAt", now }
                        });
            }

            else if (ownerType == "contact_channel" && !string.IsNullOrEmpty(contactId))
            {
                await db.Collection("users")
                        .Document(uid)
                        .Collection("contacts")
                        .Document(contactId)
                        .Collection("channels")
                        .Document(qrId)
                        .UpdateAsync(new Dictionary<string, object>
                        {
                            { "hasQr", true }
                        });
            }

        }

        //Delete IMAGE and also update the boolean of hasQr to false

        public async Task DeleteQrImageAsync(string uid, string qrId, string ownerType, string contactId = null)
        {
            var db = GetDatabase();
            var now = Timestamp.GetCurrentTimestamp();

            await db.Collection("users")
                    .Document(uid)
                    .Collection("qrImages")
                    .Document(qrId)
                    .DeleteAsync();

            if (ownerType == "account")
            {
                await db.Collection("users")
                        .Document(uid)
                        .Collection("accounts")
                        .Document(qrId)
                        .UpdateAsync(new Dictionary<string, object>
                        {
                            { "hasQr", false },
                            { "updatedAt", now }
                        });
            }
            else if (ownerType == "contact_channel" && !string.IsNullOrEmpty(contactId))
            {
                await db.Collection("users")
                        .Document(uid)
                        .Collection("contacts")
                        .Document(contactId)
                        .Collection("channels")
                        .Document(qrId)
                        .UpdateAsync(new Dictionary<string, object>
                        {
                            { "hasQr", false }
                        });
            }
        }

        // Admin Side Code

        private long EstimateSnapshotBytes(QuerySnapshot snap)
        {
            long bytes = 0;
            foreach (var doc in snap.Documents)
            {
                bytes += 32 + Encoding.UTF8.GetByteCount(JsonConvert.SerializeObject(doc.ToDictionary()));
            }
            return bytes;
        }

        public async Task<object> GetAdminDashboardDataAsync()
        {
            var db = GetDatabase();

            var usersTask = db.Collection("users").GetSnapshotAsync();
            var accountsTask = db.CollectionGroup("accounts").GetSnapshotAsync();
            var logsTask = db.CollectionGroup("balanceLogs").GetSnapshotAsync();
            var contactsTask = db.CollectionGroup("contacts").GetSnapshotAsync();
            var channelsTask = db.CollectionGroup("channels").GetSnapshotAsync();
            var qrTask = db.CollectionGroup("qrImages").GetSnapshotAsync();

            await Task.WhenAll(usersTask, accountsTask, logsTask, contactsTask, channelsTask, qrTask);

            var usersSnap = usersTask.Result;
            var accountsSnap = accountsTask.Result;
            var logsSnap = logsTask.Result;
            var contactsSnap = contactsTask.Result;
            var channelsSnap = channelsTask.Result;
            var qrSnap = qrTask.Result;

            // --- Per-Collection Estimated Storage (out of 1 GB = 1,073,741,824 bytes) ---
            var collectionStats = new[]
            {
                new { Name = "users",       Count = usersSnap.Count,    Bytes = EstimateSnapshotBytes(usersSnap) },
                new { Name = "accounts",    Count = accountsSnap.Count, Bytes = EstimateSnapshotBytes(accountsSnap) },
                new { Name = "balanceLogs", Count = logsSnap.Count,     Bytes = EstimateSnapshotBytes(logsSnap) },
                new { Name = "contacts",    Count = contactsSnap.Count, Bytes = EstimateSnapshotBytes(contactsSnap) },
                new { Name = "channels",    Count = channelsSnap.Count, Bytes = EstimateSnapshotBytes(channelsSnap) },
                new { Name = "qrImages",    Count = qrSnap.Count,       Bytes = EstimateSnapshotBytes(qrSnap) }
            };

            long totalBytes = collectionStats.Sum(c => c.Bytes);
            double usedKB = Math.Round(totalBytes / 1024.0, 2);
            double usedMB = Math.Round(totalBytes / (1024.0 * 1024.0), 3);
            double freePercent = Math.Round(100.0 - ((totalBytes / 1073741824.0) * 100.0), 3);

            // --- Table 1: Firestore Collection Storage & Health ---
            var storageTable = collectionStats.Select(c =>
            {
                double limitPct = Math.Round((c.Bytes * 100.0) / 1073741824.0, 4);
                string status = limitPct > 75 ? "Critical" : (limitPct > 40 ? "Monitor" : "Healthy");
                return new
                {
                    collection = c.Name,
                    docCount = c.Count,
                    sizeKB = Math.Round(c.Bytes / 1024.0, 2),
                    shareOfUsedPercent = totalBytes > 0 ? Math.Round((c.Bytes * 100.0) / totalBytes, 1) : 0,
                    limitPercent = limitPct,
                    status = status
                };
            }).OrderByDescending(c => c.sizeKB).ToList();

            // --- Aggregate Accounts by Type & Bank (Anonymized — No PII or Balances) ---
            int eWalletCount = 0, eBankCount = 0, bankCount = 0;
            int totalAccountsWithQr = 0;

            var bankCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var bankQrCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var bankPrimaryType = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var doc in accountsSnap.Documents)
            {
                string type = doc.ContainsField("type") ? doc.GetValue<string>("type") : "Other";
                if (type == "E-Wallet") eWalletCount++;
                else if (type == "E-Bank") eBankCount++;
                else if (type == "Bank") bankCount++;

                bool hasQr = doc.ContainsField("hasQr") && doc.GetValue<bool>("hasQr");
                if (hasQr) totalAccountsWithQr++;

                string bankName = doc.ContainsField("bankName") ? (doc.GetValue<string>("bankName") ?? "Other").Trim() : "Other";
                if (string.IsNullOrEmpty(bankName)) bankName = "Other";

                bankCounts[bankName] = bankCounts.ContainsKey(bankName) ? bankCounts[bankName] + 1 : 1;
                if (!bankPrimaryType.ContainsKey(bankName)) bankPrimaryType[bankName] = type;
                if (hasQr) bankQrCounts[bankName] = bankQrCounts.ContainsKey(bankName) ? bankQrCounts[bankName] + 1 : 1;
            }

            // --- Table 2: Anonymized Bank & Wallet Adoption Summary ---
            var banksTable = bankCounts
                .OrderByDescending(kv => kv.Value)
                .Select(kv =>
                {
                    int linked = kv.Value;
                    int qrEnabled = bankQrCounts.ContainsKey(kv.Key) ? bankQrCounts[kv.Key] : 0;
                    return new
                    {
                        bankName = kv.Key,
                        primaryType = bankPrimaryType.ContainsKey(kv.Key) ? bankPrimaryType[kv.Key] : "Other",
                        linkedCards = linked,
                        qrEnabledCards = qrEnabled,
                        qrAdoptionPercent = linked > 0 ? Math.Round((qrEnabled * 100.0) / linked, 1) : 0,
                        platformSharePercent = accountsSnap.Count > 0 ? Math.Round((linked * 100.0) / accountsSnap.Count, 1) : 0
                    };
                })
                .ToList();

            var topBanks = bankCounts.OrderByDescending(kv => kv.Value).Take(8).ToList();

            return new
            {
                cards = new CardViewModel
                {
                    TotalUsers = usersSnap.Count,
                    TotalAccounts = accountsSnap.Count,
                    AccountsWithQr = totalAccountsWithQr,
                    StorageUsedKB = usedKB,
                    StorageUsedMB = usedMB,
                    StorageFreePercent = freePercent
                },
                typeChart = new ChartViewModel
                {
                    Labels = new[] { "E-Wallet", "E-Bank", "Bank" },
                    Data = new[] { eWalletCount, eBankCount, bankCount }
                },
                bankChart = new ChartViewModel
                {
                    Labels = topBanks.Select(b => b.Key).ToArray(),
                    Data = topBanks.Select(b => b.Value).ToArray()
                },
                storageTable = storageTable,
                banksTable = banksTable
            };
        }
    }



        public class FirebaseAuthResult
        {
            public bool Success { get; set; }
            public string Uid { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public string Message { get; set; }
        }
    }