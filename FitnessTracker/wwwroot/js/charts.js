window.FitnessCharts = (() => {
    const green = "#2f7d4f";
    const lime = "#b8e069";
    const ink = "#18211d";

    async function getJson(url) {
        const response = await fetch(url, { headers: { "Accept": "application/json" } });
        if (!response.ok) {
            throw new Error("Chart data request failed.");
        }

        return await response.json();
    }

    function showChartError(canvasId) {
        const element = document.getElementById(canvasId);
        if (!element) {
            return;
        }

        const message = document.createElement("p");
        message.className = "text-muted mb-0";
        message.textContent = "Графиката не може да бъде заредена в момента.";
        element.replaceWith(message);
    }

    function createBarChart(canvasId, labels, values, label) {
        const element = document.getElementById(canvasId);
        if (!element || typeof Chart === "undefined") {
            return;
        }

        new Chart(element, {
            type: "bar",
            data: {
                labels,
                datasets: [{
                    label,
                    data: values,
                    borderColor: green,
                    backgroundColor: "rgba(47, 125, 79, 0.72)",
                    borderRadius: 6
                }]
            },
            options: {
                responsive: true,
                plugins: { legend: { display: false } },
                scales: { y: { beginAtZero: true } }
            }
        });
    }

    function createLineChart(canvasId, labels, values, label) {
        const element = document.getElementById(canvasId);
        if (!element || typeof Chart === "undefined") {
            return;
        }

        new Chart(element, {
            type: "line",
            data: {
                labels,
                datasets: [{
                    label,
                    data: values,
                    fill: true,
                    tension: 0.32,
                    borderColor: green,
                    backgroundColor: "rgba(184, 224, 105, 0.22)",
                    pointBackgroundColor: ink
                }]
            },
            options: {
                responsive: true,
                plugins: { legend: { display: false } },
                scales: { y: { beginAtZero: false } }
            }
        });
    }

    async function loadDashboardCharts(url) {
        try {
            const data = await getJson(url);
            createBarChart("weeklyCaloriesChart", data.weekLabels, data.burnedCalories, "Изгорени калории");
            createLineChart("weightTrendChart", data.weightLabels, data.weightValues, "Тегло");
        } catch {
            showChartError("weeklyCaloriesChart");
            showChartError("weightTrendChart");
        }
    }

    async function loadWeightChart(url) {
        try {
            const data = await getJson(url);
            createLineChart("weightOnlyChart", data.map(x => x.label), data.map(x => x.value), "Тегло");
        } catch {
            showChartError("weightOnlyChart");
        }
    }

    return {
        loadDashboardCharts,
        loadWeightChart
    };
})();
