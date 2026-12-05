(() => {
    const toggle = document.querySelector("[data-theme-toggle]");
    if (!toggle) {
        return;
    }

    const updateLabel = () => {
        const isDark = document.documentElement.getAttribute("data-bs-theme") === "dark";
        toggle.querySelector("[data-theme-label]").textContent = isDark ? "Claro" : "Oscuro";
        toggle.querySelector("[data-theme-sr-label]").textContent = isDark
            ? "Cambiar a tema claro"
            : "Cambiar a tema oscuro";
        toggle.setAttribute("aria-pressed", String(isDark));
    };

    toggle.addEventListener("click", () => {
        const nextTheme = document.documentElement.getAttribute("data-bs-theme") === "dark"
            ? "light"
            : "dark";
        document.documentElement.setAttribute("data-bs-theme", nextTheme);
        localStorage.setItem("g2-theme", nextTheme);
        updateLabel();
    });

    updateLabel();

    // ---------- Conversión de fechas UTC (servidor) → hora local (cliente) ----------
    // Cualquier elemento con el atributo data-utc="ISO8601" se reescribe con la hora
    // en la zona horaria del navegador del usuario.
    function renderLocalTimes() {
        document.querySelectorAll("[data-utc]").forEach((el) => {
            const iso = el.getAttribute("data-utc");
            if (!iso) return;
            try {
                // Añadir la Z de UTC si falta (algunos DateTime de SQLite vienen sin especificar zona)
                const isoWithZ = iso.endsWith("Z") ? iso : iso + "Z";
                const date = new Date(isoWithZ);
                if (isNaN(date.getTime())) return;
                el.textContent = date.toLocaleString("es-ES", {
                    weekday: "short",
                    day: "2-digit",
                    month: "2-digit",
                    year: "numeric",
                    hour: "2-digit",
                    minute: "2-digit",
                    hour12: false
                });
                el.classList.add("utc-rendered");
            } catch (e) {
                // Si falla, se deja el texto original (generalmente la fecha UTC cruda)
            }
        });
    }

    // Ejecutar al cargar y también tras cualquier navegación AJAX/ Turbo-like si se usa.
    document.addEventListener("DOMContentLoaded", renderLocalTimes);
    window.addEventListener("load", renderLocalTimes);
})();
