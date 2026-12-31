const error = document.getElementById('error');
const chart = document.getElementById('chart');
const escapeXml = value => String(value).replace(/[&<>\"']/g, character => ({
    '&': '&amp;',
    '<': '&lt;',
    '>': '&gt;',
    '\"': '&quot;',
    "'": '&#39;'
}[character]));

fetch('/api/banzai-log', { headers: { Accept: 'application/json' } })
    .then(response => {
        if (!response.ok) throw new Error(`Request failed (${response.status})`);
        return response.json();
    })
    .then(renderRuns)
    .catch(exception => {
        error.textContent = `Could not load runs: ${exception.message}`;
        error.hidden = false;
    });

function renderRuns(runs) {
    if (!runs.length) {
        return;
    }

    const data = runs
        .map(run => ({ ...run, total: run.events.reduce((sum, event) => sum + event.count, 0) }))
        .sort((a, b) => a.total - b.total);
    const eventTypes = [...new Set(data.flatMap(run => run.events.map(event => event.entry)))].sort();
    const eventColors = new Map(eventTypes.map((entry, index) => [
        entry,
        `hsl(${Math.round(index * 137.508 % 360)} 78% 53%)`
    ]));
    renderLegend(eventTypes, eventColors);

    const maxTotal = Math.max(...data.map(run => run.total), 1);
    const width = 900;
    const left = 72;
    const right = 28;
    const top = 24;
    const bottom = 48;
    const plotWidth = width - left - right;
    const rowGap = 30;
    const plotHeight = Math.max(300, data.length * rowGap);
    const height = top + bottom + plotHeight;
    const scale = plotWidth / maxTotal;
    let svg = `<svg viewBox="0 0 ${width} ${height}" role="img" aria-label="Stacked event counts for ${data.length} runs">`;
    const tickCount = Math.min(8, maxTotal);

    for (let i = 0; i <= tickCount; i++) {
        const value = Math.round(maxTotal * i / tickCount);
        const x = left + value * scale;
        svg += `<line class="grid" x1="${x}" y1="${top}" x2="${x}" y2="${height - bottom}"/><text x="${x}" y="${height - 20}" text-anchor="middle">${value}</text>`;
    }

    data.forEach((run, index) => {
        const y = top + (data.length - index - 0.5) * rowGap;
        const label = `${run.total}`;
        svg += `<text x="${left - 10}" y="${y + 4}" text-anchor="end">${escapeXml(label)}</text>`;
        let x = left;
        run.events.forEach(event => {
            const eventWidth = Math.max(event.count * scale, 1);
            const color = eventColors.get(event.entry);
            svg += `<rect class="run" x="${x}" y="${y - 3}" width="${eventWidth}" height="6" fill="${color}"><title>${escapeXml(event.entry)} — ${event.count}</title></rect>`;
            x += event.count * scale;
        });
    });

    svg += `<line class="axis" x1="${left}" y1="${height - bottom}" x2="${width - right}" y2="${height - bottom}"/><text x="${left + plotWidth / 2}" y="${height - 2}" text-anchor="middle">Event occurrences per run</text><text transform="translate(16 ${top + plotHeight / 2}) rotate(-90)" text-anchor="middle">Runs (total occurrences increase upward)</text></svg>`;
    chart.innerHTML = svg;
}

function renderLegend(eventTypes, eventColors) {
    const legend = document.getElementById('legend');
    for (const entry of eventTypes) {
        const item = document.createElement('span');
        item.className = 'legend-item';

        const swatch = document.createElement('span');
        swatch.className = 'legend-swatch';
        swatch.style.backgroundColor = eventColors.get(entry);

        const label = document.createElement('span');
        label.textContent = entry;
        item.append(swatch, label);
        legend.append(item);
    }
}
