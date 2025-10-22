document.addEventListener('DOMContentLoaded', function () {
    // Category filter
    const categoryLinks = document.querySelectorAll('[data-category-id]');
    categoryLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            e.preventDefault();
            const categoryId = this.getAttribute('data-category-id');
            filterNewsByCategory(categoryId);
        });
    });

    // Contact form handling
    const contactForm = document.getElementById('contactForm');
    if (contactForm) {
        contactForm.addEventListener('submit', handleContactFormSubmit);
    }
});

async function filterNewsByCategory(categoryId) {
    try {
        const response = await fetch(`/News/ByCategory/${categoryId}`);
        const news = await response.json();
        updateNewsDisplay(news);
    } catch (error) {
        console.error('Error filtering news:', error);
    }
}

async function handleContactFormSubmit(e) {
    e.preventDefault();

    const form = e.target;
    const formData = new FormData(form);

    try {
        const response = await fetch('/Home/Contact', {
            method: 'POST',
            body: formData,
            headers: {
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            }
        });

        const result = await response.json();

        if (result.success) {
            // Show success message
            showAlert('Message sent successfully!', 'success');
            form.reset();
            bootstrap.Modal.getInstance(document.getElementById('contactModal')).hide();
        } else {
            showAlert(result.error || 'An error occurred.', 'danger');
        }
    } catch (error) {
        console.error('Error:', error);
        showAlert('An error occurred while sending your message.', 'danger');
    }
}

function showAlert(message, type) {
    const alertDiv = document.createElement('div');
    alertDiv.className = `alert alert-${type} alert-dismissible fade show`;
    alertDiv.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;

    document.querySelector('main').prepend(alertDiv);

    setTimeout(() => {
        alertDiv.remove();
    }, 5000);
}