// RaceDay - small progressive enhancements shared by every page

document.addEventListener("DOMContentLoaded", function () {
    // Live preview for image uploads (event banners and profile pictures)
    document.querySelectorAll("input[type=file][data-preview]").forEach(function (input) {
        input.addEventListener("change", function () {
            var target = document.querySelector(input.dataset.preview);
            var file = input.files && input.files[0];

            if (!target || !file || !file.type.startsWith("image/")) {
                return;
            }

            var reader = new FileReader();
            reader.onload = function (e) {
                target.innerHTML = "";
                var img = document.createElement("img");
                img.src = e.target.result;
                img.alt = "Selected image preview";
                target.appendChild(img);
            };
            reader.readAsDataURL(file);
        });
    });

    
    document.querySelectorAll(".alert[data-autohide]").forEach(function (alert) {
        setTimeout(function () {
            if (window.bootstrap) {
                bootstrap.Alert.getOrCreateInstance(alert).close();
            }
        }, 6000);
    });

    
    document.querySelectorAll("form[data-once]").forEach(function (form) {
        form.addEventListener("submit", function () {
            if (window.jQuery && jQuery(form).valid && !jQuery(form).valid()) {
                return;
            }

            form.querySelectorAll("button[type=submit]").forEach(function (button) {
                button.disabled = true;
                button.dataset.originalText = button.innerHTML;
                button.innerHTML = '<span class="spinner-border spinner-border-sm me-2" aria-hidden="true"></span>Working...';
            });
        });
    });

    // Fallback when an image cannot be loaded
    document.querySelectorAll("img[data-fallback]").forEach(function (img) {
        img.addEventListener("error", function () {
            if (img.dataset.fallbackApplied) {
                return;
            }
            img.dataset.fallbackApplied = "1";
            img.src = img.dataset.fallback;
        });
    });
});
