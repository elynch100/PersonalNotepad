const form = document.getElementById("entry");
if (form) {
    const field = document.getElementById("local-time");
    const instant = form.elements.Instant;
    const date = instant.value ? new Date(instant.value) : new Date();
    if (Number.isFinite(date.getTime())) {
        field.value = new Date(date.getTime() - date.getTimezoneOffset() * 60000)
            .toISOString().slice(0, 16);
    }
    form.addEventListener("submit", () => {
        instant.value = new Date(field.value).toISOString();
    });
    for (const time of document.querySelectorAll("article time")) {
        time.textContent = new Date(time.dateTime).toLocaleString(undefined,
            { dateStyle: "medium", timeStyle: "short" });
    }
}
