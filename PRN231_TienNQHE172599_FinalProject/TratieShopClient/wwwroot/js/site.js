
$.ajaxSetup({
    beforeSend: function (xhr) {
        const token = localStorage.getItem("token") || sessionStorage.getItem("token");
        console.log("Token lấy được:", localStorage.getItem("token"));
        if (token) {
            xhr.setRequestHeader("Authorization", "Bearer " + token);
            console.log("🔐 Gửi kèm token:", token);
        }
    },
    error: function (xhr) {
        console.log("Token lấy được:", localStorage.getItem("token"));
        if (xhr.status === 401) {
            alert("Phiên đăng nhập đã hết hạn! Vui lòng đăng nhập lại.");
            logout();
        }
    }
});
function logout() {
    localStorage.removeItem("token");
    sessionStorage.removeItem("token");
    window.location.href = "/account/login";
}