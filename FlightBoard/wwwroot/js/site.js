// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function addRow(list, label, value) {
    const dt = document.createElement('dt');
    dt.className = 'col-sm-4';
    dt.textContent = label;

    const dd = document.createElement('dd');
    dd.className = 'col-sm-8';
    dd.textContent = value ?? 'N/A';

    list.append(dt, dd);
}

document.addEventListener('DOMContentLoaded', () => {
    const modalElement = document.getElementById('flightModal');
    if (!modalElement) return;

    const modal = new bootstrap.Modal(modalElement);
    const title = document.getElementById('flightModalLabel');
    const body = document.getElementById('flightModalBody');

    document.querySelectorAll('.flight-row').forEach(row => {
        row.addEventListener('click', async () => {
            const id = row.dataset.flightId;

            title.textContent = 'Loading...';
            body.textContent = '';
            modal.show();

            try {
                const response = await fetch(`/api/flights/${id}`);
                if (!response.ok) {
                    throw new Error(`Request failed with status ${response.status}`);
                }
                const flight = await response.json();

                title.textContent = `Flight ${flight.flightNumber}`;

                const list = document.createElement('dl');
                list.className = 'row mb-0';
                addRow(list, 'Route', `${flight.origin} to ${flight.destination}`);
                addRow(list, 'Departs', new Date(flight.departureTime)
                    .toLocaleString([], { dateStyle: 'medium', timeStyle: 'short' }));
                addRow(list, 'Status', flight.status);
                addRow(list, 'Gate', flight.gate);
                addRow(list, 'Aircraft', flight.aircraft);

                body.replaceChildren(list);
            } catch (error) {
                title.textContent = 'Something went wrong';
                body.textContent = 'Could not load flight details.';
                console.error(error);
            }
        });
    });
});
