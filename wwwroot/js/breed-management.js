
document.addEventListener("DOMContentLoaded", () => {

    const management = document.querySelector(".breed-management");

    if (!management) return;

    const createModal =
        document.getElementById("createBreedModal");

    const updateModal =
        document.getElementById("updateBreedModal");

    // Düzenleme popup'ına seçilen ırkın bilgilerini aktar.
    document.querySelectorAll(".js-edit-breed").forEach(button => {

        button.addEventListener("click", () => {

            document.getElementById("edit-breed-id").value =
                button.dataset.id;

            document.getElementById("edit-breed-name").value =
                button.dataset.name;

        });

    });

    // Validation başarısız olduğunda ilgili popup'ı yeniden aç.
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
