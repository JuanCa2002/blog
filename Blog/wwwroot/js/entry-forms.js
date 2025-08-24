const quill = new Quill('#editor', {
    modules: {
        toolbar: [
            [{ header: [1, 2, false] }],
            ['bold', 'italic', 'underline'],
            ['code-block'],
        ],
    },
    placeholder: 'Coloque aquí la entrada...',
    theme: 'snow',
});

function loadContent(content) {
    quill.setContents(content, 'silent');
}

function btnSendClick() {
    let isValid = validForm();

    if (!isValid) {
        return;
    }

    const delta = quill.getContents();
    const deltaJson = JSON.stringify(delta.ops);

    $("#Body").val(deltaJson);
    $("#formEntry").trigger("submit");
}

function validForm() {
    let isValidForm = $("#formEntry").valid();
    let isValidBody = validBody();

    return isValidForm && isValidBody;
}

function validBody() {
    let isValid = true;
    let errorMessage = null;

    const bodyHtml = quill.getSemanticHTML();

    if (bodyHtml === '<p></p>') {
        errorMessage = "El campo cuerpo es requerido";
        isValid = false;
    }

    $("#body-error").html(errorMessage);
    return isValid;
}

quill.on('text-change', function (delta, oldDelta, source) {
    validBody();
})

function showPrevisualization(event) {
    const input = event.target;
    const imagePreview = document.getElementById("previewImage");

    if (input.files && input.files[0]) {
        const imageUrl = URL.createObjectURL(input.files[0]);
        imagePreview.src = imageUrl;
        imagePreview.style.display = "block";
    }

}

async function generateImage() {
    const title = document.getElementById("Title").value;

    if (!title) {
        alert("El titulo no puede estar vacio");
        return;
    }

    const frontImageInput = document.getElementById("FrontImage");
    frontImageInput.value = '';

    const imagePreview = document.getElementById("previewImage");
    imagePreview.style.display = 'none';

    const loading = document.getElementById("loading-image-ia");
    loading.style.display = 'block';

    const response = await fetch("/Entries/GenerateImage?title=" + encodeURIComponent(title), {
        method: 'GET'
    });

    if (!response.ok) {
        const content = await response.text();
        alert(content);
        return;
    }

    const blob = await response.blob();
    imagePreview.src = URL.createObjectURL(blob);
    imagePreview.style.display = "block";
    loading.style.display = "none";

    const base64String = await convertBlobToBase64(blob);
    document.getElementById("IAFrontImage").value = base64String;
}

async function convertBlobToBase64(blob) {
    return new Promise((resolve, reject) => {
        const reader = new FileReader();
        reader.readAsDataURL(blob);
        reader.onloadend = () => {
            const base64String = reader.result.split(",")[1];
            resolve(base64String);
        }

        reader.onerror = reject;
    })
}