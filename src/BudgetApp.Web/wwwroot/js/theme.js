(() => {
    const key = "budgetapp-theme";
    const system = window.matchMedia("(prefers-color-scheme: dark)");
    let theme = "system";
    try {
        const saved = localStorage.getItem(key);
        if (saved === "light" || saved === "dark") theme = saved;
    } catch { /* Storage may be disabled. */ }

    function applyTheme() {
        const preferred = system.matches ? "dark" : "light";
        document.documentElement.dataset.bsTheme = theme === "system" ? preferred : theme;
    }

    applyTheme();
    system.addEventListener("change", applyTheme);
    document.addEventListener("DOMContentLoaded", () => {
        const menu = document.querySelector(".theme-toggle");
        const toggle = menu.querySelector(".dropdown-toggle");
        const options = menu.querySelectorAll(".dropdown-item");

        function updateMenu() {
            for (const option of options) {
                option.setAttribute("aria-pressed", String(option.value === theme));
                if (option.value === theme) {
                    toggle.firstElementChild.className = option.firstElementChild.className;
                    toggle.setAttribute("aria-label", "Color theme, " + theme);
                }
            }
        }

        updateMenu();
        for (const option of options) {
            option.addEventListener("click", () => {
                theme = option.value;
                applyTheme();
                updateMenu();
                try {
                    localStorage.setItem(key, theme);
                } catch { /* Keep the selection for this page. */ }
            });
        }
    });
})();
