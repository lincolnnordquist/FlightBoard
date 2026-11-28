document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('addFlightForm');
    const errorBox = document.getElementById('formErrors');
    if (!form) return;

    function showErrors(messages) {
        errorBox.replaceChildren(...messages.map(message => {
            const line = document.createElement('div');
            line.textContent = message;
            return line;
        }));
        errorBox.classList.remove('d-none');
    }

    form.addEventListener('submit', async (event) => {
        event.preventDefault();
        errorBox.classList.add('d-none');

        const data = Object.fromEntries(new FormData(form));
        const payload = {
            flightNumber: data.flightNumber,
            origin: data.origin,
            destination: data.destination,
            departureTime: data.departureTime,
            status: data.status,
            gate: data.gate || null,
            aircraft: data.aircraft || null
        };

        try {
            const response = await fetch('/api/flights', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });

            if (response.ok) {
                window.location.href = '/';
                return;
            }

            if (response.status === 400) {
                const problem = await response.json();
                const messages = Object.values(problem.errors ?? {}).flat();
                showErrors(messages.length ? messages : ['Please check the form and try again.']);
                return;
            }

            throw new Error(`Request failed with status ${response.status}`);
        } catch (error) {
            console.error(error);
            showErrors(['Something went wrong saving the flight.']);
        }
    });
});