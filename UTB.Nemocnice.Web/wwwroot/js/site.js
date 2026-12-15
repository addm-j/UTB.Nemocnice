document.addEventListener("DOMContentLoaded", function () {
    const normalizeText = (text) =>
        (text || "")
            .toString()
            .normalize("NFD")
            .replace(/[\u0300-\u036f]/g, "")
            .toLowerCase()
            .trim();

    document.querySelectorAll("input[data-table-search]").forEach((input) => {
        const tableSelector = input.getAttribute("data-table-search");
        const table = tableSelector ? document.querySelector(tableSelector) : null;
        if (!table || !table.tBodies.length) {
            return;
        }

        const tbody = table.tBodies[0];
        const colIndices = (input.getAttribute("data-search-cols") || "")
            .split(",")
            .map((s) => parseInt(s.trim(), 10))
            .filter((n) => !Number.isNaN(n));

        const noResultsSelector = input.getAttribute("data-no-results");
        const noResultsEl = noResultsSelector ? document.querySelector(noResultsSelector) : null;

        const filterRows = () => {
            const terms = normalizeText(input.value).split(/\s+/).filter(Boolean);
            const rows = Array.from(tbody.rows);
            let visibleCount = 0;

            rows.forEach((row) => {
                if (terms.length === 0) {
                    row.style.display = "";
                    visibleCount++;
                    return;
                }

                const sourceCells = colIndices.length > 0
                    ? colIndices.map((idx) => row.cells[idx]).filter(Boolean)
                    : Array.from(row.cells);

                const haystack = normalizeText(
                    sourceCells.map((cell) => cell.textContent).join(" ")
                );

                const isMatch = terms.every((term) => haystack.includes(term));
                row.style.display = isMatch ? "" : "none";
                if (isMatch) {
                    visibleCount++;
                }
            });

            if (noResultsEl) {
                noResultsEl.classList.toggle("d-none", visibleCount > 0);
            }
        };

        input.addEventListener("input", filterRows);
    });
});