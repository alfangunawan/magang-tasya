window.downloadReceiptImage = async (elementId, fileName) => {

    const element = document.getElementById(elementId);

    if (!element) {
        console.error("Element not found:", elementId);
        return;
    }

    const canvas = await html2canvas(element, {
        scale: 2,
        useCORS: true,
        backgroundColor: "#ffffff",

        ignoreElements: (element) => {
            return element.classList?.contains("receipt-ignore");
        }
    });

    const image = canvas.toDataURL("image/png");

    const link = document.createElement("a");

    link.href = image;
    link.download = fileName;

    document.body.appendChild(link);

    link.click();

    document.body.removeChild(link);
};