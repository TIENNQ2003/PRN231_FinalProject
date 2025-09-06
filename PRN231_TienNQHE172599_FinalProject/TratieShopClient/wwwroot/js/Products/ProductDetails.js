document.addEventListener("DOMContentLoaded", function () {
    const thumbnails = document.querySelectorAll("#list_image a");

    thumbnails.forEach(thumbnail => {
        thumbnail.addEventListener("click", function (event) {
            event.preventDefault();

            const newSrc = thumbnail.querySelector("img").src;

            const mainImage = document.querySelector("#main_image #product-detail");
            mainImage.src = newSrc;
        });
    });
});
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
function addToCart(unitPrice, discount) {
    const token = localStorage.getItem("token") || sessionStorage.getItem("token");
    if (!token) {
        // Nếu không có token, hiển thị thông báo yêu cầu đăng nhập
        Swal.fire({
            icon: 'error',
            title: 'Thêm vào giỏ hàng thất bại!',
            text: 'Bạn vui lòng đăng nhập.',
            showConfirmButton: true,
            confirmButtonText: 'OK'
        }).then(() => {
            // Sau khi người dùng nhấn OK, chuyển hướng đến trang login
            window.location.href = '/User/Login'; // Thay đổi URL này nếu đường dẫn trang login khác
        });
        return; // Dừng hàm nếu không có token
    }
    const payload = parseJwt(token);
    const userId = payload.sub; // Extracting userId from token

    var product_quantity = document.getElementById("product_quantity").value;
    var product_id = document.getElementById("product_id").value;
    const price = Math.round(unitPrice * (100 - discount) / 100); // Calculating discounted price
    const quantity = 1; // Default quantity is 1
    console.log(product_quantity);
    console.log(product_id);
    const data = {
        userId: userId,
        productId: productId,
        quantity: quantity,
        price: price,
    };
    $.ajax({
        url: 'https://localhost:7161/api/Carts',  // Adjust this URL to match your API endpoint
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify(data),
        success: function (response) {
            Swal.fire({
                icon: 'success',
                title: 'Sản phẩm đã được thêm vào giỏ hàng!',
                showConfirmButton: true,
                confirmButtonText: 'OK'
            });
        },
        error: function (xhr, status, error) {
            console.error("Error adding to cart:", error);
            Swal.fire({
                icon: 'error',
                title: 'Đã có lỗi xảy ra khi thêm sản phẩm vào giỏ hàng!',
                showConfirmButton: true,
                confirmButtonText: 'OK'
            });
        }
    });
}

setting_counter();
function setting_counter() {
    var counter = document.querySelectorAll('.counter')[0];
    if (typeof counter === 'undefined') {
        return;
    }
    var quantityInput = counter.querySelector('.quantity-input');
    var plusButton = counter.querySelector('.plus');
    var minusButton = counter.querySelector('.minus');
    var unitStock = parseInt(counter.querySelector('.unitstock').value);
    plusButton.addEventListener('click', function () {
        var currentQuantity = parseInt(quantityInput.value);
        if (currentQuantity < unitStock) {
            quantityInput.value = currentQuantity + 1;
            document.getElementById("product_quantity").value = quantityInput.value;
        }
    });
    minusButton.addEventListener('click', function () {
        var currentQuantity = parseInt(quantityInput.value);
        if (currentQuantity > 1) {
            quantityInput.value = currentQuantity - 1;
            document.getElementById("product_quantity").value = quantityInput.value;
        }
    });
    quantityInput.addEventListener('input', function () {
        var enteredValue = parseInt(quantityInput.value);
        if (isNaN(enteredValue) || enteredValue < 1) {
            quantityInput.value = 1;
            document.getElementById("product_quantity").value = quantityInput.value;
        } else if (enteredValue > unitStock) {
            quantityInput.value = unitStock;
            document.getElementById("product_quantity").value = quantityInput.value;
        }
    });
    quantityInput.addEventListener('keydown', function (e) {
        if (!((e.key >= '0' && e.key <= '9') || e.key === 'Backspace' || e.key === 'Delete')) {
            e.preventDefault();
        }
    });
    quantityInput.addEventListener('input', function () {
        document.getElementById("product_quantity").value = quantityInput.value;
    });
}