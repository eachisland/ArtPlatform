// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

for (const image of document.querySelectorAll("img[data-artwork-image]")) {
    function showArtworkFallback() {
        const fallback = document.createElement("div");
        fallback.className = "artwork-unavailable";
        fallback.textContent = "Artwork image unavailable";
        image.replaceWith(fallback);
    }

    image.addEventListener("error", showArtworkFallback, { once: true });

    if (!image.getAttribute("src") || (image.complete && image.naturalWidth === 0)) {
        showArtworkFallback();
    }
}
