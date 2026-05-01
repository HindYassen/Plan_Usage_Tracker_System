const params = new URLSearchParams(window.location.search);
const customerId = params.get('customerId');

async function loadDetails() {
    if (!customerId) {
        showError('No customer selected');
        return;
    }

    try {
        const res = await fetch(`/api/customer/${customerId}`);
        const data = await res.json();

        document.getElementById('loading').classList.add('d-none');
        document.getElementById('detailCard').classList.remove('d-none');

        document.getElementById('customerName').textContent = data.customerName;
        document.getElementById('email').textContent = data.email ?? 'N/A';
        document.getElementById('mobileNumber').textContent = data.mobileNumber ?? 'N/A';

        document.getElementById('planName').textContent = data.planName ?? 'No Plan';
        document.getElementById('totalCount').textContent = data.totalCount ?? 'N/A';
        document.getElementById('usedCount').textContent = data.usedCount ?? 'N/A';
        document.getElementById('remaining').textContent = data.remaining ?? 'N/A';
        document.getElementById('graceCount').textContent = data.graceCount ?? 'N/A';
        document.getElementById('graceUsed').textContent = data.graceUsed ?? 'N/A';
        document.getElementById('graceRemaining').textContent = data.graceRemaining ?? 'N/A';


        document.getElementById('expirationDate').textContent = data.expirationDate ?? 'N/A';
        document.getElementById('startDate').textContent = data.startDate ?? 'N/A';


    } catch (err) {
        showError('Failed to load customer: ' + err.message);
    }
}

async function submitUsage() {
    const usageCount = parseInt(document.getElementById('usageCount').value);

    if (!usageCount || usageCount <= 0) {
        showUsageResult('Please enter a valid usage count', 'danger');
        return;
    }

    const res = await fetch('/api/usage/report', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ customerId, usageCount })
    });

    const data = await res.json();

    if (data.type === 'Success') {
        showUsageResult(
            `${data.reason} | Remaining: <strong>${data.remaining}</strong>`,
            'success'
        );
    } else {
        showUsageResult(
            `${data.reason} | Remaining: <strong>${data.remaining}</strong>`,
            'danger'
        );
    }

    loadDetails();
}
function showUsageResult(message, type) {
    const div = document.getElementById('usageResult');
    div.className = `alert alert-${type}`;
    div.innerHTML = message;
    div.classList.remove('d-none');
}

function showError(message) {
    document.getElementById('loading').classList.add('d-none');
    const err = document.getElementById('error');
    err.textContent = message;
    err.classList.remove('d-none');
}

loadDetails();
