
document.addEventListener("DOMContentLoaded", () => {

    const management = document.querySelector(".clinic-management");

    if (!management) return;

    const createModal =
        document.getElementById("createClinicModal");

    const updateModal =
        document.getElementById("updateClinicModal");

    // Düzenleme popup'ına klinik bilgilerini aktar.
    document.querySelectorAll(".js-edit-clinic").forEach(button => {

        button.addEventListener("click", () => {

            document.getElementById("edit-clinic-id").value =
                button.dataset.id;

            document.getElementById("edit-clinic-name").value =
                button.dataset.name;

            document.getElementById("edit-clinic-location").value =
                button.dataset.location;

            document.getElementById("edit-clinic-description").value =
                button.dataset.description;

            document.getElementById("edit-clinic-contact").value =
                button.dataset.contact;

            document.getElementById("edit-clinic-telephone").value =
                button.dataset.telephone;

        });

    });

    // ModelState doğrulaması başarısızsa popup'ı tekrar aç.
    if (management.dataset.openCreateModal === "true") {

        bootstrap.Modal
            .getOrCreateInstance(createModal)
            .show();

    }

    if (management.dataset.openEditModal === "true") {

        bootstrap.Modal
            .getOrCreateInstance(updateModal)
            .show();

    }

});
