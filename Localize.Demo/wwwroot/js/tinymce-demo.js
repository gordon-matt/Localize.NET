let tinymceScript;

function loadTinyMce() {
    if (window.tinymce) {
        return Promise.resolve();
    }

    tinymceScript ??= new Promise((resolve, reject) => {
        const script = document.createElement("script");
        script.src = "lib/tinymce/tinymce.min.js";
        script.onload = () => resolve();
        script.onerror = () => reject(new Error("TinyMCE did not load."));
        document.head.appendChild(script);
    });

    return tinymceScript;
}

export async function start(hostId, language, languageUrl) {
    await loadTinyMce();
    const host = document.getElementById(hostId);
    if (!host) {
        return;
    }

    const current = window.tinymce.get("tinymce-demo");
    if (current) {
        current.remove();
    }

    host.innerHTML = '<textarea id="tinymce-demo"></textarea>';
    const options = {
        selector: "#tinymce-demo",
        license_key: "gpl",
        height: 420,
        menubar: true,
        promotion: false,
        plugins: "lists link table code wordcount",
        toolbar: "undo redo | styles | bold italic | bullist numlist | link table | code",
    };

    if (language) {
        options.language = language;
        options.language_url = languageUrl;
    }

    await window.tinymce.init(options);
}

export function stop() {
    const current = window.tinymce?.get("tinymce-demo");
    if (current) {
        current.remove();
    }
}
