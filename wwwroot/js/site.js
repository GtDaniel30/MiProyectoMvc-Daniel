document.addEventListener("DOMContentLoaded", () => {
    const searchInput = document.querySelector("[data-autofocus]");
    if (searchInput instanceof HTMLInputElement) {
        searchInput.focus();
        searchInput.setSelectionRange(searchInput.value.length, searchInput.value.length);
    }

    const cards = document.querySelectorAll(".reveal-card");
    cards.forEach((card, index) => {
        window.setTimeout(() => {
            card.classList.add("is-visible");
        }, 90 * index);
    });
});
