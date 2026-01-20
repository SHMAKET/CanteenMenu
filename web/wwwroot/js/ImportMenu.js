const dropZone = document.getElementById("dropZone");
const fileInput = document.getElementById("excelFile");
const fileName = document.getElementById("fileName");

dropZone.addEventListener("click", () => fileInput.click());

dropZone.addEventListener("dragover", e => {
    e.preventDefault();
    dropZone.classList.add("dropZone-shadow");
});

dropZone.addEventListener("dragleave", () => {
    dropZone.classList.remove("dropZone-shadow");
});

dropZone.addEventListener("drop", e => {
    e.preventDefault();
    dropZone.classList.remove("dropZone-shadow");

    const file = e.dataTransfer.files[0];
    if (file) {
        fileInput.files = e.dataTransfer.files;
        fileName.textContent = `Файл: ${file.name}`;
    }
});

fileInput.addEventListener("change", () => {
    if (fileInput.files.length) {
        fileName.textContent = `Файл: ${fileInput.files[0].name}`;
    }
});