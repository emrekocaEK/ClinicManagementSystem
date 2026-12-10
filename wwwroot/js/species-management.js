
document.addEventListener("DOMContentLoaded", () => {

    const management = document.querySelector(".species-management");

    if (!management) return;

    const createModal = document.getElementById("createSpeciesModal");
    const updateModal = document.getElementById("updateSpeciesModal");

    // Düzenleme popup'ı
    document.querySelectorAll(".js-edit-species").forEach(button => {

        button.addEventListener("click", () => {

            document.getElementById("edit-species-id").value =
                button.dataset.id;

            document.getElementById("edit-species-name").value =
                button.dataset.name;

        });

    });

    // ModelState hatasında popup'ı tekrar aç.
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
