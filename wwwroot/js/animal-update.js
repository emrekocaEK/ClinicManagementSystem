document.addEventListener("DOMContentLoaded", function () {

    const speciesSelect = document.getElementById("SpeciesId");
    const breedSelect = document.getElementById("BreedId");

    if (!speciesSelect || !breedSelect) {
        return;
    }


    // İlk placeholder seçeneğini bul.
    const placeholder = breedSelect.querySelector(
        'option[value=""]'
    );


    // Bütün ırkları sayfa ilk açıldığında hafızaya al.
    const allBreeds = Array.from(
        breedSelect.querySelectorAll("option[data-species-id]")
    ).map(option => {

        const clone = option.cloneNode(true);

        clone.selected = false;

        return clone;

    });


    // İlk açılıştaki seçili ırkı korumak için.
    const initialBreedId = breedSelect.value;


    function filterBreeds(preserveSelection = false) {

        const selectedSpeciesId = speciesSelect.value;

        const selectedBreedId = preserveSelection
            ? breedSelect.value || initialBreedId
            : "";


        // Eski ırk seçeneklerini temizle.
        breedSelect.querySelectorAll("option[data-species-id]")
            .forEach(option => option.remove());


        // Seçilen türe uygun ırkları bul.
        const filteredBreeds = allBreeds.filter(option => {

            return option.dataset.speciesId === selectedSpeciesId;

        });


        // Uygun ırkları tekrar ekle.
        filteredBreeds.forEach(option => {

            breedSelect.add(option.cloneNode(true));

        });


        // Placeholder metnini ayarla.
        if (!selectedSpeciesId) {

            placeholder.textContent = "Önce tür seçiniz";

        }
        else if (filteredBreeds.length === 0) {

            placeholder.textContent = "Bu tür için ırk bulunmuyor";

        }
        else {

            placeholder.textContent = "Irk seçiniz";

        }


        // Irk seçimi yapılamayacaksa dropdown'u devre dışı bırak.
        breedSelect.disabled =
            !selectedSpeciesId || filteredBreeds.length === 0;


        // Mevcut ırk hâlâ seçilen türe aitse seçili tut.
        const selectedBreedExists = filteredBreeds.some(option => {

            return option.value === selectedBreedId;

        });


        breedSelect.value = selectedBreedExists
            ? selectedBreedId
            : "";

    }


    // Tür değiştiğinde ırk seçimini sıfırla.
    speciesSelect.addEventListener("change", function () {

        filterBreeds(false);

    });


    // İlk açılışta mevcut tür ve ırkı koru.
    filterBreeds(true);

});