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

    // FIREBASE PASSWORD RESET EMAIL
    this.SendPasswordResetFirebaseFunc = function (email) {
        return $http({
            method: "post",
            url: "/NGSB/SendPasswordResetFirebase",
            params: { email: email }
        });
    };

    // FIREBASE DASHBOARD STATS
    this.GetAdminDashboardFirebaseFunc = function () {
        return $http.get("/NGSB/GetAdminDashboardFirebase");
    };

    // FIREBASE USER BALANCE LOGS
    this.GetBalanceLogsFirebaseFunc = function (uid) {
        return $http.get("/NGSB/GetBalanceLogsFirebase", {
            params: { uid: uid }
        });
    };

    // FIREBASE CMS SERVICES
    this.GetAllCmsFirebaseFunc = function () {
        return $http.get("/NGSB/GetAllCmsFirebase");
    };

    this.GetPublicCmsFirebaseFunc = function () {
        return $http.get("/NGSB/GetPublicCmsFirebase");
    };

    // Sent in POST body (x-www-form-urlencoded) so long stories/FAQs never hit URL length limits
    this.SaveCmsItemFirebaseFunc = function (sectionKey, docId, dataObj) {
        return $http({
            method: "post",
            url: "/NGSB/SaveCmsItemFirebase",
            data: $.param({
                sectionKey: sectionKey,
                docId: docId || "",
                dataJson: JSON.stringify(dataObj)
            }),
            headers: { "Content-Type": "application/x-www-form-urlencoded" }
        });
    };

    this.ToggleCmsItemFirebaseFunc = function (sectionKey, docId, isActive) {
        return $http({
            method: "post",
            url: "/NGSB/ToggleCmsItemFirebase",
            params: { sectionKey: sectionKey, docId: docId, isActive: isActive }
        });
    };

    this.DeleteCmsItemFirebaseFunc = function (sectionKey, docId) {
        return $http({
            method: "post",
            url: "/NGSB/DeleteCmsItemFirebase",
            params: { sectionKey: sectionKey, docId: docId }
        });
    };

    //OLD CODE from MYSQL, Transfer to Firebase
  

});
