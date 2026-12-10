window.loadMailTemplate = async function (
    deltaJson,
    containerId = "mail-editor-container"
) {
    let quill = null;

    for (let i = 0; i < 50; i++) {

        const container = document.querySelector(
            `#${containerId} .ql-container`
        );

        if (container && typeof Quill !== "undefined") {
            quill = Quill.find(container);

            if (quill && typeof quill.updateContents === "function") {
                break;
            }

            quill = null;
        }

        await new Promise(resolve => setTimeout(resolve, 100));
    }

    if (!quill) {
        console.error("Editör bulunamadı:", containerId);
        return false;
    }

    const delta = JSON.parse(deltaJson);

    quill.setText("", "silent");
    quill.updateContents(delta, "user");

    console.log("İçerik yüklendi:", quill.root.innerHTML);

    return true;
};
window.getTemplateDelta = function (containerId) {

    const container = document.querySelector(
        `#${containerId} .ql-container`
    );

    if (!container) {
        throw new Error("Container bulunamadı: " + containerId);
    }

    const quill = Quill.find(container);

    if (!quill) {
        throw new Error("Quill editörü bulunamadı: " + containerId);
    }

    return JSON.stringify(quill.getContents());
};
window.getMailHtml = function () {
    const container = document.querySelector(
        "#mail-editor-container .ql-container"
    );

    const quill = Quill.find(container);

    return quill.root.innerHTML;
};

window.getTemplateHtml = function (containerId) {

    const container = document.querySelector(
        `#${containerId} .ql-container`
    );

    if (!container) {
        throw new Error("Container bulunamadı: " + containerId);
    }

    const quill = Quill.find(container);

    if (!quill) {
        throw new Error("Quill editörü bulunamadı: " + containerId);
    }

    return quill.root.innerHTML;
};