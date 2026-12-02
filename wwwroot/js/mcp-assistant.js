
document.addEventListener("DOMContentLoaded", () => {

    const toggle = document.getElementById("mcpAssistantToggle");
    const close = document.getElementById("mcpAssistantClose");
    const panel = document.getElementById("mcpAssistantPanel");

    const input = document.getElementById("mcpAssistantInput");
    const form = document.getElementById("mcpAssistantForm");

    if (!toggle || !panel) return;

    function setPanel(open) {
        panel.hidden = !open;
        toggle.setAttribute("aria-expanded", String(open));

        if (open) {
            input.focus();
        }
    }

    toggle.addEventListener("click", () => {
        setPanel(panel.hidden);
    });

    close.addEventListener("click", () => {
        setPanel(false);
    });

    document.querySelectorAll("[data-prompt]").forEach(button => {
        button.addEventListener("click", () => {
            input.value = button.dataset.prompt;
            input.focus();
        });
    });

    form.addEventListener("submit", event => {
        event.preventDefault();

        // Backend ve yapay zekâ bağlantısını sonraki aşamada ekleyeceğiz.
    });

});
