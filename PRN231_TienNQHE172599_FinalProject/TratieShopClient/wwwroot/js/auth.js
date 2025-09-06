$(document).ready(function () {
    setupAjaxToken(); // Thiết lập token cho các request Ajax
    checkAuth();

    // Xử lý đăng nhập
    $("#loginForm").submit(function (event) {
        event.preventDefault();

        const username = $("#username").val();
        const password = $("#password").val();

        // ✅ XÓA token cũ trước khi đăng nhập
        //localStorage.removeItem("token");
        //sessionStorage.removeItem("token");

        $.ajax({
            url: "https://localhost:7161/api/users/signin",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({
                UserName: username,
                PassWord: password
            }),
            success: function (response) {
                if (response && response.code) {
                    const token = response.code;
                    const payload = parseJwt(token);
                    const roleName = payload.RoleName;
                    const userId = payload.sub; // UserId
                    if (roleName == "admin") {
                        localStorage.setItem("tokenAdmin", token);
                        sessionStorage.setItem("tokenAdmin", token);
                        //localStorage.setItem("userIdAdmin", token);
                        //sessionStorage.setItem("userIdAdmin", token);
                        window.location.href = "/Statistic/Index";
                    } else {
                        localStorage.setItem("token", token);
                        sessionStorage.setItem("token", token);
                        localStorage.setItem("userId", token);
                        sessionStorage.setItem("userId", token);
                        window.location.href = "/Home/HomePage";
                    }
                    //// ✅ Thiết lập lại Ajax với token mới
                    //setupAjaxToken();

                    // ✅ Chuyển hướng sau khi đăng nhập
                } else {
                    $("#error_login").text("Tài khoản hoặc mật khẩu không chính xác.");
                }
            },
            error: function () {
                $("#error_login").text("Đăng nhập thất bại. Vui lòng thử lại.");
            }
        });
    });

    // Đăng xuất
    $("#logoutButton").click(function () {
        logout();
    });
});

// ✅ Hàm thiết lập token cho Ajax request
function setupAjaxToken() {
    $.ajaxSetup({
        beforeSend: function (xhr) {
            const token = localStorage.getItem("token") || sessionStorage.getItem("token");
            if (token) {
                xhr.setRequestHeader("Authorization", "Bearer " + token);
                console.log("🔐 Gửi kèm token:", token);
            }
        },
        error: function (xhr) {
            if (xhr.status === 401) {
                alert("Phiên đăng nhập đã hết hạn! Vui lòng đăng nhập lại.");
                logout();
            }
        }
    });
}

// ✅ Kiểm tra nếu chưa đăng nhập thì chuyển về trang login
function checkAuth() {
    const token = localStorage.getItem("token") || sessionStorage.getItem("token");
    if (!token && window.location.pathname.toLowerCase() !== "/user/login") {
        window.location.href = "/user/login";
    }
}

// ✅ Đăng xuất
function logout() {
    localStorage.removeItem("token");
    sessionStorage.removeItem("token");
    window.location.href = "/user/login";
}
function parseJwt(token) {
    try {
        const base64Url = token.split('.')[1];
        const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
        const jsonPayload = decodeURIComponent(atob(base64).split('').map(function (c) {
            return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
        }).join(''));
        return JSON.parse(jsonPayload);
    } catch (e) {
        return null;
    }
}
