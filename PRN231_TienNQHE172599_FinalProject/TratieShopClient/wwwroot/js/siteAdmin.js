
$.ajaxSetup({
    beforeSend: function (xhr) {
        const token = localStorage.getItem("tokenAdmin") || sessionStorage.getItem("tokenAdmin");
        console.log("Token Admin lấy được:", localStorage.getItem("tokenAdmin"));
        if (token) {
            xhr.setRequestHeader("Authorization", "Bearer " + token);
            console.log("🔐 Gửi kèm token:", token);
        } else {
            window.location.href = "/AccessDenied/AccessDenied";
        }
    },
    error: function (xhr) {
        console.log("Token Admin lấy được:", localStorage.getItem("tokenAdmin"));
        if (xhr.status === 401) {
            alert("Phiên đăng nhập đã hết hạn! Vui lòng đăng nhập lại.");
            logout();
        }
    }
});
function logout() {
    localStorage.removeItem("tokenAdmin");
    sessionStorage.removeItem("tokenAdmin");
    window.location.href = "/account/login";
}