document.querySelectorAll("[data-preview-input]").forEach((input) => {
  input.addEventListener("change", (event) => {
    const targetSelector = input.getAttribute("data-preview-target");
    if (!targetSelector) {
      return;
    }

    const preview = document.querySelector(targetSelector);
    const file = event.target.files?.[0];
    if (!preview || !file) {
      return;
    }

    const reader = new FileReader();
    reader.onload = () => {
      preview.src = reader.result;
      preview.classList.remove("is-hidden");
    };

    reader.readAsDataURL(file);
  });
});
