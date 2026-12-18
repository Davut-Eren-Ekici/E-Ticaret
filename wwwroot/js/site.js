document.addEventListener("DOMContentLoaded", function () {
    const authButtons = document.querySelectorAll("[data-requires-auth='true']");

    authButtons.forEach(function (btn) {
        btn.addEventListener("click", function () {
            // Backend bağlandığında burası /Account/Login?returnUrl=... yönlendirmesine bağlanacak
            alert("Sepete ürün eklemek için Giriş Yap veya Üye Ol ekranına yönlendirileceksiniz.");
        });
    });
});