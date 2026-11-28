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
    const deleteButton = document.getElementById('deleteFlightButton');

    let currentRow = null;
    let currentFlight = null;

    document.querySelectorAll('.flight-row').forEach(row => {
        row.addEventListener('click', async () => {
            const id = row.dataset.flightId;

            currentRow = row;
            currentFlight = null;
            deleteButton.disabled = true;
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

                currentFlight = flight;
                deleteButton.disabled = false;
            } catch (error) {
                title.textContent = 'Something went wrong';
                body.textContent = 'Could not load flight details.';
                console.error(error);
            }
        });
    });

    deleteButton.addEventListener('click', async () => {
        if (!currentFlight) return;

        const confirmed = window.confirm(
            `Delete flight ${currentFlight.flightNumber}? This can't be undone.`);
        if (!confirmed) return;

        deleteButton.disabled = true;

        try {
            const response = await fetch(`/api/flights/${currentFlight.flightId}`, {
                method: 'DELETE'
            });

            if (response.ok || response.status === 404) {
                currentRow.remove();
                modal.hide();
                return;
            }

            throw new Error(`Request failed with status ${response.status}`);
        } catch (error) {
            console.error(error);
            const alert = document.createElement('div');
            alert.className = 'alert alert-danger mt-3 mb-0';
            alert.textContent = 'Could not delete the flight.';
            body.append(alert);
            deleteButton.disabled = false;
        }
    });
});