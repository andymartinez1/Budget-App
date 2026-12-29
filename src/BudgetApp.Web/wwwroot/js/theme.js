(() => {
    const root = document.documentElement;
    const key = "budgetapp-theme";
    let theme;
    try {
        theme = localStorage.getItem(key);
    } catch {
        // Storage may be disabled.
    }
    if (theme !== "dark" && theme !== "light") {
        theme = window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";
    }
    root.dataset.bsTheme = theme;

    document.addEventListener("DOMContentLoaded", () => {
        const button = document.querySelector(".theme-toggle");
        button.setAttribute("aria-pressed", String(theme === "dark"));
        button.addEventListener("click", () => {
            theme = theme === "dark" ? "light" : "dark";
            root.dataset.bsTheme = theme;
            button.setAttribute("aria-pressed", String(theme === "dark"));
            try {
                localStorage.setItem(key, theme);
            } catch {
                // The toggle still works for this page.
            }
        });
    });
})();
