window.loadMailTemplate = function (deltaJson) {

    const container = document.querySelector(
        "#mail-editor-container .ql-container"
    );

    if (!container) {
        throw new Error("Sol editör bulunamadı.");
    }

    const quill = Quill.find(container);

    const delta = JSON.parse(deltaJson);

    quill.setText("", "silent");

    quill.updateContents(delta, "user");

    console.log(quill.root.innerHTML);


};

window.getTemplateHtml = function () {

    const container = document.querySelector(
        "#template-editor-container .ql-container"
    );

    const quill = Quill.find(container);

    return quill.root.innerHTML;
};