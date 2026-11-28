
document.addEventListener("DOMContentLoaded", () => {

    const wizard = document.getElementById("appointmentWizard");

    if (!wizard) return;

    const form = document.getElementById("appointmentForm");

    const steps = [...wizard.querySelectorAll(".wizard-step")];

    const nextButtons = wizard.querySelectorAll("[data-next]");
    const backButtons = wizard.querySelectorAll("[data-prev]");

    const progressFill = document.getElementById("progressFill");
    const stepLabels = wizard.querySelectorAll("[data-step-label]");

    const currentStepInput = document.getElementById("CurrentStep");

    const clinicList = document.getElementById("clinicList");
    const serviceList = document.getElementById("serviceList");
    const veterinarianList = document.getElementById("veterinarianList");

    const servicesUrl = wizard.dataset.servicesUrl;
    const veterinarianUrl = wizard.dataset.veterinarianUrl;

    const startAtInput = document.getElementById("StartAt");

    let currentStep = Number(currentStepInput.value || 0);

    let loadedClinicId = null;
    let loadedVeterinarianKey = null;


    // --------------------------------------------------
    // SAYFA POST SONRASI AÇILDIYSA MEVCUT LİSTELERİ TANIMA
    // --------------------------------------------------

    const initialClinic = getSelected("ClinicId");
    const initialService = getSelected("ServiceId");

    if (initialClinic &&
        serviceList.querySelector('input[name="ServiceId"]')) {

        loadedClinicId = initialClinic.value;
    }

    if (initialClinic &&
        initialService &&
        veterinarianList.querySelector('input[name="VeterinarianId"]')) {

        loadedVeterinarianKey =
            `${initialClinic.value}:${initialService.value}`;
    }


    // --------------------------------------------------
    // YARDIMCI METOTLAR
    // --------------------------------------------------

    function getSelected(name) {

        return wizard.querySelector(
            `input[name="${name}"]:checked`
        );

    }


    function showMessage(container, message, className = "wizard-hint") {

        container.replaceChildren();

        const element = document.createElement("p");

        element.className = className;
        element.textContent = message;

        container.appendChild(element);

    }


    function showStep(index) {

        currentStep = index;

        steps.forEach((step, stepIndex) => {

            step.hidden = stepIndex !== index;

        });

        const progress = ((index + 1) / steps.length) * 100;

        progressFill.style.width = `${progress}%`;


        stepLabels.forEach((label, labelIndex) => {

            label.classList.toggle("active", labelIndex === index);

            label.classList.toggle("completed", labelIndex < index);

        });

        currentStepInput.value = index;

        window.scrollTo({
            top: wizard.offsetTop - 100,
            behavior: "smooth"
        });

    }


    // --------------------------------------------------
    // SEÇİM KONTROLLERİ
    // --------------------------------------------------

    function animalSelected() {
        return getSelected("AnimalId") !== null;
    }

    function clinicSelected() {
        return getSelected("ClinicId") !== null;
    }

    function serviceSelected() {
        return getSelected("ServiceId") !== null;
    }

    function veterinarianSelected() {
        return getSelected("VeterinarianId") !== null;
    }


    // --------------------------------------------------
    // TARİH KONTROLÜ
    // --------------------------------------------------

    if (startAtInput) {

        const now = new Date();

        const localNow = new Date(
            now.getTime() - now.getTimezoneOffset() * 60000
        );

        startAtInput.min = localNow.toISOString().slice(0, 16);

    }


    // --------------------------------------------------
    // HİZMET KARTI OLUŞTURMA
    // --------------------------------------------------

    function createServiceCard(service) {

        const item = document.createElement("div");
        item.className = "selection-item";


        const input = document.createElement("input");

        input.type = "radio";
        input.name = "ServiceId";
        input.value = service.id;
        input.id = `service-${service.id}`;
        input.className = "choice-radio service-radio";
        input.required = true;


        const label = document.createElement("label");

        label.htmlFor = input.id;
        label.className = "choice-card service-card";


        const content = document.createElement("div");

        content.className = "service-card-content";


        const name = document.createElement("h3");

        name.textContent = service.name;


        const description = document.createElement("p");

        description.textContent = service.description || "";


        const details = document.createElement("div");

        details.className = "service-details";


        const duration = document.createElement("span");

        duration.textContent = `${service.duration} dakika`;


        const price = document.createElement("strong");

        const priceValue = Number(service.price);

        price.textContent =
            `${priceValue.toLocaleString("tr-TR", {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            })} ₺`;


        details.append(duration, price);

        content.append(name, description, details);


        const check = document.createElement("span");

        check.className = "choice-check";
        check.textContent = "✓";


        label.append(content, check);

        item.append(input, label);

        return item;

    }


    // --------------------------------------------------
    // VETERİNER KARTI OLUŞTURMA
    // --------------------------------------------------

    function createVeterinarianCard(veterinarian) {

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
        label.className = "choice-card veterinarian-card";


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

        return item;

    }


    // --------------------------------------------------
    // SEÇİLEN KLİNİĞİN HİZMETLERİNİ GETİR
    // --------------------------------------------------

    async function loadServices() {

        const selectedClinic = getSelected("ClinicId");

        if (!selectedClinic) return;

        const clinicId = selectedClinic.value;

        // Aynı kliniğin hizmetleri zaten yüklüyse tekrar çağırma.
        if (loadedClinicId === clinicId) {
            return;
        }

        showMessage(serviceList, "Hizmetler yükleniyor...");

        loadedClinicId = null;

        try {

            const response = await fetch(
                `${servicesUrl}?clinicId=${encodeURIComponent(clinicId)}`
            );

            if (!response.ok) {
                throw new Error("Hizmet listesi alınamadı.");
            }

            const services = await response.json();

            serviceList.replaceChildren();

            loadedClinicId = clinicId;

            if (services.length === 0) {

                showMessage(
                    serviceList,
                    "Bu klinikte şu anda sunulan aktif hizmet bulunmuyor."
                );

                return;
            }


            services.forEach(service => {

                serviceList.appendChild(
                    createServiceCard(service)
                );

            });

        }
        catch (error) {

            console.error(error);

            loadedClinicId = null;

            showMessage(
                serviceList,
                "Hizmetler yüklenirken bir hata oluştu. Tekrar deneyebilirsiniz.",
                "field-validation"
            );

        }

    }


    // --------------------------------------------------
    // SEÇİLEN KLİNİK VE HİZMETİN VETERİNERLERİNİ GETİR
    // --------------------------------------------------

    async function loadVeterinarians() {

        const selectedClinic = getSelected("ClinicId");
        const selectedService = getSelected("ServiceId");

        if (!selectedClinic || !selectedService) return;

        const clinicId = selectedClinic.value;
        const serviceId = selectedService.value;

        const requestKey = `${clinicId}:${serviceId}`;

        // Aynı klinik ve hizmet için tekrar sorgulama.
        if (loadedVeterinarianKey === requestKey) {
            return;
        }

        showMessage(
            veterinarianList,
            "Uygun veterinerler yükleniyor..."
        );

        loadedVeterinarianKey = null;

        try {

            const response = await fetch(
                `${veterinarianUrl}?clinicId=${encodeURIComponent(clinicId)}&serviceId=${encodeURIComponent(serviceId)}`
            );

            if (!response.ok) {
                throw new Error("Veteriner listesi alınamadı.");
            }

            const veterinarians = await response.json();

            veterinarianList.replaceChildren();

            loadedVeterinarianKey = requestKey;

            if (veterinarians.length === 0) {

                showMessage(
                    veterinarianList,
                    "Bu klinikte seçtiğiniz hizmeti sunan veteriner bulunamadı."
                );

                return;
            }


            veterinarians.forEach(veterinarian => {

                veterinarianList.appendChild(
                    createVeterinarianCard(veterinarian)
                );

            });

        }
        catch (error) {

            console.error(error);

            loadedVeterinarianKey = null;

            showMessage(
                veterinarianList,
                "Veterinerler yüklenirken bir hata oluştu. Tekrar deneyebilirsiniz.",
                "field-validation"
            );

        }

    }


    // --------------------------------------------------
    // KLİNİK DEĞİŞTİRİLİRSE HİZMET VE VETERİNERİ TEMİZLE
    // --------------------------------------------------

    clinicList?.addEventListener("change", event => {

        if (!event.target.matches('input[name="ClinicId"]')) {
            return;
        }

        loadedClinicId = null;
        loadedVeterinarianKey = null;

        showMessage(
            serviceList,
            "Hizmetleri görüntülemek için Devam Et butonuna basın."
        );

        showMessage(
            veterinarianList,
            "Önce klinik ve hizmet seçmelisiniz."
        );

    });


    // --------------------------------------------------
    // HİZMET DEĞİŞTİRİLİRSE VETERİNERİ TEMİZLE
    // --------------------------------------------------

    serviceList.addEventListener("change", event => {

        if (!event.target.matches('input[name="ServiceId"]')) {
            return;
        }

        loadedVeterinarianKey = null;

        showMessage(
            veterinarianList,
            "Veterinerleri görüntülemek için Devam Et butonuna basın."
        );

    });


    // --------------------------------------------------
    // DEVAM ET
    // --------------------------------------------------

    nextButtons.forEach(button => {

        button.addEventListener("click", async () => {

            // STEP 0: ANIMAL

            if (currentStep === 0) {

                if (!animalSelected()) {
                    alert("Lütfen bir hayvan seçin.");
                    return;
                }

                showStep(1);

                return;
            }


            // STEP 1: CLINIC

            if (currentStep === 1) {

                if (!clinicSelected()) {
                    alert("Lütfen bir klinik seçin.");
                    return;
                }

                // Hizmet aşamasını aç.
                showStep(2);

                // Hizmetleri yükle.
                await loadServices();

                return;
            }


            // STEP 2: SERVICE

            if (currentStep === 2) {

                if (!serviceSelected()) {
                    alert("Lütfen bir hizmet seçin.");
                    return;
                }

                // Veteriner aşamasını aç.
                showStep(3);

                // Uygun veterinerleri yükle.
                await loadVeterinarians();

            }

        });

    });


    // --------------------------------------------------
    // GERİ
    // --------------------------------------------------

    backButtons.forEach(button => {

        button.addEventListener("click", () => {

            if (currentStep > 0) {
                showStep(currentStep - 1);
            }

        });

    });


    // --------------------------------------------------
    // FORM GÖNDERİM KONTROLÜ
    // --------------------------------------------------

    form.addEventListener("submit", event => {

        if (!animalSelected()) {

            event.preventDefault();
            showStep(0);

            alert("Lütfen bir hayvan seçin.");

            return;
        }


        if (!clinicSelected()) {

            event.preventDefault();
            showStep(1);

            alert("Lütfen bir klinik seçin.");

            return;
        }


        if (!serviceSelected()) {

            event.preventDefault();
            showStep(2);

            alert("Lütfen bir hizmet seçin.");

            return;
        }


        if (!veterinarianSelected()) {

            event.preventDefault();
            showStep(3);

            alert("Lütfen bir veteriner seçin.");

            return;
        }


        if (!startAtInput.value) {

            event.preventDefault();
            showStep(3);

            alert("Lütfen randevu tarihini seçin.");

            return;
        }

    });


    // --------------------------------------------------
    // İLK AÇILIŞ
    // --------------------------------------------------

    showStep(
        Math.min(
            Math.max(currentStep, 0),
            steps.length - 1
        )
    );

});
