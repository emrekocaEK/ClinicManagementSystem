
document.addEventListener("DOMContentLoaded", () => {

    const management = document.querySelector(".service-management");

    if (!management) return;

    const editModalElement =
        document.getElementById("updateServiceModal");

    const createModalElement =
        document.getElementById("createServiceModal");

    // Düzenleme butonuna basıldığında seçili hizmeti popup'a aktar.
    document.querySelectorAll(".js-edit-service").forEach(button => {

        button.addEventListener("click", () => {

            document.getElementById("edit-id").value =
                button.dataset.id;

            document.getElementById("edit-name").value =
                button.dataset.name;

            document.getElementById("edit-price").value =
                button.dataset.price;

            document.getElementById("edit-duration").value =
                button.dataset.duration;

            document.getElementById("edit-description").value =
                button.dataset.description;

            document.getElementById("edit-active").checked =
                button.dataset.active === "true";

        });

    });

    // Sunucu tarafındaki doğrulama başarısız olursa popup'ı tekrar aç.
    const openCreateModal =
        management.dataset.openCreateModal === "true";

    const openEditModal =
        management.dataset.openEditModal === "true";

    if (openCreateModal && createModalElement) {
        bootstrap.Modal
            .getOrCreateInstance(createModalElement)
            .show();
    }

    if (openEditModal && editModalElement) {
        bootstrap.Modal
            .getOrCreateInstance(editModalElement)
            .show();
    }

});
