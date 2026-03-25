// Авто-закрытие alert сообщений
document.addEventListener('DOMContentLoaded', function () {
    setTimeout(function () {
        const alerts = document.querySelectorAll('.alert');
        alerts.forEach(function (alert) {
            const bsAlert = new bootstrap.Alert(alert);
            bsAlert.close();
        });
    }, 5000);

    // Копирование ссылки
    const copyBtn = document.querySelector('.btn-copy-link');
    if (copyBtn) {
        copyBtn.addEventListener('click', function () {
            const url = window.location.href;
            navigator.clipboard.writeText(url).then(() => {
                const originalHtml = copyBtn.innerHTML;
                copyBtn.innerHTML = '<i class="bi bi-check"></i> Скопировано!';
                setTimeout(() => {
                    copyBtn.innerHTML = originalHtml;
                }, 2000);
            });
        });
    }

    // Звёздный рейтинг при добавлении отзыва
    const starButtons = document.querySelectorAll('.rating-stars .star-btn');
    const ratingInput = document.getElementById('RatingInput');
    if (starButtons.length && ratingInput) {
        starButtons.forEach(btn => {
            btn.addEventListener('click', function () {
                const rating = this.getAttribute('data-rating');
                ratingInput.value = rating;
                // Обновляем иконки
                starButtons.forEach((b, index) => {
                    const icon = b.querySelector('i');
                    if (index < rating) {
                        icon.classList.remove('bi-star');
                        icon.classList.add('bi-star-fill');
                    } else {
                        icon.classList.remove('bi-star-fill');
                        icon.classList.add('bi-star');
                    }
                });
            });
        });
        // Инициализация (по умолчанию 5)
        ratingInput.value = 5;
    }

    // Подтверждение удаления (если будет)
    const deleteButtons = document.querySelectorAll('.btn-delete');
    deleteButtons.forEach(btn => {
        btn.addEventListener('click', function (e) {
            if (!confirm('Вы уверены, что хотите удалить этот курс?')) {
                e.preventDefault();
            }
        });
    });
});

// Форматирование цены (можно использовать в будущем)
function formatPrice(price) {
    return new Intl.NumberFormat('ru-RU', {
        style: 'currency',
        currency: 'RUB',
        minimumFractionDigits: 0
    }).format(price);
}