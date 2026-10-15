app.service("NGSBService", function ($http) {

    this.GetUsernameFunc = function () {
        return $http.get("/NGSB/GetUsername");
    }

    this.updatedUsernameFunc = function (uname) {
        var response = $http({
            method: "post",
            url: "/NGSB/UpdatedUsername",
            params: {
                username: uname
            }
        })

        return response;
    }

    this.ManipulateFunc = function (udata) {

        var response = $http({
            method: "post",
            url: "/NGSB/ManipulateData",
            data: udata
        });

        return response;

    }

    this.CreateEmployeeFunc = function() {
        var response = $http({
            mathod: "post",
            url: "/NGSB/CreateEmployee"
        })
    }

});
