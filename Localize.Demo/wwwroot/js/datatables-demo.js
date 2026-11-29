let jqueryScript;
let dataTablesScript;
let dataTablesStyle;

function loadStyle(href) {
    if (dataTablesStyle) {
        return dataTablesStyle;
    }

    dataTablesStyle = new Promise((resolve, reject) => {
        const link = document.createElement("link");
        link.rel = "stylesheet";
        link.href = href;
        link.onload = () => resolve();
        link.onerror = () => reject(new Error("DataTables style did not load."));
        document.head.appendChild(link);
    });

    return dataTablesStyle;
}

function loadScript(src, slot) {
    if (slot.current) {
        return slot.current;
    }

    slot.current = new Promise((resolve, reject) => {
        const script = document.createElement("script");
        script.src = src;
        script.onload = () => resolve();
        script.onerror = () => reject(new Error("DataTables did not load."));
        document.head.appendChild(script);
    });

    return slot.current;
}

const jquerySlot = {};
const dataTablesSlot = {};

export async function start(hostId, languageUrl) {
    await loadStyle("lib/datatables/media/css/jquery.dataTables.min.css");
    await loadScript("lib/jquery/dist/jquery.min.js", jquerySlot);
    await loadScript("lib/datatables/media/js/jquery.dataTables.min.js", dataTablesSlot);

    const host = document.getElementById(hostId);
    if (!host || !window.jQuery?.fn?.dataTable) {
        return;
    }

    const existing = window.jQuery.fn.dataTable.isDataTable("#datatables-demo");
    if (existing) {
        window.jQuery("#datatables-demo").DataTable().destroy();
    }

    host.innerHTML = `
        <table id="datatables-demo" class="display" style="width:100%">
            <thead>
                <tr><th>Product</th><th>Region</th><th>Stock</th></tr>
            </thead>
            <tbody>
                <tr><td>Notebook</td><td>Adelaide</td><td>18</td></tr>
                <tr><td>Pencil</td><td>Lyon</td><td>240</td></tr>
                <tr><td>Folder</td><td>Hamburg</td><td>64</td></tr>
                <tr><td>Ruler</td><td>Hanoi</td><td>41</td></tr>
                <tr><td>Stamp</td><td>Rome</td><td>12</td></tr>
                <tr><td>Envelope</td><td>Tunis</td><td>90</td></tr>
            </tbody>
        </table>`;

    const options = { pageLength: 4, lengthMenu: [4, 10, 25] };
    if (languageUrl) {
        options.language = { url: languageUrl };
    }

    window.jQuery("#datatables-demo").DataTable(options);
}

export function stop() {
    const table = window.jQuery?.fn?.dataTable;
    if (table && table.isDataTable("#datatables-demo")) {
        window.jQuery("#datatables-demo").DataTable().destroy();
    }
}
