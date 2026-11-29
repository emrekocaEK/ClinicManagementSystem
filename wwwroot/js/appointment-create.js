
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

    const appointmentDate = document.getElementById("AppointmentDate");
    const timeSlots = document.getElementById("availableTimeSlots");
    const startAt = document.getElementById("StartAt");

    const servicesUrl = wizard.dataset.servicesUrl;
    const veterinarianUrl = wizard.dataset.veterinarianUrl;
    const timeSlotsUrl = wizard.dataset.timeSlotsUrl;

    let currentStep = Number(currentStepInput.value || 0);

    const getSelected = name =>
        wizard.querySelector(`input[name="${name}"]:checked`);

    const selectedClinic = getSelected("ClinicId");
    const selectedService = getSelected("ServiceId");

    let loadedClinicId =
        selectedClinic && serviceList.querySelector('[name="ServiceId"]')
            ? selectedClinic.value
            : null;

    let loadedVeterinarianKey =
        selectedClinic && selectedService &&
            veterinarianList.querySelector('[name="VeterinarianId"]')
            ? `${selectedClinic.value}:${selectedService.value}`
            : null;

    // Bir HTML elementi oluşturur.
    function element(tag, className = "", text = "") {
        const node = document.createElement(tag);
        node.className = className;
        node.textContent = text;
        return node;
    }

    // Bilgilendirme mesajı gösterir.
    function showMessage(container, message, className = "wizard-hint") {
        container.replaceChildren(element("p", className, message));
    }

    // İlerleme ve adım görünümünü günceller.
    function showStep(index) {
        currentStep = index;

        steps.forEach((step, i) => {
            step.hidden = i !== index;
        });

        progressFill.style.width =
            `${(index / (steps.length - 1)) * 100}%`;

        stepLabels.forEach((label, i) => {
            label.classList.toggle("active", i === index);
            label.classList.toggle("completed", i < index);
        });

        currentStepInput.value = index;

        window.scrollTo({
            top: wizard.offsetTop - 100,
            behavior: "smooth"
        });
    }

    // Dinamik hizmet ve veteriner kartlarını oluşturur.
    function createCard(name, id, title, description, type, icon = "") {
        const item = element("div", "selection-item");

        const input = element("input", `choice-radio ${type === "service" ? "service-radio" : ""}`);
        input.type = "radio";
        input.name = name;
        input.value = id;
        input.id = `${type}-${id}`;
        input.required = true;

        const label = element("label", `choice-card ${type}-card`);
        label.htmlFor = input.id;

        if (icon) {
            label.append(element("div", "veterinarian-avatar", icon));
        }

        const content = element("div",
            type === "service" ? "service-card-content" : "choice-card-content"
        );

        content.append(
            element("h3", "", title),
            element("p", "", description || "")
        );

        if (type === "service") {
            const details = element("div", "service-details");
            details.append(
                element("span", "", `${arguments[6]} dakika`),
                element("strong", "", `${Number(arguments[7]).toLocaleString("tr-TR", {
                    minimumFractionDigits: 2,
                    maximumFractionDigits: 2
                })} ₺`)
            );
            content.append(details);
        }

        label.append(content, element("span", "choice-check", "✓"));
        item.append(input, label);

        return item;
    }

    // Kliniğin hizmetlerini JSON olarak getirir.
    async function loadServices() {
        const clinic = getSelected("ClinicId");
        if (!clinic || loadedClinicId === clinic.value) return;

        const services = await fetch(
            `${servicesUrl}?clinicId=${clinic.value}`
        ).then(response => response.json());

        serviceList.replaceChildren();
        loadedClinicId = clinic.value;

        if (!services.length) {
            showMessage(serviceList, "Bu klinikte aktif hizmet bulunmuyor.");
            return;
        }

        services.forEach(service => {
            serviceList.append(
                createCard(
                    "ServiceId",
                    service.id,
                    service.name,
                    service.description,
                    "service",
                    "",
                    service.duration,
                    service.price
                )
            );
        });
    }

    // Kliniğe ve hizmete uygun veterinerleri JSON olarak getirir.
    async function loadVeterinarians() {
        const clinic = getSelected("ClinicId");
        const service = getSelected("ServiceId");

        if (!clinic || !service) return;

        const key = `${clinic.value}:${service.value}`;
        if (loadedVeterinarianKey === key) return;

        const params = new URLSearchParams({
            clinicId: clinic.value,
            serviceId: service.value
        });

        const veterinarians = await fetch(
            `${veterinarianUrl}?${params}`
        ).then(response => response.json());

        veterinarianList.replaceChildren();
        loadedVeterinarianKey = key;

        if (!veterinarians.length) {
            showMessage(veterinarianList, "Bu hizmet için uygun veteriner bulunamadı.");
            return;
        }

        veterinarians.forEach(veterinarian => {
            veterinarianList.append(
                createCard(
                    "VeterinarianId",
                    veterinarian.id,
                    veterinarian.fullName,
                    veterinarian.professionName,
                    "veterinarian",
                    "✦"
                )
            );
        });
    }

    // Saat listesini temizler.
    function clearTimeSlots(message = "Önce veteriner ve tarih seçiniz.") {
        startAt.value = "";
        showMessage(timeSlots, message, "text-muted");
    }

    // Seçilen veteriner ve tarihe uygun saatleri JSON olarak getirir.
    async function loadTimeSlots(preserveSelection = false) {
        const previousStartAt = preserveSelection ? startAt.value : "";

        const veterinarian = getSelected("VeterinarianId");
        const service = getSelected("ServiceId");
        const date = appointmentDate.value;

        clearTimeSlots("Uygun saatler yükleniyor...");

        if (!veterinarian || !service || !date) {
            clearTimeSlots();
            return;
        }

        const params = new URLSearchParams({
            veterinarianId: veterinarian.value,
            serviceId: service.value,
            appointmentDate: date
        });

        const result = await fetch(
            `${timeSlotsUrl}?${params}`
        ).then(response => response.json());

        timeSlots.replaceChildren();

        if (!result.success || !result.slots.length) {
            clearTimeSlots("Seçilen tarih için uygun saat bulunamadı.");
            return;
        }

        result.slots.forEach(slot => {
            const button = element("button", "btn btn-outline-primary", slot);
            button.type = "button";

            if (previousStartAt === `${date}T${slot}`) {
                button.classList.add("active");
                startAt.value = previousStartAt;
            }

            button.addEventListener("click", () => {
                timeSlots.querySelectorAll("button").forEach(x =>
                    x.classList.remove("active")
                );

                button.classList.add("active");
                startAt.value = `${date}T${slot}`;
            });

            timeSlots.append(button);
        });
    }

    // Tarih için geçmiş günlerin seçilmesini engeller.
    const today = new Date(
        Date.now() - new Date().getTimezoneOffset() * 60000
    ).toISOString().slice(0, 10);

    appointmentDate.min = today;

    // Klinik değişince önceki hizmet, veteriner ve saat seçimini temizler.
    clinicList?.addEventListener("change", event => {
        if (!event.target.matches('[name="ClinicId"]')) return;

        loadedClinicId = null;
        loadedVeterinarianKey = null;

        showMessage(serviceList, "Hizmetleri görmek için Devam Et butonuna basın.");
        showMessage(veterinarianList, "Önce hizmet seçmelisiniz.");
        clearTimeSlots();
    });

    // Hizmet değişince veteriner ve saat seçimini temizler.
    serviceList.addEventListener("change", event => {
        if (!event.target.matches('[name="ServiceId"]')) return;

        loadedVeterinarianKey = null;
        showMessage(veterinarianList, "Veterinerleri görmek için Devam Et butonuna basın.");
        clearTimeSlots();
    });

    // Veteriner veya tarih değişince uygun saatleri getirir.
    veterinarianList.addEventListener("change", () => loadTimeSlots());
    appointmentDate.addEventListener("change", () => loadTimeSlots());

    // Wizard adımları arasında ilerler.
    nextButtons.forEach(button => {
        button.addEventListener("click", async () => {
            if (currentStep === 0) {
                if (!getSelected("AnimalId")) {
                    alert("Lütfen bir hayvan seçin.");
                    return;
                }

                showStep(1);
            }
            else if (currentStep === 1) {
                if (!getSelected("ClinicId")) {
                    alert("Lütfen bir klinik seçin.");
                    return;
                }

                showStep(2);
                await loadServices();
            }
            else if (currentStep === 2) {
                if (!getSelected("ServiceId")) {
                    alert("Lütfen bir hizmet seçin.");
                    return;
                }

                showStep(3);
                await loadVeterinarians();
            }
        });
    });

    // Önceki adıma döner.
    backButtons.forEach(button => {
        button.addEventListener("click", () => {
            if (currentStep > 0) showStep(currentStep - 1);
        });
    });

    // ModelState hatasıyla sayfa yeniden açıldıysa önceki saat seçimini yükler.
    if (getSelected("VeterinarianId") && appointmentDate.value) {
        loadTimeSlots(true);
    }

    // Form gönderilmeden önce zorunlu seçimleri kontrol eder.
    form.addEventListener("submit", event => {
        const checks = [
            ["AnimalId", 0, "Lütfen bir hayvan seçin."],
            ["ClinicId", 1, "Lütfen bir klinik seçin."],
            ["ServiceId", 2, "Lütfen bir hizmet seçin."],
            ["VeterinarianId", 3, "Lütfen bir veteriner seçin."]
        ];

        for (const [name, step, message] of checks) {
            if (!getSelected(name)) {
                event.preventDefault();
                showStep(step);
                alert(message);
                return;
            }
        }

        if (!appointmentDate.value || !startAt.value) {
            event.preventDefault();
            showStep(3);
            alert("Lütfen randevu tarihini ve saatini seçin.");
        }
    });

    showStep(
        Math.min(Math.max(currentStep, 0), steps.length - 1)
    );
});
