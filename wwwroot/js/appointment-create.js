document.addEventListener("DOMContentLoaded", () => {

    const wizard = document.getElementById("appointmentWizard");

    if (!wizard) return;

    const form = document.getElementById("appointmentForm");

    const steps = [...document.querySelectorAll(".wizard-step")];

    const nextButtons = document.querySelectorAll("[data-next]");

    const backButtons = document.querySelectorAll("[data-prev]");

    const progressFill = document.getElementById("progressFill");

    const stepLabels = document.querySelectorAll("[data-step-label]");

    const currentStepInput = document.getElementById("CurrentStep");

    const veterinarianList =
        document.getElementById("veterinarianList");

    const veterinarianUrl =
        wizard.dataset.veterinarianUrl;

    const startAtInput = document.getElementById("StartAt");

    let currentStep = Number(currentStepInput.value || 0);

    let loadedServiceId = null;


    // Tarih alanında geçmiş zamanı seçmeyi engelle.
    if (startAtInput) {

        const now = new Date();

        const localNow = new Date(
            now.getTime() - now.getTimezoneOffset() * 60000
        );

        startAtInput.min = localNow.toISOString().slice(0, 16);
    }


    // Seçili hayvan var mı?
    function animalSelected() {

        return document.querySelector(
            'input[name="AnimalId"]:checked'
        ) !== null;

    }


    // Seçili hizmet var mı?
    function serviceSelected() {

        return document.querySelector(
            'input[name="ServiceId"]:checked'
        ) !== null;

    }


    // Seçili veteriner var mı?
    function veterinarianSelected() {

        return document.querySelector(
            'input[name="VeterinarianId"]:checked'
        ) !== null;

    }


    // Aşamayı göster.
    function showStep(index) {

        currentStep = index;

        steps.forEach((step, stepIndex) => {

            step.hidden = stepIndex !== index;

        });

        const progress = ((index + 1) / steps.length) * 100;

        progressFill.style.width = `${progress}%`;


        stepLabels.forEach((label, labelIndex) => {

            label.classList.toggle(
                "active",
                labelIndex === index
            );

            label.classList.toggle(
                "completed",
                labelIndex < index
            );

        });

        currentStepInput.value = index;

        window.scrollTo({
            top: wizard.offsetTop - 100,
            behavior: "smooth"
        });
    }


    // Hizmete uygun veterinerleri getir.
    async function loadVeterinarians() {

        const selectedService = document.querySelector(
            'input[name="ServiceId"]:checked'
        );

        if (!selectedService) return false;

        const serviceId = selectedService.value;

        // Aynı hizmetin veterinerlerini tekrar tekrar çekme.
        if (loadedServiceId === serviceId &&
            veterinarianList.querySelector('input[name="VeterinarianId"]')) {

            return true;
        }

        veterinarianList.replaceChildren();

        const loadingText = document.createElement("p");

        loadingText.className = "wizard-hint";
        loadingText.textContent = "Veterinerler yükleniyor...";

        veterinarianList.appendChild(loadingText);

        try {

            const response = await fetch(
                `${veterinarianUrl}?serviceId=${encodeURIComponent(serviceId)}`
            );

            if (!response.ok) {
                throw new Error("Veteriner listesi alınamadı.");
            }

            const veterinarians = await response.json();

            veterinarianList.replaceChildren();

            loadedServiceId = serviceId;

            if (veterinarians.length === 0) {

                const message = document.createElement("p");

                message.className = "wizard-hint";
                message.textContent =
                    "Bu hizmet için uygun veteriner bulunamadı.";

                veterinarianList.appendChild(message);

                return false;
            }


            veterinarians.forEach(veterinarian => {

                const item = document.createElement("div");

                item.className = "selection-item";


                const input = document.createElement("input");

                input.type = "radio";
                input.name = "VeterinarianId";
                input.value = veterinarian.id;
                input.id = `vet-${veterinarian.id}`;
                input.className = "choice-radio";
                input.required = true;


                const label = document.createElement("label");

                label.htmlFor = input.id;
                label.className =
                    "choice-card veterinarian-card";


                const avatar = document.createElement("div");

                avatar.className = "veterinarian-avatar";
                avatar.textContent = "✦";


                const content = document.createElement("div");

                content.className = "choice-card-content";


                const name = document.createElement("h3");

                name.textContent = veterinarian.fullName;


                const profession = document.createElement("p");

                profession.textContent =
                    veterinarian.professionName || "Veteriner";


                const check = document.createElement("span");

                check.className = "choice-check";
                check.textContent = "✓";


                content.append(name, profession);

                label.append(avatar, content, check);

                item.append(input, label);

                veterinarianList.appendChild(item);

            });

            return true;

        }
        catch (error) {

            console.error(error);

            veterinarianList.replaceChildren();

            const message = document.createElement("p");

            message.className = "field-validation";
            message.textContent =
                "Veterinerler yüklenirken bir hata oluştu.";

            veterinarianList.appendChild(message);

            return false;
        }
    }


    // Devam Et
    nextButtons.forEach(button => {

        button.addEventListener("click", async () => {

            if (currentStep === 0) {

                if (!animalSelected()) {
                    alert("Lütfen bir hayvan seçin.");
                    return;
                }

            }

            if (currentStep === 1) {

                if (!serviceSelected()) {
                    alert("Lütfen bir hizmet seçin.");
                    return;
                }

                // Önce üçüncü adımı aç.
                showStep(2);

                // Veterinerleri arka planda yükle.
                await loadVeterinarians();

                return;
            }

            if (currentStep < steps.length - 1) {
                showStep(currentStep + 1);
            }

        });

    });


    // Geri
    backButtons.forEach(button => {

        button.addEventListener("click", () => {

            if (currentStep > 0) {

                showStep(currentStep - 1);

            }

        });

    });


    // Hizmet değiştirilirse eski veteriner seçimini temizle.
    document.querySelectorAll('input[name="ServiceId"]')
        .forEach(input => {

            input.addEventListener("change", () => {

                loadedServiceId = null;

                if (veterinarianList) {
                    veterinarianList.replaceChildren();
                }

            });

        });


    // Son aşamada form kontrolü.
    form.addEventListener("submit", event => {

        if (!animalSelected()) {
            event.preventDefault();
            showStep(0);
            alert("Lütfen bir hayvan seçin.");
            return;
        }

        if (!serviceSelected()) {
            event.preventDefault();
            showStep(1);
            alert("Lütfen bir hizmet seçin.");
            return;
        }

        if (!veterinarianSelected()) {
            event.preventDefault();
            showStep(2);
            alert("Lütfen bir veteriner seçin.");
            return;
        }

        if (!startAtInput.value) {
            event.preventDefault();
            showStep(2);
            alert("Lütfen randevu tarihini seçin.");
            return;
        }

    });


    // İlk açılışta doğru aşamayı göster.
    showStep(Math.min(Math.max(currentStep, 0), steps.length - 1));

});