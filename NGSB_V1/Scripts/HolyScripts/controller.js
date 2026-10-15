app.controller("NGSBController", function ($scope, NGSBService) {

    // Machine Problem Section Below


    //Empty Array
    //$scope.AccountArray = [];

    //Array with an test account.
    // Home page, balance and account array.


    $scope.AccountArray = [
        {
            FirstName: "Leonard",
            LastName: "Reforma",
            Email: "123@123",
            Contact: "33120000",
            Password: "123"
        },
        {
            FirstName: "Super",
            LastName: "Admin",
            Email: "admin@123",
            Contact: "001",
            Password: "001"
        }
    ];

    // For Account Page Array
    $scope.BanksArray = [];

    $scope.Register = function () {

        // Ignore this, this is for troubleshooting.
        console.log("Register Inputs:", {
            FirstName: $scope.txtFirstName,
            LastName: $scope.txtLastName,
            Email: $scope.txtEmail,
            Contact: $scope.txtContact,
            Password: $scope.txtPassword
        });

        if (($scope.txtFirstName === "" || $scope.txtFirstName == undefined) ||
            ($scope.txtLastName === "" || $scope.txtLastName == undefined) ||
            ($scope.txtEmail === "" || $scope.txtEmail == undefined) ||
            ($scope.txtContact === "" || $scope.txtContact == undefined) ||
            ($scope.txtPassword === "" || $scope.txtPassword == undefined))
        {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields * to update",
                icon: "warning"
            });
        } else {
            var userdata = {
                FirstName: $scope.txtFirstName,
                LastName: $scope.txtLastName,
                Email: $scope.txtEmail,
                Contact: $scope.txtContact,
                Password: $scope.txtPassword
            }

            $scope.AccountArray.push(userdata);

            $scope.Accountlength = $scope.AccountArray.length;

            Swal.fire({
                title: "Good job!",
                text: "You added an Item",
                icon: "success"
            }).then(function () {
                window.location.href = "/NGSB/Login";
            });

            $scope.Clear();
        }
    }

    $scope.Clear = function () {
        $scope.txtFirstName = "";
        $scope.txtLastName = "";
        $scope.txtEmail = "";
        $scope.txtContact = "";
        $scope.txtPassword = "";
    }

    $scope.Login = function () {
        if (($scope.txtEmail === "" || $scope.txtEmail == undefined) ||
            ($scope.txtPassword === "" || $scope.txtPassword == undefined)) {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields * to update",
                icon: "warning"
            });
        } else {

            for (var i = 0; i < $scope.AccountArray.length; i++) {
                var user = $scope.AccountArray[i];
                // Admin checker 
                if (user.Email === "admin@123" && user.Password === "001") {
                    isVerified = true;
                    Swal.fire({
                        title: "Success",
                        text: "Login Successful \n" + "Welcome Back Admin",
                        icon: "success"
                    }).then(function () {
                        window.location.href = "/NGSB/Admin";
                    });
                    // Any Account
                     } else if (user.Email === $scope.txtEmail && user.Password === $scope.txtPassword) {
                    isVerified = true;
                    Swal.fire({
                        title: "Success",
                        text: "Login Successful \n" + "Welcome Back " + user.FirstName + " " + user.LastName,
                        icon: "success"
                    }).then(function () {
                        window.location.href = "/NGSB/Home";
                    });
                    break;
                } else {
                    Swal.fire({
                        title: "Warning",
                        text: "Invalid Email or Password",
                        icon: "error"
                    });
                }
            }

        }
    }

    $scope.editFuncAccount = function (userindex) {
        var userdata = $scope.AccountArray[userindex]
        if (($scope.txtFirstName === "" || $scope.txtFirstName == undefined) ||
            ($scope.txtLastName === "" || $scope.txtLastName == undefined) ||
            ($scope.txtContact === "" || $scope.txtContact == undefined) ||
            ($scope.txtEmail === "" || $scope.txtEmail == undefined) ||
            ($scope.txtPassword === "" || $scope.txtPassword == undefined)
        ) {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields * to update",
                icon: "warning"
            });
        } else {
            if (userdata.FirstName === $scope.txtFirstName &&
                userdata.LastName === $scope.txtLastName &&
                userdata.Contact === $scope.txtContact &&
                userdata.Email === $scope.txtEmail &&
                userdata.Password === $scope.txtPassword
            )
                    
            {
                Swal.fire({
                    title: "Warning",
                    text: "No changes found in the required fields",
                    icon: "info"
                });
            } else {
                Swal.fire({
                    title: "Updated",
                    text: ("Updated row #" + (userindex + 1) + ": " + userdata.FName + " " + userdata.MName + " " + userdata.LName + " To \n" + $scope.txtFirstName +
                        " " + $scope.txtMiddleName + " " + $scope.txtLastName),
                    icon: "success"
                });

                        userdata.FirstName = $scope.txtFirstName 
                        userdata.LastName = $scope.txtLastName 
                        userdata.Contact = $scope.txtContact 
                        userdata.Email = $scope.txtEmail 
                        userdata.Password = $scope.txtPassword
            }
        }
    }

    $scope.delFuncAccount = function (userindex) {
        $scope.AccountArray.splice(userindex, 1)

    }

    $scope.RegisterAccount = function () {

        // Ignore this, this is for troubleshooting.
        console.log("Register Inputs:", {
            FirstName: $scope.txtFirstName,
            LastName: $scope.txtLastName,
            Email: $scope.txtEmail,
            Contact: $scope.txtContact,
            Password: $scope.txtPassword
        });

        if (($scope.txtFirstName === "" || $scope.txtFirstName == undefined) ||
            ($scope.txtLastName === "" || $scope.txtLastName == undefined) ||
            ($scope.txtEmail === "" || $scope.txtEmail == undefined) ||
            ($scope.txtContact === "" || $scope.txtContact == undefined) ||
            ($scope.txtPassword === "" || $scope.txtPassword == undefined)) {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields * to update",
                icon: "warning"
            });
        } else {
            var userdata = {
                FirstName: $scope.txtFirstName,
                LastName: $scope.txtLastName,
                Email: $scope.txtEmail,
                Contact: $scope.txtContact,
                Password: $scope.txtPassword
            }

            $scope.AccountArray.push(userdata);

            $scope.Accountlength = $scope.AccountArray.length;

            Swal.fire({
                title: "Good job!",
                text: "You added an Item",
                icon: "success"
            });
        }
    }

 



    // Class Code here

    $scope.userarray = [];

    $scope.RegisterName = function () {

        if (($scope.txtFirstName === "" || $scope.txtFirstName == undefined) ||
            ($scope.txtMiddleName === "" || $scope.txtMiddleName == undefined) ||
            ($scope.txtLastName === "" || $scope.txtLastName == undefined)) {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields * to update",
                icon: "warning"
            });
        } else {
            var userdata = {
                FName: $scope.txtFirstName,
                MName: $scope.txtMiddleName,
                LName: $scope.txtLastName
            }
            Swal.fire({
                title: "Good job!",
                text: "You added an Item",
                icon: "success"
            });

            $scope.userarray.push(userdata);

            $scope.arraylength = $scope.userarray.length;
        }
    }

    $scope.editFunc = function (userindex) {
        var userdata = $scope.userarray[userindex]
        if (($scope.txtFirstName === "" || $scope.txtFirstName == undefined) ||
            ($scope.txtMiddleName === "" || $scope.txtMiddleName == undefined) ||
            ($scope.txtLastName === "" || $scope.txtLastName == undefined)) {
            Swal.fire({
                title: "Warning",
                text: "Please insert value in the required fields * to update",
                icon: "warning"
            });
        } else {
            if (userdata.FName === $scope.txtFirstName &&
                userdata.MName === $scope.txtMiddleName &&
                userdata.LName === $scope.txtLastName) {
                Swal.fire({
                    title: "Warning",
                    text: "No changes found in the required fields",
                    icon: "info"
                });
            } else {
                Swal.fire({
                    title: "Updated",
                    text: ("Updated row #" + (userindex + 1) + ": " + userdata.FName + " " + userdata.MName + " " + userdata.LName + " To \n" + $scope.txtFirstName +
                        " " + $scope.txtMiddleName + " " + $scope.txtLastName),
                    icon: "success"
                });
                userdata.FName = $scope.txtFirstName
                userdata.MName = $scope.txtMiddleName
                userdata.LName = $scope.txtLastName
            }
        }
    }

    $scope.delFunc = function (userindex) {
        $scope.userarray.splice(userindex, 1)

    }

    $scope.RedirectFunc = function () {
        window.location.href = "/NGSB/NGSBAnotherPage"
    }


    $scope.GetUsernameFunc = function () {

        var getData = NGSBService.GetUsernameFunc();
        getData.then(function (returnedData) {
            Swal.fire({
                title: "Warning",
                text: returnedData.data,
                icon: "info"
            });
        });
    }

    $scope.updatedUsernameFunc = function () {

        var getData = NGSBService.updatedUsernameFunc("Leonardo.Ref");
        getData.then(function (returnedData) {
            Swal.fire({
                title: "Warning",
                text: returnedData.data,
                icon: "info"
            });
        })
    }

    $scope.ManipulateFunc = function () {

        var userdata = {
            FirstName: $scope.txtFirstName,
            MiddleName: $scope.txtMiddleName,
            LastName: $scope.txtLastName
        }


        var getData = NGSBService.ManipulateFunc(userdata);
        getData.then(function (returnedData) {

            Swal.fire({
                title: "Warning",
                text: returnedData.data.FirstName,
                icon: "info"
            });

        })

    }


});