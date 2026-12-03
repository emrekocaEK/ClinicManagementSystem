
document.addEventListener("DOMContentLoaded", () => {

    const toggle = document.getElementById("mcpAssistantToggle");
    const close = document.getElementById("mcpAssistantClose");
    const panel = document.getElementById("mcpAssistantPanel");

    const input = document.getElementById("mcpAssistantInput");
    const form = document.getElementById("mcpAssistantForm");

    const messages = document.getElementById("mcpAssistantMessages");
    const sendButton = document.getElementById("mcpAssistantSend");

    const suggestions = panel?.querySelector(".mcp-assistant-suggestions");

    if (!toggle || !panel || !form || !input || !messages) return;

    const sendUrl = form.dataset.sendUrl;

    const token = form.querySelector(
        'input[name="__RequestVerificationToken"]'
    ).value;

    let conversationHistory = [];

    // Sohbet penceresini açıp kapatır.
    function setPanel(open) {
        panel.hidden = !open;
        toggle.setAttribute("aria-expanded", String(open));

        if (open) input.focus();
    }

    toggle.addEventListener("click", () => {
        setPanel(panel.hidden);
    });

    close.addEventListener("click", () => {
        setPanel(false);
    });

    // Mesaj balonunu oluşturur.
    function addMessage(role, content) {

        const row = document.createElement("div");

        row.className = role === "user"
            ? "mcp-message mcp-user-message"
            : "mcp-message assistant-message";

        if (role === "assistant") {

            const avatar = document.createElement("div");

            avatar.className = "mcp-message-avatar";
            avatar.innerHTML = '<i class="fa-solid fa-robot"></i>';

            row.appendChild(avatar);
        }

        const bubble = document.createElement("div");
        bubble.className = "mcp-message-content";

        const paragraph = document.createElement("p");
        paragraph.textContent = content;

        bubble.appendChild(paragraph);
        row.appendChild(bubble);

        messages.appendChild(row);

        messages.scrollTop = messages.scrollHeight;

        return row;
    }

    // Hızlı mesaj seçenekleri.
    document.querySelectorAll("[data-prompt]").forEach(button => {

        button.addEventListener("click", () => {

            input.value = button.dataset.prompt;
            input.focus();

        });

    });

    // Gemini'ye mesaj gönderir.
    form.addEventListener("submit", async event => {

        event.preventDefault();

        const message = input.value.trim();

        if (!message || sendButton.disabled) return;

        const previousHistory = conversationHistory.slice(-12);

        addMessage("user", message);

        input.value = "";

        if (suggestions) {
            suggestions.hidden = true;
        }

        const loadingMessage = addMessage(
            "assistant",
            "Yanıt hazırlanıyor..."
        );

        sendButton.disabled = true;

        try {

            const response = await fetch(sendUrl, {

                method: "POST",

                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": token
                },

                body: JSON.stringify({
                    message: message,
                    history: previousHistory
                })

            });

            const result = await response.json();

            if (!response.ok) {
                throw new Error(
                    result.reply || "Mesaj gönderilemedi."
                );
            }

            loadingMessage.remove();

            addMessage("assistant", result.reply);

            // Sonraki mesajlarda önceki konuşmayı kullan.
            conversationHistory.push(
                { role: "user", content: message },
                { role: "assistant", content: result.reply }
            );

            conversationHistory =
                conversationHistory.slice(-12);

        }
        catch (error) {

            loadingMessage.remove();

            console.error(error);

            addMessage(
                "assistant",
                error.message || "Bir bağlantı hatası oluştu."
            );

        }
        finally {

            sendButton.disabled = false;
            input.focus();

        }

    });

    // Enter gönderir, Shift + Enter yeni satır açar.
    input.addEventListener("keydown", event => {

        if (event.key === "Enter" && !event.shiftKey) {

            event.preventDefault();

            form.requestSubmit();

        }

    });

});
