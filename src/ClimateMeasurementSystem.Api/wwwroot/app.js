const measurementTimeElement = document.querySelector("#measurement-time");
if (measurementTimeElement) {
    measurementTimeElement.innerHTML = "";
}

// Byt ut bas-URL och endpoints så de matchar ert körande ASP.NET Core-API
const API_BASE_URL = "https://localhost:8000";
const REFRESH_INTERVAL_MS = 10 * 60 * 1000; // 10 minuter

const ENDPOINTS = {
    outsideTemp: `${API_BASE_URL}/api/measurements/outside/temperature/latest`,
    insideTemp: `${API_BASE_URL}/api/measurements/inside/temperature/latest`,
    insideHumidity: `${API_BASE_URL}/api/measurements/inside/humidity/latest`
};

const ALL_THEMES = [
    "theme-neutral",
    "theme-blue",
    "theme-light-orange",
    "theme-light-red",
    "theme-dark-blue",
    "theme-light-blue",
    "theme-green",
    "theme-orange",
    "theme-medium-blue",
    "theme-deeper-blue"
];

function applyTheme(cardElement, themeClass) {
    if (!cardElement) return;
    cardElement.classList.remove(...ALL_THEMES);
    cardElement.classList.add(themeClass);
}

function getOutsideTempTheme(value) {
    if (value < -1) return "theme-dark-blue";
    if (value >= 0 && value <= 9) return "theme-light-blue";
    if (value >= 10 && value <= 19) return "theme-green";
    if (value > 19) return "theme-orange";
    return "theme-light-blue";
}

function getInsideTempTheme(value) {
    if (value < 15) return "theme-light-blue";
    if (value <= 25) return "theme-light-orange";
    return "theme-light-red";
}

function getInsideHumidityTheme(value) {
    if (value < 30) return "theme-light-blue";
    if (value < 60) return "theme-medium-blue";
    return "theme-deeper-blue";
}

function formatTimestamp(rawTimestamp) {
    if (!rawTimestamp) return "--";
    const parsed = new Date(rawTimestamp);
    if (Number.isNaN(parsed.getTime())) return String(rawTimestamp);
    return parsed.toLocaleString("sv-SE", {
        dateStyle: "short",
        timeStyle: "medium"
    });
}

function updateClock() {
    const now = new Date();
    const dateEl = document.getElementById("current-date");
    const timeEl = document.getElementById("current-time");

    if (dateEl) {
        dateEl.textContent = now.toLocaleDateString("sv-SE");
    }
    if (timeEl) {
        timeEl.textContent = now.toLocaleTimeString("sv-SE");
    }
}

async function fetchMetric({
    url,
    cardId,
    valueId,
    timeId,
    statusId,
    defaultUnit,
    getTheme
}) {
    const cardEl = document.getElementById(cardId);
    const valueEl = document.getElementById(valueId);
    const timeEl = document.getElementById(timeId);
    const statusEl = statusId ? document.getElementById(statusId) : null;

    try {
        const response = await fetch(url);

        if (response.status === 204 || response.status === 404) {
            applyTheme(cardEl, "theme-neutral");
            if (valueEl) valueEl.textContent = `-- ${defaultUnit}`;
            if (timeEl) timeEl.textContent = "Mätning: --";
            if (statusEl) statusEl.textContent = "Ingen mätning tillgänglig.";
            return;
        }

        if (!response.ok) {
            throw new Error(`HTTP ${response.status}`);
        }

        const data = await response.json();
        const numericValue = Number(data?.value);

        if (Number.isNaN(numericValue)) {
            applyTheme(cardEl, "theme-neutral");
            if (valueEl) valueEl.textContent = `-- ${defaultUnit}`;
            if (timeEl) timeEl.textContent = `Mätning: ${formatTimestamp(data?.timestamp)}`;
            if (statusEl) statusEl.textContent = "Ogiltigt mätvärde.";
            return;
        }

        const unit = data?.unit || defaultUnit;
        const unitEl = document.getElementById(valueId.replace("-value", "-unit"));
        if (unitEl) {
            valueEl.textContent = numericValue.toFixed(1);
            unitEl.textContent = unit;
        } else {
            // Rensa eventuell befintlig enhet om HTML saknar separat unit-element
            valueEl.textContent = `${numericValue.toFixed(1)} ${unit}`;
        }
        if (timeEl) timeEl.textContent = `Mätning: ${formatTimestamp(data?.timestamp)}`;
        if (statusEl) statusEl.textContent = "";

        applyTheme(cardEl, getTheme(numericValue));
    } catch (error) {
        console.error(`Fel vid hämtning från ${url}:`, error);
        applyTheme(cardEl, "theme-neutral");
        if (valueEl) valueEl.textContent = `-- ${defaultUnit}`;
        if (timeEl) timeEl.textContent = "Mätning: --";
        if (statusEl) statusEl.textContent = "Kunde inte hämta data från API.";
    }
}

async function refreshAllMetrics() {
    const lastUpdatedEl = document.getElementById("last-updated");

    await Promise.all([
        fetchMetric({
            url: ENDPOINTS.outsideTemp,
            cardId: "card-outside-temp",
            valueId: "outside-temp-value",
            timeId: "outside-temp-time",
            statusId: "outside-temp-status",
            defaultUnit: "°C",
            getTheme: getOutsideTempTheme
        }),
        fetchMetric({
            url: ENDPOINTS.insideTemp,
            cardId: "card-inside-temp",
            valueId: "inside-temp-value",
            timeId: "inside-temp-time",
            statusId: "inside-temp-status",
            defaultUnit: "°C",
            getTheme: getInsideTempTheme
        }),
        fetchMetric({
            url: ENDPOINTS.insideHumidity,
            cardId: "card-humidity",
            valueId: "humidity-value",
            timeId: "humidity-time",
            statusId: "humidity-status",
            defaultUnit: "%",
            getTheme: getInsideHumidityTheme
        })
    ]);

    if (lastUpdatedEl) {
        lastUpdatedEl.textContent = new Date().toLocaleString("sv-SE");
    }
}

updateClock();
setInterval(updateClock, 1000);

refreshAllMetrics();
setInterval(refreshAllMetrics, REFRESH_INTERVAL_MS);

document.getElementById("refresh-btn")?.addEventListener("click", refreshAllMetrics);