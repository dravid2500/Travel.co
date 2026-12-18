
document.addEventListener("DOMContentLoaded", function () {

    // =========================================
    // AUTOMATIC FILTER FORMS
    // =========================================

    document.querySelectorAll(".auto-filter-form").forEach(function (form) {

        form.querySelectorAll("input").forEach(function (input) {
            input.addEventListener("keydown", function (event) {
                if (event.key === "Enter") {
                    event.preventDefault();
                    form.requestSubmit();
                }
            });
        });

        form.querySelectorAll("select, input[type='date']").forEach(function (field) {
            field.addEventListener("change", function () {
                form.requestSubmit();
            });
        });

    });


    // =========================================
    // HOME PAGE HOTEL CAROUSEL
    // =========================================

    const carousel = document.querySelector(".carousel-stage");

    if (!carousel) return;

    const hotels = Array.from(
        carousel.querySelectorAll(".carousel-hotel-card")
    );

    if (hotels.length !== 3) return;

    const previousButton = document.getElementById("previousHotel");
    const nextButton = document.getElementById("nextHotel");

    const hotelName = document.getElementById("hotelName");
    const hotelPrice = document.getElementById("hotelPrice");
    const hotelRating = document.getElementById("hotelRating");
    const hotelDetails = document.getElementById("hotelDetails");

    let currentHotel = 0;

    function displayHotels() {

        const leftIndex = (currentHotel + 2) % 3;
        const rightIndex = (currentHotel + 1) % 3;

        hotels.forEach(function (hotel, index) {

            hotel.classList.remove("left", "center", "right");

            if (index === currentHotel) {
                hotel.classList.add("center");
            }
            else if (index === leftIndex) {
                hotel.classList.add("left");
            }
            else if (index === rightIndex) {
                hotel.classList.add("right");
            }

        });

        const selectedHotel = hotels[currentHotel];

        hotelName.textContent = selectedHotel.dataset.name;
        hotelPrice.textContent = selectedHotel.dataset.price;

        const rating = Math.max(
            0,
            Math.min(5, parseInt(selectedHotel.dataset.rating, 10) || 0)
        );

        hotelRating.textContent =
            "★".repeat(rating) + "☆".repeat(5 - rating);

        hotelDetails.href = selectedHotel.dataset.detailsUrl;

    }

    function nextHotel() {
        currentHotel = (currentHotel + 1) % 3;
        displayHotels();
    }

    function previousHotel() {
        currentHotel = (currentHotel + 2) % 3;
        displayHotels();
    }

    nextButton.addEventListener("click", nextHotel);
    previousButton.addEventListener("click", previousHotel);

    // Allow clicking the side pictures to select them
    hotels.forEach(function (hotel, index) {

        hotel.addEventListener("click", function () {
            currentHotel = index;
            displayHotels();
        });

    });

    // Display the first selected hotel
    displayHotels();

});

const stars = document.querySelectorAll(".review-star");
const ratingInput = document.getElementById("rating");
const ratingError = document.getElementById("ratingError");

function updateStars(rating) {
    stars.forEach(star => {
        const value = parseInt(star.dataset.value);
        star.textContent = value <= rating ? "★" : "☆";
    });
}

stars.forEach(star => {
    star.addEventListener("click", function () {
        const rating = parseInt(this.dataset.value);

        ratingInput.value = rating;
        ratingError.style.display = "none";

        updateStars(rating);
    });
});

document.querySelector("form").addEventListener("submit", function (event) {
    if (parseInt(ratingInput.value) < 1) {
        event.preventDefault();
        ratingError.style.display = "block";
    }
});

ratingError.style.display = "block";
