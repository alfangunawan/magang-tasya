let apexHomeChart = null;

window.apexChartsHelper = {
    renderHomeChart: function (elementId, data) {

        const options = {
            chart: {
                type: 'donut',
                height: 300
            },
            series: data,
            labels: ['ODP', 'ODC', 'Pole'],
            legend: {
                position: 'bottom'
            },
            dataLabels: {
                enabled: true
            }
        };

        const el = document.getElementById(elementId);
        if (!el) return;

        if (apexHomeChart) {
            apexHomeChart.destroy();
        }

        apexHomeChart = new ApexCharts(el, options);
        apexHomeChart.render();
    }
};

window.apexChartsHelper.renderDailyHomeChart = function (elementId, categories, data) {

    const options = {
        chart: {
            type: 'area',
            height: 300,
            toolbar: { show: false }
        },
        series: [
            {
                name: 'Device Audits',
                data: data
            }
        ],
        xaxis: {
            categories: categories
        },
        stroke: {
            curve: 'smooth',
            width: 3
        },
        markers: {
            size: 4
        },
        colors: ['#0d6efd'],
        legend: {
            position: 'top'
        },
        dataLabels: {
            enabled: false
        },
        grid: {
            borderColor: '#e9ecef'
        }
    };

    const el = document.getElementById(elementId);
    if (!el) return;

    if (window.apexLineChart) {
        window.apexLineChart.destroy();
    }

    window.apexLineChart = new ApexCharts(el, options);
    window.apexLineChart.render();
};