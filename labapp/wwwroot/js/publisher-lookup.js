async function loadPublishers(filter, select, info) {
    const name = filter.value.trim();
    if (name.length < 2) { info.textContent = 'Wpisz co najmniej 2 znaki nazwy wydawcy.'; return; }

    const url = '/api/gravity/publishers?name=' + encodeURIComponent(name) + '&limit=20';
    const response = await fetch(url, { headers: { 'Accept': 'application/json' } });  // ciasteczko logowania idzie automatycznie
    if (response.status === 401) { info.textContent = 'Sesja wygasła – zaloguj się ponownie.'; return; }
    if (!response.ok) { info.textContent = 'Błąd serwera: HTTP ' + response.status; return; }

    const publishers = await response.json();             // [{ id: 882, name: "HarperCollins" }, …]

    select.replaceChildren(new Option('— brak wydawcy —', ''));   // czyścimy poprzednie wyniki
    for (const p of publishers) {
        select.add(new Option(p.name, p.id));              // new Option(tekst, wartość)
    }
    info.textContent = publishers.length === 0 ? 'Brak wydawców pasujących do filtra.'
                                               : 'Znaleziono: ' + publishers.length + '. Wybierz z listy.';
}

// podłączenie zdarzeń
document.querySelectorAll('[data-publisher-lookup]').forEach(box => {
    const filter = box.querySelector('[data-lookup-filter]');
    const select = box.querySelector('select');
    const info = box.querySelector('[data-lookup-info]');
    const run = () => loadPublishers(filter, select, info);

    box.querySelector('[data-lookup-button]').addEventListener('click', run);
    filter.addEventListener('keydown', e => {               // Enter w polu filtra nie wysyła formularza
        if (e.key === 'Enter') { e.preventDefault(); run(); }
    });
    //debounce - opóźnianie wysyłania żądania
});