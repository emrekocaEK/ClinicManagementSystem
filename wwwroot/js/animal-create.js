document.addEventListener("DOMContentLoaded", function () {

    const speciesSelect = document.getElementById("SpeciesId");
    const breedSelect = document.getElementById("BreedId");

    if (!speciesSelect || !breedSelect) {
        return;
    }

    const placeholder = breedSelect.querySelector('option[value=""]');

    // Sayfa ilk açıldığında bütün ırkları bir kez hafızaya al.
    const allBreedOptions = Array.from(
        breedSelect.querySelectorAll("option[data-species-id]")
    ).map(option => {
        const clone = option.cloneNode(true);
        clone.selected = false;
        return clone;
    });

    // POST hatasıyla sayfa geri açılmışsa seçili ırkı koru.
    const initialBreedId = breedSelect.value;


    function filterBreeds(clearSelection = false) {

        const selectedSpeciesId = speciesSelect.value;

        // Tür değiştiyse eski ırk seçimini temizle.
        const previousBreedId = clearSelection
            ? ""
            : breedSelect.value || initialBreedId;


        // Eski option'ları kaldır.
        breedSelect.querySelectorAll("option[data-species-id]")
            .forEach(option => option.remove());


        // Seçilen türe ait ırkları bul.
        const filteredBreeds = allBreedOptions.filter(option =>
            option.dataset.speciesId === selectedSpeciesId
        );


        // Uygun ırkları dropdown'a ekle.
        filteredBreeds.forEach(option => {
            breedSelect.add(option.cloneNode(true));
        });


        // Placeholder metnini güncelle.
        if (!selectedSpeciesId) {
            placeholder.textContent = "Önce tür seçiniz";
        }
        else if (filteredBreeds.length === 0) {
            placeholder.textContent = "Bu tür için ırk bulunmuyor";
        }
        else {
            placeholder.textContent = "Irk seçiniz";
        }


        // Uygun ırk yoksa dropdown'u devre dışı bırak.
        breedSelect.disabled =
            !selectedSpeciesId || filteredBreeds.length === 0;


        // Önceki seçili ırk hâlâ geçerliyse koru.
        const selectedBreedExists = filteredBreeds.some(
            option => option.value === previousBreedId
        );

        breedSelect.value = selectedBreedExists
            ? previousBreedId
            : "";
    }


    // Tür değiştiğinde filtrele ve eski ırkı temizle.
    speciesSelect.addEventListener("change", function () {
        filterBreeds(true);
    });


    // Sayfa ilk açıldığında da filtreleme yap.
    filterBreeds();

});