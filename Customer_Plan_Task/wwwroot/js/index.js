let selectedCustomerId = null;

async function loadCustomers() {
    const res = await fetch('/api/customer');
    const customers = await res.json();
    const tbody = document.getElementById('tableBody');

    tbody.innerHTML = '';

    customers.forEach(c => {
        const row = document.createElement('tr');
        row.id = `row-${c.customerId}`;
        row.innerHTML = `
    <td>${c.customerName}</td>
    <td>${c.planName}</td>
    <td>${c.email}</td>
    <td>${c.mobileNumber}</td>

    <td>${c.startDate ?? 'N/A'}</td>
    <td>${c.expirationDate ?? 'N/A'}</td>
    <td>
        <a href="/UsageReport.html?customerId=${c.customerId}"
            class="btn btn-sm btn-primary">Report Usage</a>
    </td> `
        tbody.appendChild(row);
    });
}

loadCustomers();
