document.addEventListener("DOMContentLoaded", function () {

    const speciesSelect = document.getElementById("SpeciesId");
    const breedSelect = document.getElementById("BreedId");

    if (!speciesSelect || !breedSelect) {
        console.error("Species veya Breed dropdown bulunamadı.");
        return;
    }


    // 1. Bütün ırkları sayfa açılırken hafızaya al.
    const allBreeds = Array.from(
        breedSelect.querySelectorAll("option[data-species-id]")
    ).map(option => ({
        id: option.value,
        name: option.textContent.trim(),
        speciesId: Number(option.dataset.speciesId)
    }));


    // Sayfa ilk açıldığında seçili olan ırkı sakla.
    const initialBreedId = breedSelect.value;


    // 2. Irk listesini seçilen türe göre filtrele.
    function filterBreeds(clearSelection = false) {

        const selectedSpeciesId = Number(speciesSelect.value);

        const previousBreedId = clearSelection
            ? ""
            : (breedSelect.value || initialBreedId);


        // Seçilen türe ait ırkları bul.
        const filteredBreeds = allBreeds.filter(breed =>
            breed.speciesId === selectedSpeciesId
        );


        // Dropdown'u temizle.
        breedSelect.replaceChildren();


        // Placeholder oluştur.
        const placeholder = document.createElement("option");

        placeholder.value = "";

        if (!selectedSpeciesId) {
            placeholder.textContent = "Önce tür seçiniz";
        }
        else if (filteredBreeds.length === 0) {
            placeholder.textContent = "Bu tür için ırk bulunmuyor";
        }
        else {
            placeholder.textContent = "Irk seçiniz";
        }

        breedSelect.appendChild(placeholder);


        // Filtrelenen ırkları ekle.
        filteredBreeds.forEach(breed => {

            const option = document.createElement("option");

            option.value = breed.id;
            option.textContent = breed.name;

            option.dataset.speciesId = breed.speciesId;

            breedSelect.appendChild(option);

        });


        // Yalnızca tür seçilmemişse veya ırk yoksa devre dışı bırak.
        breedSelect.disabled =
            !selectedSpeciesId || filteredBreeds.length === 0;


        // Önceden seçilmiş ırk hâlâ geçerliyse koru.
        const selectedBreedExists = filteredBreeds.some(
            breed => breed.id === previousBreedId
        );

        breedSelect.value = selectedBreedExists
            ? previousBreedId
            : "";


        // Kontrol amaçlı.
        console.log({
            selectedSpeciesId,
            totalBreeds: allBreeds.length,
            filteredBreeds: filteredBreeds.length,
            disabled: breedSelect.disabled
        });

    }


    // 3. Tür değişince ırk seçimini temizle ve filtrele.
    speciesSelect.addEventListener("change", function () {
        filterBreeds(true);
    });


    // 4. İlk açılışta filtrelemeyi gerçekleştir.
    filterBreeds();

});
