// Отримуємо посилання на елементи DOM для вводу, кнопки та повідомлень
const input = document.getElementById('movieInput');
const btn = document.getElementById('searchBtn');
const errorMsg = document.getElementById('error');
const loading = document.getElementById('loading');
const result = document.getElementById('result');


// Асинхронна функція для пошуку фільму через наш API
async function searchMovie() {
    // Зчитуємо назву фільму та перевіряємо на порожній рядок
    const title = input.value.trim();
    if (!title) {
        showError("Введіть назву фільму!");
        return;
    }

    // Блокуємо кнопку, ховаємо попередні повідомлення та показуємо 
    // індикатор завантаження
    btn.disabled = true;
    errorMsg.style.display = "none";
    result.style.display = "none";
    loading.style.display = "block";


    try {
        // Виконуємо запит до нашого бекенду (мінімальний API)
        const res = await fetch(`/api/movie?title=${encodeURIComponent(title)}`);

        // Якщо статус не OK — обробляємо помилку
        if (!res.ok) {
            const data = await res.json().catch(() => ({}));
            throw new Error(data.error || `Помилка ${res.status}`);
        }

        // Парсимо JSON-відповідь
        const movie = await res.json();

        // Якщо OMDb повернув "Response: False" — показуємо помилку
        if (movie.Response === "False") {
            throw new Error(movie.Error || "Фільм не знайдено!");
        }

        // Заповнюємо елементи сторінки даними про фільм
        document.getElementById('title').textContent = movie.Title || "—";
        document.getElementById('year').textContent = movie.Year || "—";
        document.getElementById('rated').textContent = movie.Rated || "—";
        document.getElementById('runtime').textContent = movie.Runtime || "—";
        document.getElementById('director').textContent = movie.Director || "—";
        document.getElementById('actors').textContent = movie.Actors || "—";
        document.getElementById('plot').textContent = movie.Plot || "—";

        // Якщо постер є — показуємо його, інакше — заглушку
        document.getElementById('poster').src =
            movie.Poster !== "N/A"
                ? movie.Poster
                : "https://via.placeholder.com/300x450?text=Немає+афіші!";

        // Робимо блок результатів видимим
        result.style.display = "block";
    } catch (err) {
        // Виводимо повідомлення про помилку
        showError(err.message || "Щось пішло не так...");
    } finally {
        // Приховуємо індикатор завантаження та розблоковуємо кнопку
        loading.style.display = "none";
        btn.disabled = false;
    }
}


// Допоміжна функція для показу повідомлення про помилку
function showError(msg) {
    errorMsg.textContent = msg;
    errorMsg.style.display = "block";
}


// Реєструємо обробники подій для кнопки та клавіші Enter
btn.addEventListener('click', searchMovie);
input.addEventListener('keydown', e => {
    if (e.key === "Enter") {
        e.preventDefault();
        searchMovie();
    }
});