// Filtro rápido de tablas: escribe en el input con clase .table-filter y oculta las filas que no coinciden.
document.addEventListener("input", function (e) {
    if (!e.target.classList.contains("table-filter")) return;
    var table = document.querySelector(e.target.dataset.target);
    if (!table) return;
    var term = e.target.value.toLowerCase();
    table.querySelectorAll("tbody tr").forEach(function (row) {
        row.style.display = row.textContent.toLowerCase().includes(term) ? "" : "none";
    });
});
