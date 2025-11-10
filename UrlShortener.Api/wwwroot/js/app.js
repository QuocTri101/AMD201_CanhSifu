window.historyData = [];

// localStorage key to persist hidden (client-side) ids
const HIDDEN_KEY = 'hiddenShortenedIds';

function getHiddenIds() {
    try {
        const raw = localStorage.getItem(HIDDEN_KEY);
        if (!raw) return new Set();
        const arr = JSON.parse(raw);
        return new Set(arr.map(String));
    } catch {
        return new Set();
    }
}

function setHiddenIds(set) {
    const arr = Array.from(set);
    localStorage.setItem(HIDDEN_KEY, JSON.stringify(arr));
}

async function shortenUrl() {
    const url = document.getElementById("urlInput").value.trim();
    const result = document.getElementById("result");
    const loader = document.getElementById("loader");

    result.style.display = "none";
    loader.style.display = "block";

    if (!url) {
        loader.style.display = "none";
        result.style.display = "block";
        result.innerText = "⚠️ Please enter a URL.";
        return;
    }

    try {
        const response = await fetch("/api/url/shorten", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ url })
        });

        const data = await response.json();
        loader.style.display = "none";
        result.style.display = "block";

        if (response.ok && data.shortUrl) {
            result.innerHTML = `✅ Short URL: <a href="${data.shortUrl}" target="_blank">${data.shortUrl}</a>`;
            await loadHistory();
        } else {
            result.innerText = `❌ ${data.error || "Failed to shorten URL"}`;
        }
    } catch (err) {
        loader.style.display = "none";
        result.style.display = "block";
        result.innerText = "🚫 Error connecting to server.";
    }
}

function renderHistory(list) {
    const tableBody = document.querySelector("#historyTable tbody");
    const baseUrl = window.location.origin;
    tableBody.innerHTML = "";

    list.forEach(item => {
        const shortOriginal = item.originalUrl.length > 50
            ? item.originalUrl.substring(0, 50) + "..."
            : item.originalUrl;

        const shortShortUrl = `${baseUrl}/${item.code}`;
        const shortShortDisplay = shortShortUrl.length > 30
            ? shortShortUrl.substring(0, 30) + "..."
            : shortShortUrl;

        const createdAtVN = new Date(item.createdAt)
            .toLocaleString('vi-VN', { hour12: false });

        tableBody.innerHTML += `
                        <tr data-id="${item.id}">
                            <td><a href="${item.originalUrl}" target="_blank">${shortOriginal}</a></td>
                            <td><a href="${shortShortUrl}" target="_blank">${shortShortDisplay}</a></td>
                            <td>${createdAtVN}</td>
                            <td class="action-cell">
                                <button class="delete-btn" data-id="${item.id}" onclick="confirmDelete(event, ${item.id})">❌</button>
                            </td>
                        </tr>`;
    });
}

async function loadHistory() {
    const tableBody = document.querySelector("#historyTable tbody");
    tableBody.innerHTML = "<tr><td colspan='4'>⏳ Loading...</td></tr>";

    try {
        const response = await fetch("/api/url/history");
        const data = await response.json();

        if (!Array.isArray(data) || data.length === 0) {
            tableBody.innerHTML = "<tr><td colspan='4'>No history found.</td></tr>";
            window.historyData = [];
            return;
        }

        // apply client-side "hidden" filter so hidden items are not shown
        const hidden = getHiddenIds();
        window.historyData = data.filter(item => !hidden.has(String(item.id)));
        renderHistory(window.historyData);

    } catch (err) {
        tableBody.innerHTML = "<tr><td colspan='4'>🚫 Failed to load history</td></tr>";
    }
}

function filterHistory() {
    const q = document.getElementById("searchInput").value.trim().toLowerCase();
    if (!q) {
        renderHistory(window.historyData);
        return;
    }

    const filtered = window.historyData.filter(item =>
        (item.originalUrl || "").toLowerCase().includes(q) ||
        (item.code || "").toLowerCase().includes(q)
    );

    renderHistory(filtered);
}

// NEW: only hide client-side (no server DELETE)
async function confirmDelete(ev, id) {
    ev.stopPropagation();
    if (!id) return;
    if (!confirm("Hide this shortened URL from the list? (This does not delete it from the server)")) return;

    // Add id to hidden set and persist
    const hidden = getHiddenIds();
    hidden.add(String(id));
    setHiddenIds(hidden);

    // Remove from cached history and re-render (respecting current filter)
    window.historyData = window.historyData.filter(x => String(x.id) !== String(id));
    filterHistory();
}

window.onload = loadHistory;