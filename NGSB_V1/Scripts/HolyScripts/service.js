app.service("NGSBService", function ($http) {


    // USER CRUD SERVICES

    // FireBase (NOSQL)

    this.RegisterFirebaseFunc = function (fname, lname, email, password) {
        return $http({

            method: "post",
            url: "/NGSB/RegisterFirebase",
            params: {
                fname: fname,
                lname: lname,
                email: email,
                password: password

            }

        });
    };

    this.LoginFirebaseFunc = function (email, password) {
        return $http({

            method: "post",
            url: "/NGSB/LoginFirebase",
            params: {
                email: email,
                password: password

            }

        })
    }

    this.GetAccountsFirebaseFunc = function (uid) {
        return $http.get("/NGSB/GetAccountsFirebase", {
            params: { uid: uid }
        });
    };

    this.CreateAccountFirebaseFunc = function (uid, bankName, label, type, accountNumber, balance, cardColor, isPinned) {
        return $http({
            method: "post",
            url: "/NGSB/CreateAccountFirebase",
            params: {
                uid: uid,
                bankName: bankName,
                label: label,
                type: type,
                accountNumber: accountNumber,
                balance: balance,
                cardColor: cardColor,
                isPinned: isPinned
            }
        });
    };

    this.UpdateAccountFirebaseFunc = function (uid, accountId, bankName, label, type, accountNumber, balance, cardColor, isPinned, logNote) {
        return $http({
            method: "post",
            url: "/NGSB/UpdateAccountFirebase",
            params: {
                uid: uid,
                accountId: accountId,
                bankName: bankName,
                label: label,
                type: type,
                accountNumber: accountNumber,
                balance: balance,
                cardColor: cardColor,
                isPinned: isPinned,
                logNote: logNote
            }
        });
    };

    this.DeleteAccountFirebaseFunc = function (uid, accountId) {
        return $http({
            method: "post",
            url: "/NGSB/DeleteAccountFirebase",
            params: {
                uid: uid,
                accountId: accountId
            }
        });
    };

    // Cropper . js to help crop the image

    // FireBase QR Image helper
    this.GetQrFirebaseFunc = function (uid, qrId) {
        return $http.get("/NGSB/GetQrFirebase", {
            params: { uid: uid, qrId: qrId }
        });
    };

    this.UploadQrFirebaseFunc = function (formData) {
        return $http({
            method: "post",
            url: "/NGSB/UploadQrFirebase",
            data: formData,
            transformRequest: angular.identity,
            headers: {
                'Content-Type': undefined
            }
        });
    };

    this.DeleteQrFirebaseFunc = function (uid, qrId, ownerType, contactId) {
        return $http({
            method: "post",
            url: "/NGSB/DeleteQrFirebase",
            params: {
                uid: uid,
                qrId: qrId,
                ownerType: ownerType,
                contactId: contactId || ""
            }
        });
    };

    // FIREBASE DASHBOARD STATS
    this.GetAdminDashboardFirebaseFunc = function () {
        return $http.get("/NGSB/GetAdminDashboardFirebase");
    };

    //OLD CODE from MYSQL
    /*
    // 1. Fetch all users from MySQL
    this.GetUserDataFunc = function () {
        return $http.get("/NGSB/GetUserData");
    };
    // 2. Insert new user into MySQL
    this.CreateUserFunc = function (fname, lname, email, contact, password, role) {
        var response = $http({
            method: "post",
            url: "/NGSB/CreateUser",
            params: {
                fname: fname,
                lname: lname,
                email: email,
                contact: contact,
                password: password,
                role: role
            }
        });
        return response;
    };
    // 3. Update existing user in MySQL
    this.UpdateUserFunc = function (id, fname, lname, email, contact, password, role) {
        var response = $http({
            method: "post",
            url: "/NGSB/UpdateUser",
            params: {
                id: id,
                fname: fname,
                lname: lname,
                email: email,
                contact: contact,
                password: password,
                role: role
            }
        });
        return response;
    };
    // 4. Delete user from MySQL
    this.DeleteUserFunc = function (id) {
        var response = $http({
            method: "post",
            url: "/NGSB/DeleteUser",
            params: {
                id: id
            }
        });
        return response;
    };

    // ACCOUNT CRUD SERVICES

    // 1. Fetch accounts
    this.GetAccountDataFunc = function () {
        return $http.get("/NGSB/GetAccountData");
    };

    // Fetch banks / wallets list (tbl_banks) for the dropdown
    this.GetBankDataFunc = function () {
        return $http.get("/NGSB/GetBankData");
    };

    // 2. Add new account
    this.CreateAccountFunc = function (userId, bankId, accNum, balance, note) {
        var response = $http({
            method: "post",
            url: "/NGSB/CreateAccount",
            params: {
                userId: userId,
                bankId: bankId,
                accNum: accNum,
                balance: balance,
                note: note
            }
        });
        return response;
    };

    // 3. Update account
    this.UpdateAccountFunc = function (id, bankId, accNum, balance, note) {
        var response = $http({
            method: "post",
            url: "/NGSB/UpdateAccount",
            params: {
                id: id,
                bankId: bankId,
                accNum: accNum,
                balance: balance,
                note: note
            }
        });
        return response;
    };

    // 4. Delete account
    this.DeleteAccountFunc = function (id) {
        var response = $http({
            method: "post",
            url: "/NGSB/DeleteAccount",
            params: {
                id: id
            }
        });
        return response;
    };


    // Admin Dashboard
    this.GetCardDataFunc = function () {
        return $http.get("/NGSB/GetCardData");
    };
    */

});
