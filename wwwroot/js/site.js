document.documentElement.classList.add("js");

const header = document.querySelector(".site-header");
const updateHeader = () => header?.classList.toggle("scrolled", window.scrollY > 10);
window.addEventListener("scroll", updateHeader, { passive: true });
updateHeader();

// animation des cartes
const items = document.querySelectorAll(".reveal");
if ("IntersectionObserver" in window) {
    const observer = new IntersectionObserver((entries) => {
        entries.forEach((entry) => {
            if (entry.isIntersecting) {
                entry.target.classList.add("visible");
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.12 });
    items.forEach((item) => observer.observe(item));
} else {
    items.forEach((item) => item.classList.add("visible"));
}

// filtre projets
const filterButtons = document.querySelectorAll(".chip[data-filter]");
const projectCards = document.querySelectorAll("#projectGrid .project-card");
const emptyState = document.getElementById("emptyState");

filterButtons.forEach((button) => {
    button.addEventListener("click", () => {
        const filter = button.dataset.filter;
        filterButtons.forEach((b) => b.classList.toggle("active", b === button));

        let count = 0;
        projectCards.forEach((card) => {
            const tags = card.dataset.tags.split("|");
            const show = filter === "*" || tags.includes(filter);
            card.classList.toggle("is-hidden", !show);
            if (show) {
                card.classList.add("visible");
                count++;
            }
        });

        if (emptyState) {
            emptyState.hidden = count > 0;
        }
    });
});
