
document.addEventListener("DOMContentLoaded", () => {

    const form = document.querySelector("[data-vet-form]");

    if (!form) return;

    const list = form.querySelector("[data-availability-list]");
    const template = document.querySelector("#availability-row-template");
    const addButton = form.querySelector("[data-add-availability]");
    const feedback = form.querySelector("[data-form-feedback]");
    const emptyMessage = form.querySelector("[data-empty-message]");

    const dayNames = {
        0: "Pazar",
        1: "Pazartesi",
        2: "Salı",
        3: "Çarşamba",
        4: "Perşembe",
        5: "Cuma",
        6: "Cumartesi"
    };

    if (!list || !template) return;

    // Model binding için indeksleri yeniden düzenle.
    function reindexRows() {

        const rows = [...list.querySelectorAll("[data-availability-row]")];

        rows.forEach((row, index) => {

            row.querySelectorAll("[data-field]").forEach(input => {

                const field = input.dataset.field;

                input.name = `Availabilities[${index}].${field}`;

            });

        });

        if (emptyMessage) {
            emptyMessage.style.display = rows.length === 0 ? "block" : "none";
        }
    }

    // Yeni çalışma aralığı ekle.
    if (addButton) {

        addButton.addEventListener("click", () => {

            const fragment = template.content.cloneNode(true);

            list.appendChild(fragment);

            reindexRows();

        });

    }

    // Çalışma aralığı sil.
    list.addEventListener("click", event => {

        const removeButton = event.target.closest("[data-remove-availability]");

        if (!removeButton) return;

        const row = removeButton.closest("[data-availability-row]");

        if (row) {
            row.remove();
            reindexRows();
        }

    });

    function toMinutes(value) {

        if (!value) return null;

        const parts = value.split(":").map(Number);

        return parts[0] * 60 + parts[1];

    }

    function clearErrors() {

        if (feedback) {
            feedback.classList.remove("show");
            feedback.textContent = "";
        }

        form.querySelectorAll(".is-invalid").forEach(input => {
            input.classList.remove("is-invalid");
        });

    }

    // Form gönderilmeden önce tüm aralıkları kontrol et.
    form.addEventListener("submit", event => {

        clearErrors();

        reindexRows();

        const rows = [...list.querySelectorAll("[data-availability-row]")];

        const errors = [];
        const groupedDays = {};

        if (rows.length === 0) {
            errors.push("En az bir çalışma aralığı eklemelisiniz.");
        }

        rows.forEach(row => {

            const dayInput = row.querySelector('[data-field="DayOfWeek"]');
            const startInput = row.querySelector('[data-field="StartTime"]');
            const endInput = row.querySelector('[data-field="EndTime"]');

            const day = Number(dayInput.value);

            const start = toMinutes(startInput.value);
            const end = toMinutes(endInput.value);

            if (
                start === null ||
                end === null ||
                start >= end
            ) {

                errors.push(
                    `${dayNames[day]}: Başlangıç ve bitiş saatlerini kontrol edin.`
                );

                startInput.classList.add("is-invalid");
                endInput.classList.add("is-invalid");

                return;
            }

            if (!groupedDays[day]) {
                groupedDays[day] = [];
            }

            groupedDays[day].push({
                start,
                end,
                startInput,
                endInput
            });

        });

        // Aynı güne ait bütün aralıklar karşılaştırılır.
        Object.entries(groupedDays).forEach(([day, intervals]) => {

            intervals.sort((a, b) => a.start - b.start);

            for (let i = 1; i < intervals.length; i++) {

                const previous = intervals[i - 1];
                const current = intervals[i];

                if (current.start < previous.end) {

                    errors.push(
                        `${dayNames[day]} günü çalışma saatleri çakışıyor.`
                    );

                    previous.startInput.classList.add("is-invalid");
                    previous.endInput.classList.add("is-invalid");

                    current.startInput.classList.add("is-invalid");
                    current.endInput.classList.add("is-invalid");

                }

            }

        });

        if (errors.length > 0) {

            event.preventDefault();

            if (feedback) {

                feedback.textContent = errors.join(" ");

                feedback.classList.add("show");

                feedback.scrollIntoView({
                    behavior: "smooth",
                    block: "center"
                });

            }

        }

    });

    reindexRows();

});
