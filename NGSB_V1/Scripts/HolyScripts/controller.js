app.controller("NGSBController", function ($scope, NGSBService) {
    //15% of this file is comment tbh
    // Machine Problem Section Below


    // New CODE using Firestore (firebase)

    $scope.AccountArray = [];
    $scope.selectedAccountIndex = null;
    $scope.Bank = [];

    $scope.Register = function () {
        if (!$scope.txtFirstName || !$scope.txtLastName || !$scope.txtEmail || !$scope.txtPassword)
        {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields *",
                icon: "warning"
            });
            return;
        }

        NGSBService.RegisterFirebaseFunc(
            $scope.txtFirstName,
            $scope.txtLastName,
            $scope.txtEmail,
            $scope.txtPassword
        ).then(function (response) {
            if (response.data.Success) {
                Swal.fire({
                    title: "Good job!",
                    text: response.data.Message,
                    icon: "success"
                }).then(function () {
                    $scope.Clear();
                    $scope.PageGo("Login");
                });
            } else {
                Swal.fire({
                    title: "Registration Failed",
                    text: response.data.Message,
                    icon: "error"
                });
            }
        }, function (error) {
            Swal.fire({
                title: "Error",
                text: "Failed to connect to server",
                icon: "error"
            });
        });
    };

    //Login for firebase Auth
    $scope.Login = function () {
        if (!$scope.txtEmail || !$scope.txtPassword) {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields *",
                icon: "warning"
            });
            return;
        } if ($scope.txtEmail === "admin@123" && $scope.txtPassword === "001") {
            Swal.fire({
                title: "Success",
                text: "Welcome Back Admin",
                icon: "success"
            }).then(function () {
                $scope.PageGo("Admin");
            });
            return;
        }

        NGSBService.LoginFirebaseFunc($scope.txtEmail, $scope.txtPassword).then(function (response) {
            if (response.data.Success) {
                sessionStorage.userId = response.data.Uid;

                Swal.fire({
                    title: "Success",
                    text: "Welcome Back " + response.data.FirstName + " " + response.data.LastName,
                    icon: "success"
                }).then(function () {
                    $scope.PageGo("Home");
                });
            } else {
                Swal.fire({
                    title: "Login Failed",
                    text: response.data.Message || "Invalid Email or Password",
                    icon: "error"
                });
            }
        }, function (error) {
            Swal.fire({ title: "Error", text: "Failed to connect to server", icon: "error" });
        });
    };

    $scope.UserAccounts = [];
    $scope.AccountTypes = ["E-Wallet", "E-Bank", "Bank"];
    $scope.isEditingAccount = false;
    $scope.accForm = {
        id: null,
        bankName: "",
        label: "",
        type: "E-Wallet",
        accountNumber: "",
        balance: 0,
        cardColor: "#0070E0",
        isPinned: false,
        logNote: ""

    };

    $scope.getTypeIcon = function (type) {
        if (type === "E-Wallet") return "account_balance_wallet";
        return "account_balance";
    };

    $scope.loadAccountsFromDb = function () {
        var uid = sessionStorage.userId;
        if (!uid) return;
        NGSBService.GetAccountsFirebaseFunc(uid).then(function (response) {
            if (Array.isArray(response.data)) {
                $scope.UserAccounts = response.data;
            }
        });
    };
    $scope.loadAccountsFromDb();

    $scope.openAddAccountModal = function () {
        $scope.isEditingAccount = false;
        $scope.accForm = {
            id: null,
            bankName: "",
            label: "",
            type: "E-Wallet",
            accountNumber: "",
            balance: 0,
            cardColor: "#0070E0",
            isPinned: false,
            logNote: ""
        };
        var modal = M.Modal.getInstance(document.getElementById('accModal'));
        if (modal) modal.open();
        setTimeout(function () { if (M.updateTextFields) M.updateTextFields(); }, 100);
    };
    //Edit 
    $scope.openEditAccountModal = function (acc) {
        $scope.isEditingAccount = true;
        $scope.accForm = {
            id: acc.id,
            bankName: acc.bankName,
            label: acc.label || "",
            type: acc.type || "E-Wallet",
            accountNumber: acc.accountNumber,
            balance: acc.balance,
            cardColor: acc.cardColor || "#0070E0",
            isPinned: !!acc.isPinned,
            logNote: ""
        };
        var modal = M.Modal.getInstance(document.getElementById('accModal'));
        if (modal) modal.open();
        setTimeout(function () { if (M.updateTextFields) M.updateTextFields(); }, 100);
    };
    // Save Account
    $scope.saveAccount = function () {
        var uid = sessionStorage.userId;
        if (!uid) {
            Swal.fire({ title: "Not Logged In", text: "Please log in first.", icon: "warning" });
            return;
        }
        if (!$scope.accForm.bankName || !$scope.accForm.accountNumber) {
            Swal.fire({ title: "Warning", text: "Please enter Bank/Wallet Name and Account Number *", icon: "warning" });
            return;
        }
        if ($scope.isEditingAccount) {
            NGSBService.UpdateAccountFirebaseFunc(
                uid,
                $scope.accForm.id,
                $scope.accForm.bankName,
                $scope.accForm.label || "",
                $scope.accForm.type,
                String($scope.accForm.accountNumber),
                parseFloat($scope.accForm.balance || 0),
                $scope.accForm.cardColor || "#0070E0",
                !!$scope.accForm.isPinned,
                $scope.accForm.logNote || ""
            ).then(function (res) {
                Swal.fire({ title: "Updated!", text: res.data, icon: "success" });
                M.Modal.getInstance(document.getElementById('accModal')).close();
                $scope.loadAccountsFromDb();
            });
        } else {
            NGSBService.CreateAccountFirebaseFunc(
                uid,
                $scope.accForm.bankName,
                $scope.accForm.label || "",
                $scope.accForm.type,
                String($scope.accForm.accountNumber),
                parseFloat($scope.accForm.balance || 0),
                $scope.accForm.cardColor || "#0070E0",
                !!$scope.accForm.isPinned
            ).then(function (res) {
                Swal.fire({ title: "Added!", text: res.data, icon: "success" });
                M.Modal.getInstance(document.getElementById('accModal')).close();
                $scope.loadAccountsFromDb();
            });
        }
    };
    // Delete Account
    $scope.deleteAccount = function (acc) {
        var uid = sessionStorage.userId;
        Swal.fire({
            title: "Delete Account?",
            text: "Are you sure you want to remove " + acc.bankName + "?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d32f2f",
            confirmButtonText: "Yes, delete"
        }).then(function (res) {
            if (!res.isConfirmed) return;
            NGSBService.DeleteAccountFirebaseFunc(uid, acc.id).then(function (response) {
                Swal.fire({ title: "Deleted!", text: response.data, icon: "success" });
                $scope.loadAccountsFromDb();
            });
        });
    };

    // Cropper . js credit to Gemini for fixing the UI/Frontend Design
    // 4. QR CODE VIEW, 1:1 CROP & UPLOAD (users/{uid}/qrImages/{qrId})
    var qrCropper = null;
    $scope.qrModal = {
        qrId: null,
        title: "",
        subtitle: "",
        ownerType: "account",
        contactId: null,
        hasQr: false,
        loading: false,
        base64: null,
        showUploader: false,
        hasSelectedFile: false
    };

    function resetQrCropper() {
        if (qrCropper) {
            qrCropper.destroy();
            qrCropper = null;
        }
        var img = document.getElementById("qrCropPreview");
        if (img) img.src = "";
        var input = document.getElementById("qrFileInput");
        if (input) input.value = "";
        var pathInput = document.getElementById("qrFilePath");
        if (pathInput) pathInput.value = "";
        $scope.qrModal.hasSelectedFile = false;
    }

    // view existing QR or upload a new one
    $scope.openQrModal = function (qrId, title, subtitle, hasQr, ownerType, contactId) {
        resetQrCropper();
        $scope.qrModal = {
            qrId: qrId,
            title: title,
            subtitle: subtitle || "",
            ownerType: ownerType || "account",
            contactId: contactId || null,
            hasQr: !!hasQr,
            loading: !!hasQr,
            base64: null,
            showUploader: !hasQr,
            hasSelectedFile: false
        };

        var modal = M.Modal.getInstance(document.getElementById("qrModal"));
        if (modal) modal.open();

        if (hasQr) {
            NGSBService.GetQrFirebaseFunc(sessionStorage.userId, qrId).then(function (res) {
                $scope.qrModal.loading = false;
                if (res.data && res.data.found) {
                    $scope.qrModal.base64 = res.data.qrBase64;
                } else {
                    $scope.qrModal.hasQr = false;
                    $scope.qrModal.showUploader = true;
                }
            }, function () {
                $scope.qrModal.loading = false;
            });
        }
    };

    $scope.toggleQrUploader = function (show) {
        resetQrCropper();
        $scope.qrModal.showUploader = show;
    };

    // 
    $scope.onQrFileSelected = function (fileInput) {
        if (!fileInput.files || fileInput.files.length === 0) return;

        var file = fileInput.files[0];
        var reader = new FileReader();
        reader.onload = function (e) {
            $scope.$apply(function () {
                $scope.qrModal.hasSelectedFile = true;
            });
            setTimeout(function () {
                var img = document.getElementById("qrCropPreview");
                if (!img) return;
                if (qrCropper) qrCropper.destroy();
                img.src = e.target.result;
                qrCropper = new Cropper(img, {
                    aspectRatio: 1, // Locked 1:1 square
                    viewMode: 1,
                    autoCropArea: 0.9
                });
            }, 50);
        };
        reader.readAsDataURL(file);
    };

    // Save button 
    $scope.saveQrFile = function () {
        if (!qrCropper) {
            Swal.fire({ title: "Notification!", text: "Please select an image first.", icon: "error" });
            return;
        }

        var canvas = qrCropper.getCroppedCanvas({
            maxWidth: 500,
            maxHeight: 500,
            fillColor: "#ffffff"
        });

        canvas.toBlob(function (blob) {
            var formData = new FormData();
            formData.append("file", blob, "qr.jpg");
            formData.append("uid", sessionStorage.userId);
            formData.append("qrId", $scope.qrModal.qrId);
            formData.append("ownerType", $scope.qrModal.ownerType);
            if ($scope.qrModal.contactId) {
                formData.append("contactId", $scope.qrModal.contactId);
            }

            NGSBService.UploadQrFirebaseFunc(formData).then(function (res) {
                if (res.data && res.data.success) {
                    Swal.fire({ title: "Success!", text: res.data.message, icon: "success" });
                    // Refresh preview & cards
                    $scope.qrModal.hasQr = true;
                    $scope.qrModal.showUploader = false;
                    resetQrCropper();
                    NGSBService.GetQrFirebaseFunc(sessionStorage.userId, $scope.qrModal.qrId).then(function (qrRes) {
                        if (qrRes.data && qrRes.data.found) {
                            $scope.qrModal.base64 = qrRes.data.qrBase64;
                        }
                    });
                    $scope.loadAccountsFromDb();
                    if ($scope.loadContactsFromDb) $scope.loadContactsFromDb();
                } else {
                    Swal.fire({ title: "Error", text: (res.data && res.data.message) || "Upload failed.", icon: "error" });
                }
            }, function () {
                Swal.fire({ title: "Error", text: "Failed to upload QR image.", icon: "error" });
            });
        }, "image/jpeg", 0.75);
    };

    // Delete QR image
    $scope.deleteQrFile = function () {
        Swal.fire({
            title: "Delete QR Code?",
            text: "Remove the QR image for " + $scope.qrModal.title + "?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d32f2f",
            confirmButtonText: "Yes, delete"
        }).then(function (res) {
            if (!res.isConfirmed) return;
            NGSBService.DeleteQrFirebaseFunc(
                sessionStorage.userId,
                $scope.qrModal.qrId,
                $scope.qrModal.ownerType,
                $scope.qrModal.contactId
            ).then(function (response) {
                Swal.fire({ title: "Deleted!", text: response.data.message, icon: "success" });
                $scope.qrModal.hasQr = false;
                $scope.qrModal.base64 = null;
                $scope.qrModal.showUploader = true;
                $scope.loadAccountsFromDb();
                if ($scope.loadContactsFromDb) $scope.loadContactsFromDb();
            });
        });
    };

    // 5. ADMIN DASHBOARD ANALYTICS (3 Cards, 2 Chart.js Graphs, 2 DataTables)
    $scope.AdminCards = {
        TotalUsers: 0,
        TotalAccounts: 0,
        AccountsWithQr: 0,
        StorageUsedKB: 0,
        StorageUsedMB: 0,
        StorageFreePercent: 100
    };
    $scope.AdminStorageTable = [];
    $scope.AdminBanksTable = [];

    // Graph 1: Accounts by Type (Doughnut)
    $scope.typeChartLabels = [];
    $scope.typeChartData = [];
    $scope.typeChartColors = ["#FFC107", "#0070E0", "#2B2B2B"];
    $scope.typeChartOptions = {
        responsive: true,
        maintainAspectRatio: false,
        legend: { position: "bottom" }
    };

    // Graph 2: Top Linked Banks / Wallets (Bar)
    $scope.bankChartLabels = [];
    $scope.bankChartData = [];
    $scope.bankChartColors = ["#FFC107", "#FF9800", "#0070E0", "#00B464", "#2B2B2B", "#6D4C00"];
    $scope.bankChartOptions = {
        responsive: true,
        maintainAspectRatio: false,
        legend: { display: false },
        scales: {
            yAxes: [{
                ticks: { beginAtZero: true, stepSize: 1 }
            }]
        }
    };

    $scope.loadAdminDashboard = function () {
        NGSBService.GetAdminDashboardFirebaseFunc().then(function (response) {
            var d = response.data;
            if (!d || d.error) return;

            // Reset/Destroy existing DataTables before updating ng-repeat arrays
            if (window.jQuery && $.fn.DataTable) {
                if ($.fn.DataTable.isDataTable("#adminStorageTable")) $("#adminStorageTable").DataTable().destroy();
                if ($.fn.DataTable.isDataTable("#adminBanksTable")) $("#adminBanksTable").DataTable().destroy();
            }

            $scope.AdminCards = d.cards || $scope.AdminCards;

            // Handles both "TypeChart" and "typeChart" casing safely
            var tChart = d.TypeChart || d.typeChart;
            if (tChart) {
                $scope.typeChartLabels = tChart.Labels || [];
                $scope.typeChartData = tChart.Data || [];
            }

            var bChart = d.bankChart || d.BankChart;
            if (bChart) {
                $scope.bankChartLabels = bChart.Labels || [];
                $scope.bankChartData = bChart.Data || [];
            }

            $scope.AdminStorageTable = d.storageTable || [];
            $scope.AdminBanksTable = d.banksTable || [];

            setTimeout(function () {
                if (window.jQuery && $.fn.DataTable) {
                    if ($("#adminStorageTable").length) {
                        $("#adminStorageTable").DataTable({
                            pageLength: 10,
                            lengthMenu: [5, 10, 25],
                            order: [[2, "desc"]] // Largest storage collection first
                        });
                    }
                    if ($("#adminBanksTable").length) {
                        $("#adminBanksTable").DataTable({
                            pageLength: 5,
                            lengthMenu: [5, 10, 25],
                            order: [[2, "desc"]] // Most linked bank/wallet first
                        });
                    }
                }
            }, 150);
        });
    };

    // Auto-load only when on /NGSB/Admin
    if (window.location.pathname.toLowerCase().indexOf("/ngsb/admin") !== -1) {
        $scope.loadAdminDashboard();
    }


    // OLD CODE using MySQL
    /*
    // 1. Start with an empty array (data will now come directly from MySQL)
    $scope.AccountArray = [];
    $scope.selectedAccountIndex = null;

    // 2. LOAD USERS FROM MYSQL (Runs on page load)
    $scope.loadUsersFromDb = function () {
        var getData = NGSBService.GetUserDataFunc();
        getData.then(function (response) {
            $scope.AccountArray = response.data;
        }, function (error) {
            //Some error output
        });
    };

    // Fetch records immediately on load
    $scope.loadUsersFromDb();

    // 3. REGISTER (Used on Register.cshtml)
    $scope.Register = function () {
        if (!$scope.txtFirstName || !$scope.txtLastName || !$scope.txtEmail || !$scope.txtContact || !$scope.txtPassword) {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields *",
                icon: "warning"
            });
            return;
        }

        var save = NGSBService.CreateUserFunc(
            $scope.txtFirstName,
            $scope.txtLastName,
            $scope.txtEmail,
            $scope.txtContact,
            $scope.txtPassword,
            "user"
        );

        save.then(function (response) {
            Swal.fire({
                title: "Good job!",
                text: response.data,
                icon: "success"
            }).then(function () {
                $scope.Clear();
                $scope.PageGo("Login");
            });
        }, function (error) {
            Swal.fire({ title: "Error", text: "Failed to save to database", icon: "error" });
        });
    };

    // 4. REGISTER ACCOUNT (Used in Admin_user.cshtml form)
    $scope.RegisterAccount = function () {
        if (!$scope.txtFirstName || !$scope.txtLastName || !$scope.txtEmail || !$scope.txtContact || !$scope.txtPassword) {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields *",
                icon: "warning"
            });
            return;
        }

        var save = NGSBService.CreateUserFunc(
            $scope.txtFirstName,
            $scope.txtLastName,
            $scope.txtEmail,
            $scope.txtContact,
            $scope.txtPassword,
            "user"
        );

        save.then(function (response) {
            Swal.fire({
                title: "Good job!",
                text: response.data,
                icon: "success"
            });
            $scope.Clear();
            $scope.loadUsersFromDb(); // Refresh the table from MySQL!
        }, function (error) {
            Swal.fire({ title: "Error", text: "Failed to save to database", icon: "error" });
        });
    };

    // 5. UPDATE USER (Used in Admin_user.cshtml Save Changes button)
    $scope.editFuncAccount = function (userindex) {
        var user = $scope.AccountArray[userindex];

        if (!$scope.txtFirstName || !$scope.txtLastName || !$scope.txtEmail || !$scope.txtContact || !$scope.txtPassword) {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields * to update",
                icon: "warning"
            });
            return;
        }

        var update = NGSBService.UpdateUserFunc(
            user.id,
            $scope.txtFirstName,
            $scope.txtLastName,
            $scope.txtEmail,
            $scope.txtContact,
            $scope.txtPassword,
            user.role || "user"
        );

        update.then(function (response) {
            Swal.fire({
                title: "Updated",
                text: response.data,
                icon: "success"
            });
            $scope.Clear();
            $scope.selectedAccountIndex = null;
            $scope.loadUsersFromDb(); // Refresh the table from MySQL!
        }, function (error) {
            Swal.fire({ title: "Error", text: "Failed to update in database", icon: "error" });
        });
    };

    // 6. DELETE USER (Used in Admin_user.cshtml Delete button)
    $scope.delFuncAccount = function (userindex) {
        var user = $scope.AccountArray[userindex];

        Swal.fire({
            title: "Are you sure?",
            text: "Delete " + user.FirstName + " " + user.LastName + " from database?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d32f2f",
            confirmButtonText: "Yes, delete it"
        }).then(function (result) {
            if (!result.isConfirmed) return;

            var del = NGSBService.DeleteUserFunc(user.id);
            del.then(function (response) {
                Swal.fire({
                    title: "Deleted!",
                    text: response.data,
                    icon: "success"
                });
                if ($scope.selectedAccountIndex === userindex) {
                    $scope.Clear();
                }
                $scope.loadUsersFromDb(); // Refresh table!
            }, function (error) {
                Swal.fire({ title: "Error", text: "Failed to delete from database", icon: "error" });
            });
        });
    }; */

    // 7. POPULATE FORM FOR EDITING
    $scope.selectAccountForEdit = function (userindex) {
        var userdata = $scope.AccountArray[userindex];
        $scope.txtFirstName = userdata.FirstName;
        $scope.txtLastName = userdata.LastName;
        $scope.txtContact = userdata.Contact;
        $scope.txtEmail = userdata.Email;
        $scope.txtPassword = userdata.Password;
        $scope.selectedAccountIndex = userindex;
        setTimeout(function () {
            if (window.M && M.updateTextFields) {
                M.updateTextFields();
            }
        }, 50);
    };

    // 8. RESET/CLEAR INPUTS
    $scope.Clear = function () {
        $scope.txtFirstName = "";
        $scope.txtLastName = "";
        $scope.txtEmail = "";
        $scope.txtContact = "";
        $scope.txtPassword = "";
        $scope.selectedAccountIndex = null;
        setTimeout(function () {
            if (window.M && M.updateTextFields) {
                M.updateTextFields();
            }
        }, 50);
    };

    // 9. LOGIN (Check with DB)
    /*
    $scope.Login = function () {
        if (!$scope.txtEmail || !$scope.txtPassword) {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields *",
                icon: "warning"
            });
            return;
        }

        // Check Admin
        if ($scope.txtEmail === "admin@123" && $scope.txtPassword === "001") {
            Swal.fire({
                title: "Success",
                text: "Welcome Back Admin",
                icon: "success"
            }).then(function () {
                $scope.PageGo("Admin");
            });
            return;
        }

        // Check MySQL Users
        var foundUser = $scope.AccountArray.find(function (u) {
            return u.Email === $scope.txtEmail && u.Password === $scope.txtPassword;
        });

        if (foundUser) {

            sessionStorage.userId = foundUser.id;

            Swal.fire({
                title: "Success",
                text: "Welcome Back " + foundUser.FirstName + " " + foundUser.LastName,
                icon: "success"
            }).then(function () {
                $scope.PageGo("Home");
            });
        } else {
            Swal.fire({
                title: "Warning",
                text: "Invalid Email or Password",
                icon: "error"
            });
        }
    };
    */
    // Dynamic Page Redict
    $scope.PageGo = function (page) {
        window.location.href = "/NGSB/" + page;
    };

    // LINKED ACCOUNTS MANAGEMENT (Accounts.cshtml)
    //$scope.UserAccounts = [];
    //$scope.accForm = { id: null, bank: 1, number: "", balance: 0, note: "" }; // bank = tbl_banks.id
    //$scope.isEditingAccount = false;

    // Load accounts from MySQL
    /*
    $scope.loadAccountsFromDb = function () {
        var getData = NGSBService.GetAccountDataFunc();
        getData.then(function (response) {
            if (Array.isArray(response.data)) {
                // ONE LINE: Filter only this user's accounts!
                $scope.UserAccounts = response.data.filter(function (acc) {
                    return acc.user_id == sessionStorage.userId;
                });
            }
        });
    };

    // Load bank / wallet list from MySQL (tbl_banks) for the modal dropdown
    $scope.Banks = [];
    $scope.loadBanksFromDb = function () {
        NGSBService.GetBankDataFunc().then(function (response) {
            if (Array.isArray(response.data)) {
                $scope.Banks = response.data;
            }
        });
    };
    $scope.loadBanksFromDb();
 

    // Auto-load on page start
    $scope.loadAccountsFromDb();
      */

    // Total balance calculator across all linked cards
    $scope.getTotalBalance = function () {
        var total = 0;
        angular.forEach($scope.UserAccounts, function (acc) {
            total += parseFloat(acc.balance || 0);
        });
        return total;
    };

    // Helper: Returns gradient CSS class based on account name
    $scope.getGradientClass = function (name) {
        if (!name) return "g-maya";
        var lower = name.toLowerCase();
        if (lower.indexOf("maya") !== -1) return "g-maya";
        if (lower.indexOf("gcash") !== -1) return "g-gcash";
        if (lower.indexOf("bdo") !== -1) return "g-bdo";
        if (lower.indexOf("mari") !== -1) return "g-mari";
        if (lower.indexOf("gotyme") !== -1) return "g-gotyme";
        if (lower.indexOf("cimb") !== -1) return "g-cimb";
        return "g-bdo";
    };

    // Helper: Groups account number into blocks of 4 for display (e.g. "1324 1324")
    $scope.formatAccNumber = function (num) {
        if (!num) return "";
        var clean = String(num).replace(/\s+/g, "");
        return clean.replace(/(.{4})(?=.)/g, "$1 ");
    };

    // Account categories (mirrors tbl_account_categories seed data)
    $scope.AccountCategories = [
        { id: 1, name: "E-Wallet", icon: "account_balance_wallet" },
        { id: 2, name: "Digital Bank", icon: "account_balance" },
        { id: 3, name: "Traditional Bank", icon: "account_balance" }
    ];

    function findCategory(id) {
        id = parseInt(id, 10);
        for (var i = 0; i < $scope.AccountCategories.length; i++) {
            if ($scope.AccountCategories[i].id === id) return $scope.AccountCategories[i];
        }
        return null;
    }

    // Helper: Material icon for card logo based on category_id
    $scope.getCategoryIcon = function (id) {
        var c = findCategory(id);
        return c ? c.icon : "account_balance_wallet";
    };

    // Helper: Category display name based on category_id
    $scope.getCategoryName = function (id) {
        var c = findCategory(id);
        return c ? c.name : "Account";
    };

    // Open Modal for Add
    /*
    $scope.openAddAccountModal = function () {
        $scope.isEditingAccount = false;
        $scope.accForm = { id: null, bank: 1, number: "", balance: 0, note: "" };
        var modal = M.Modal.getInstance(document.getElementById('accModal'));
        if (modal) modal.open();
        setTimeout(function () { if (M.updateTextFields) M.updateTextFields(); }, 100);
    };

    // Open Modal for Edit
    $scope.openEditAccountModal = function (acc) {
        $scope.isEditingAccount = true;
        $scope.accForm = {
            id: acc.id,
            bank: acc.bank_id,
            number: acc.account_number,
            balance: acc.balance,
            note: acc.note,
            category: acc.category_id || 1
        };
        var modal = M.Modal.getInstance(document.getElementById('accModal'));
        if (modal) modal.open();
        setTimeout(function () { if (M.updateTextFields) M.updateTextFields(); }, 100);
    };
    */
    // Save Account (Handles both Create & Update)
    /*
    $scope.saveAccount = function () {
        if (!$scope.accForm.bank || !$scope.accForm.number) {
            Swal.fire({ title: "Warning", text: "Please select a bank / wallet and enter the account number", icon: "warning" });
            return;
        }

        if ($scope.isEditingAccount) {
            // Update
            NGSBService.UpdateAccountFunc(
                $scope.accForm.id,
                $scope.accForm.bank,
                $scope.accForm.number,
                $scope.accForm.balance,
                $scope.accForm.note
            ).then(function (res) {
                Swal.fire({ title: "Updated!", text: res.data, icon: "success" });
                M.Modal.getInstance(document.getElementById('accModal')).close();
                $scope.loadAccountsFromDb();
            });
        } else {
            // Create
            NGSBService.CreateAccountFunc(
                sessionStorage.userId,
                // bankId (tbl_banks.id) from the dropdown is the next argument
                $scope.accForm.bank,
                $scope.accForm.number,
                $scope.accForm.balance,
                $scope.accForm.note
            ).then(function (res) {
                Swal.fire({ title: "Added!", text: res.data, icon: "success" });
                M.Modal.getInstance(document.getElementById('accModal')).close();
                $scope.loadAccountsFromDb();
            });
        }
    };

    // Delete Account
    $scope.deleteAccount = function (acc) {
        Swal.fire({
            title: "Delete Account?",
            text: "Are you sure you want to remove " + acc.account_name + "?",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d32f2f",
            confirmButtonText: "Yes, delete"
        }).then(function (res) {
            if (!res.isConfirmed) return;
            NGSBService.DeleteAccountFunc(acc.id).then(function (response) {
                Swal.fire({ title: "Deleted!", text: response.data, icon: "success" });
                $scope.loadAccountsFromDb();
            });
        });
    };
    */
    // ADMIN CMS (Admin_cms.cshtml)
    // FRONTEND ONLY, no backend yet. Data lives in memory and resets NO FUNCTION YET, ALL PURELY FRONTEND PURPOSES
    // on page reload. Later: replace the push and extend and splice calls
    // in cmsSave() and cmsDelete() with NGSBService calls to MySQL.

    // Shared dropdown options
    var cmsGradientOptions = [
        { v: "g-maya", t: "Maya (Green)" },
        { v: "g-gcash", t: "GCash (Blue)" },
        { v: "g-bdo", t: "BDO (Blue / Gold)" },
        { v: "g-mari", t: "Mari (Orange)" },
        { v: "g-gotyme", t: "GoTyme (Teal / Navy)" },
        { v: "g-cimb", t: "CIMB (Red)" }
    ];

    // 5.1 Content Category Selector / Tabs
    $scope.cmsTabs = [
        { key: "home", label: "Announcements", page: "Home", icon: "campaign", sections: ["announcements", "hero", "shortcuts"] },
        { key: "contact", label: "Contact Info", page: "Contact", icon: "contact_phone", sections: ["contactInfo", "socials"] },
        { key: "accounts", label: "Partner Banks & Cards", page: "Accounts", icon: "account_balance_wallet", sections: ["banks", "quotes"] },
        { key: "about", label: "About & FAQs", page: "About", icon: "info_outline", sections: ["story", "faqs"] }
    ];

    // Section definitions: fields drive the unified form, items drive the table.
    // field.col = Materialize grid classes, field.type = text | textarea | select | number
    $scope.cmsSections = {

        // 1.1 Announcements & System Alerts Banner -> tbl_cms_announcements
        announcements: {
            label: "Announcements & Alerts", icon: "campaign", page: "Home",
            titleKey: "title", subKey: "message", badgeKey: "alert_type",
            fields: [
                { key: "title", label: "Title", icon: "title", type: "text", required: true, col: "s12 m8" },
                {
                    key: "alert_type", label: "Alert Type", icon: "palette", type: "select", required: true, col: "s12 m4",
                    options: [{ v: "info", t: "Info (Blue)" }, { v: "warning", t: "Warning (Amber)" }, { v: "danger", t: "Danger (Red)" }]
                },
                { key: "message", label: "Message Body", icon: "notes", type: "textarea", required: true, col: "s12" }
            ],
            items: [
                { id: 1, title: "Scheduled Server Maintenance", message: "Online banking unavailable Sunday 2:00 AM - 4:00 AM.", alert_type: "warning", is_active: true, updated_at: new Date(2026, 9, 20, 9, 30) },
                { id: 2, title: "New Feature: Wallet Linking", message: "You can now link GoTyme and CIMB accounts to NGSB.", alert_type: "info", is_active: false, updated_at: new Date(2026, 9, 18, 14, 5) }
            ]
        },

        // 1.2 Hero Welcome Message & Subtitle
        hero: {
            label: "Hero Welcome Message", icon: "waving_hand", page: "Home",
            titleKey: "heading", subKey: "subtitle",
            fields: [
                { key: "heading", label: "Welcome Heading", icon: "title", type: "text", required: true, col: "s12" },
                { key: "subtitle", label: "Subtitle / Tagline", icon: "short_text", type: "text", required: true, col: "s12" }
            ],
            items: [
                { id: 1, heading: "Welcome to New Gold Standard Bank", subtitle: "Your wallets and banks, all in one place.", is_active: true, updated_at: new Date(2026, 9, 1, 8, 0) },
                { id: 2, heading: "Merry Christmas from NGSB!", subtitle: "Wishing you a joyful and prosperous holiday season.", is_active: false, updated_at: new Date(2026, 9, 15, 10, 12) }
            ]
        },

        // 1.3 Quick Access Shortcut Cards
        shortcuts: {
            label: "Quick Access Cards", icon: "grid_view", page: "Home",
            titleKey: "title", subKey: "link", iconKey: "icon",
            fields: [
                { key: "title", label: "Card Title", icon: "title", type: "text", required: true, col: "s12 m6" },
                { key: "icon", label: "Icon Name (Material Icons)", icon: "emoji_symbols", type: "text", required: true, col: "s12 m6" },
                { key: "description", label: "Card Description", icon: "notes", type: "textarea", required: true, col: "s12" },
                { key: "link", label: "Redirect Link URL (e.g. /NGSB/Accounts)", icon: "link", type: "text", required: true, col: "s12" }
            ],
            items: [
                { id: 1, title: "Accounts", icon: "account_balance", description: "View and manage your linked banks and e-wallets.", link: "/NGSB/Accounts", is_active: true, updated_at: new Date(2026, 9, 2, 9, 0) },
                { id: 2, title: "About", icon: "info_outline", description: "Learn about the Gold Standard philosophy.", link: "/NGSB/About", is_active: true, updated_at: new Date(2026, 9, 2, 9, 1) },
                { id: 3, title: "Contact", icon: "contact_support", description: "Reach our support team anytime.", link: "/NGSB/Contact", is_active: true, updated_at: new Date(2026, 9, 2, 9, 2) }
            ]
        },

        // 2.1 Website Contact Details -> tbl_cms_contact_info
        contactInfo: {
            label: "Contact Details", icon: "contact_phone", page: "Contact",
            titleKey: "value", badgeKey: "info_type",
            fields: [
                {
                    key: "info_type", label: "Info Type", icon: "category", type: "select", required: true, col: "s12 m4",
                    options: [{ v: "name", t: "Name" }, { v: "phone", t: "Phone / Mobile" }, { v: "email", t: "Email" }, { v: "address", t: "Address" }]
                },
                { key: "value", label: "Value", icon: "edit", type: "text", required: true, col: "s12 m6" },
                { key: "sort_order", label: "Order", icon: "format_list_numbered", type: "number", required: false, col: "s12 m2" }
            ],
            items: [
                { id: 1, info_type: "name", value: "New Gold Standard Bank", sort_order: 1, is_active: true, updated_at: new Date(2026, 9, 5, 11, 0) },
                { id: 2, info_type: "phone", value: "+63 998 391 1866", sort_order: 2, is_active: true, updated_at: new Date(2026, 9, 5, 11, 2) },
                { id: 3, info_type: "email", value: "support@ngsb.com", sort_order: 3, is_active: true, updated_at: new Date(2026, 9, 5, 11, 3) },
                { id: 4, info_type: "address", value: "Makati City, Metro Manila, Philippines", sort_order: 4, is_active: true, updated_at: new Date(2026, 9, 5, 11, 4) }
            ]
        },

        // 2.2 Official Social Media Links
        socials: {
            label: "Social Media Links", icon: "share", page: "Contact",
            titleKey: "platform", subKey: "url", badgeKey: "platform",
            fields: [
                {
                    key: "platform", label: "Platform Name", icon: "public", type: "select", required: true, col: "s12 m4",
                    options: [{ v: "Facebook", t: "Facebook" }, { v: "X / Twitter", t: "X / Twitter" }, { v: "LinkedIn", t: "LinkedIn" }, { v: "Instagram", t: "Instagram" }]
                },
                { key: "url", label: "Profile URL", icon: "link", type: "text", required: true, col: "s12 m8" }
            ],
            items: [
                { id: 1, platform: "Facebook", url: "https://facebook.com/ngsb", is_active: true, updated_at: new Date(2026, 9, 6, 13, 0) },
                { id: 2, platform: "LinkedIn", url: "https://linkedin.com/company/ngsb", is_active: true, updated_at: new Date(2026, 9, 6, 13, 5) }
            ]
        },

        // 3.1 Partner Banks & E-Wallets Cards -> tbl_cms_partner_banks
        banks: {
            label: "Partner Banks & E-Wallets", icon: "account_balance", page: "Accounts",
            titleKey: "bank_name", subKey: "perk_note", swatchKey: "gradient_class",
            fields: [
                { key: "bank_name", label: "Bank / Wallet Name", icon: "account_balance", type: "text", required: true, col: "s12 m6" },
                { key: "gradient_class", label: "Brand Theme Gradient", icon: "gradient", type: "select", required: true, col: "s12 m6", options: cmsGradientOptions },
                { key: "logo_url", label: "Logo Image URL", icon: "image", type: "text", required: false, col: "s12" },
                { key: "perk_note", label: "Interest Rate / Perk Note", icon: "star_outline", type: "text", required: false, col: "s12" }
            ],
            items: [
                { id: 1, bank_name: "Maya", gradient_class: "g-maya", logo_url: "", perk_note: "Up to 6% p.a. Savings", is_active: true, updated_at: new Date(2026, 9, 10, 9, 0) },
                { id: 2, bank_name: "GCash", gradient_class: "g-gcash", logo_url: "", perk_note: "GSave up to 2.6% p.a.", is_active: true, updated_at: new Date(2026, 9, 10, 9, 5) },
                { id: 3, bank_name: "BDO Unibank", gradient_class: "g-bdo", logo_url: "", perk_note: "Nationwide branch network", is_active: true, updated_at: new Date(2026, 9, 10, 9, 10) }
            ]
        },

        // 3.2 Banking Tips & Financial Quotes
        quotes: {
            label: "Tips & Financial Quotes", icon: "format_quote", page: "Accounts",
            titleKey: "quote", subKey: "author", badgeKey: "category",
            fields: [
                { key: "quote", label: "Quote Text", icon: "format_quote", type: "textarea", required: true, col: "s12" },
                { key: "author", label: "Author / Source", icon: "person_outline", type: "text", required: true, col: "s12 m6" },
                {
                    key: "category", label: "Category Tip", icon: "lightbulb_outline", type: "select", required: true, col: "s12 m6",
                    options: [{ v: "Security Tip", t: "Security Tip" }, { v: "Savings Tip", t: "Savings Tip" }, { v: "Investment Tip", t: "Investment Tip" }]
                }
            ],
            items: [
                { id: 1, quote: "Do not save what is left after spending, but spend what is left after saving.", author: "Warren Buffett", category: "Savings Tip", is_active: true, updated_at: new Date(2026, 9, 12, 16, 0) },
                { id: 2, quote: "Never share your OTP or PIN with anyone, even if they claim to be from the bank.", author: "NGSB Security Team", category: "Security Tip", is_active: true, updated_at: new Date(2026, 9, 12, 16, 10) }
            ]
        },

        // 4.1 Bank Mission, Vision & Story
        story: {
            label: "Mission, Vision & Story", icon: "auto_stories", page: "About",
            titleKey: "section_title", subKey: "story",
            fields: [
                { key: "section_title", label: "Section Title", icon: "title", type: "text", required: true, col: "s12" },
                { key: "story", label: "Narrative Paragraph / Story Text", icon: "notes", type: "textarea", required: true, col: "s12" }
            ],
            items: [
                { id: 1, section_title: "Our Story", story: "NGSB started as a simple idea: keep every wallet and bank account in one secure place.", is_active: true, updated_at: new Date(2026, 9, 8, 10, 0) },
                { id: 2, section_title: "The Gold Standard Philosophy", story: "Transparency, security and simplicity are the pillars of everything we build.", is_active: true, updated_at: new Date(2026, 9, 8, 10, 20) }
            ]
        },

        // 4.2 Frequently Asked Questions -> tbl_cms_faqs
        faqs: {
            label: "FAQs", icon: "quiz", page: "About",
            titleKey: "question", subKey: "answer", badgeKey: "category",
            fields: [
                { key: "question", label: "Question", icon: "help_outline", type: "text", required: true, col: "s12" },
                { key: "answer", label: "Answer Details", icon: "notes", type: "textarea", required: true, col: "s12" },
                {
                    key: "category", label: "Category", icon: "category", type: "select", required: true, col: "s12 m8",
                    options: [{ v: "Security", t: "Security" }, { v: "Transfer", t: "Transfer" }, { v: "Accounts", t: "Accounts" }]
                },
                { key: "sort_order", label: "Display Order", icon: "format_list_numbered", type: "number", required: false, col: "s12 m4" }
            ],
            items: [
                { id: 1, question: "How do I link an external wallet to NGSB?", answer: "Go to Accounts, tap Add Account and choose your wallet provider.", category: "Accounts", sort_order: 1, is_active: true, updated_at: new Date(2026, 9, 9, 15, 0) }
            ]
        }
    };

    // UI state (kept in one object so ng-repeat / ng-if child scopes bind correctly)
    $scope.cms = { tab: null, sectionKey: null, form: {}, editIndex: null, search: "" };

    function cmsRefreshInputs() {
        setTimeout(function () {
            if (!window.M) return;
            if (M.updateTextFields) M.updateTextFields();
            if (M.textareaAutoResize) {
                document.querySelectorAll(".cms-form textarea").forEach(function (t) { M.textareaAutoResize(t); });
            }
        }, 50);
    }

    function cmsIsEmpty(v) {
        return v === undefined || v === null || v === "";
    }

    $scope.cmsCurrent = function () {
        return $scope.cmsSections[$scope.cms.sectionKey];
    };

    $scope.cmsSelectTab = function (tab) {
        $scope.cms.tab = tab;
        $scope.cmsSelectSection(tab.sections[0]);
    };

    $scope.cmsSelectSection = function (key) {
        $scope.cms.sectionKey = key;
        $scope.cms.search = "";
        $scope.cmsReset();
    };

    // 5.2 Reset / Clear button
    $scope.cmsReset = function () {
        var section = $scope.cmsCurrent();
        var form = { is_active: true };
        section.fields.forEach(function (f) {
            form[f.key] = null;
        });
        $scope.cms.form = form;
        $scope.cms.editIndex = null;
        cmsRefreshInputs();
    };

    // 5.3 Edit -> populates the form
    $scope.cmsEdit = function (item) {
        var section = $scope.cmsCurrent();
        var form = { is_active: item.is_active };
        section.fields.forEach(function (f) {
            form[f.key] = item[f.key];
        });
        $scope.cms.form = form;
        $scope.cms.editIndex = section.items.indexOf(item);
        cmsRefreshInputs();

        var formEl = document.getElementById("cmsForm");
        if (formEl) formEl.scrollIntoView({ behavior: "smooth", block: "start" });
    };

    // 5.2 Submit (Create / Save Changes)
    $scope.cmsSave = function () {
        var section = $scope.cmsCurrent();
        var form = $scope.cms.form;

        var missing = section.fields.filter(function (f) {
            return f.required && cmsIsEmpty(form[f.key]);
        }).map(function (f) { return f.label; });

        if (missing.length > 0) {
            Swal.fire({
                title: "Warning",
                html: "Please fill in the required fields *<br><b>" + missing.join(", ") + "</b>",
                icon: "warning"
            });
            return;
        }

        var record = { is_active: !!form.is_active, updated_at: new Date() };
        section.fields.forEach(function (f) {
            record[f.key] = form[f.key];
        });

        if ($scope.cms.editIndex !== null) {
            var existing = section.items[$scope.cms.editIndex];
            var changed = existing.is_active !== record.is_active || section.fields.some(function (f) {
                return existing[f.key] !== record[f.key];
            });

            if (!changed) {
                Swal.fire({ title: "No Changes", text: "No changes found in the form fields", icon: "info" });
                return;
            }

            angular.extend(existing, record);
            Swal.fire({ title: "Updated", text: section.label + " entry has been updated.", icon: "success" });
        } else {
            var maxId = 0;
            section.items.forEach(function (i) { if (i.id > maxId) maxId = i.id; });
            record.id = maxId + 1;
            section.items.push(record);
            Swal.fire({ title: "Published!", text: "New " + section.label + " entry has been added.", icon: "success" });
        }

        $scope.cmsReset();
    };

    // 5.3 Delete (with confirmation)
    $scope.cmsDelete = function (item) {
        var section = $scope.cmsCurrent();
        Swal.fire({
            title: "Delete this entry?",
            text: "\"" + (item[section.titleKey] || "Untitled") + "\" will be removed from " + section.page + ".",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d32f2f",
            confirmButtonText: "Yes, delete it"
        }).then(function (result) {
            if (!result.isConfirmed) return;
            $scope.$apply(function () {
                var idx = section.items.indexOf(item);
                if (idx === -1) return;
                section.items.splice(idx, 1);
                if ($scope.cms.editIndex === idx) {
                    $scope.cmsReset();
                } else if ($scope.cms.editIndex !== null && $scope.cms.editIndex > idx) {
                    $scope.cms.editIndex--;
                }
            });
            Swal.fire({ title: "Deleted", text: "The entry has been removed.", icon: "success" });
        });
    };

    // Quick Active / Inactive toggle from the table
    $scope.cmsToggleActive = function (item) {
        item.is_active = !item.is_active;
        item.updated_at = new Date();
    };

    // Helpers for the view
    $scope.cmsOptionLabel = function (fieldKey, value) {
        var section = $scope.cmsCurrent();
        for (var i = 0; i < section.fields.length; i++) {
            var f = section.fields[i];
            if (f.key === fieldKey && f.options) {
                for (var j = 0; j < f.options.length; j++) {
                    if (f.options[j].v === value) return f.options[j].t;
                }
            }
        }
        return value;
    };

    $scope.cmsTabCount = function (tab) {
        var total = 0;
        tab.sections.forEach(function (key) { total += $scope.cmsSections[key].items.length; });
        return total;
    };

    $scope.cmsTotals = function () {
        var totals = { all: 0, active: 0 };
        angular.forEach($scope.cmsSections, function (s) {
            s.items.forEach(function (i) {
                totals.all++;
                if (i.is_active) totals.active++;
            });
        });
        return totals;
    };

    $scope.cmsIsEditing = function (item) {
        return $scope.cms.editIndex !== null && $scope.cmsCurrent().items[$scope.cms.editIndex] === item;
    };

    $scope.cmsInitials = function (name) {
        if (!name) return "?";
        return name.split(" ").map(function (w) { return w.charAt(0); }).join("").substring(0, 2).toUpperCase();
    };

    // Default tab on load
    $scope.cmsSelectTab($scope.cmsTabs[0]);

    // ================== END ADMIN CMS ==================

    // CHARTS AND ADMIN PAGE
    /*
    $scope.CardMetrics = {};

    $scope.loadCardMetrics = function () {
        NGSBService.GetCardDataFunc().then(function (response) {
            $scope.CardMetrics = response.data;
        }, function (error) {
            console.error("Error loading card metrics:", error);
        });
    };

    $scope.loadCardMetrics();
    */


    $scope.labels = ["January", "February", "March", "April", "May", "June", "July"];
    $scope.series = ['Series A', 'Series B'];
    $scope.data = [
        [65, 59, 80, 81, 56, 55, 40],
        [28, 48, 40, 19, 86, 27, 90]
    ];

});