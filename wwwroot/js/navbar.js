
    document.addEventListener("DOMContentLoaded", () => {

        const menuToggle =
    document.getElementById("clinicMenuToggle");

    const navPanel =
    document.getElementById("clinicNavPanel");

    if (!menuToggle || !navPanel) return;

    function closeMenu() {
        navPanel.classList.remove("is-open");
    menuToggle.classList.remove("is-open");

    menuToggle.setAttribute("aria-expanded", "false");
    menuToggle.setAttribute("aria-label", "Menüyü aç");
        }

    function toggleMenu() {
            const isOpen =
    navPanel.classList.toggle("is-open");

    menuToggle.classList.toggle("is-open", isOpen);

    menuToggle.setAttribute(
    "aria-expanded",
    String(isOpen)
    );

    menuToggle.setAttribute(
    "aria-label",
    isOpen ? "Menüyü kapat" : "Menüyü aç"
    );
        }

    menuToggle.addEventListener("click", toggleMenu);

        // Bir menü bağlantısına basılınca kapat
        navPanel.querySelectorAll("a").forEach(link => {
        link.addEventListener("click", closeMenu);
        });

        // Menü dışına basılınca kapat
        document.addEventListener("click", event => {
            if (
    !navPanel.contains(event.target) &&
    !menuToggle.contains(event.target)
    ) {
        closeMenu();
            }
        });

        // Escape ile kapat
        document.addEventListener("keydown", event => {
            if (event.key === "Escape") {
        closeMenu();
            }
        });

        // Masaüstü boyutuna geçince mobil menüyü kapat
        window.addEventListener("resize", () => {
            if (window.innerWidth > 1100) {
        closeMenu();
            }
        });

    });