window.cookieHelper = {
    setToken: async function (token) {
        await fetch("/auth/remember-me", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({ AccessToken: token })
        });
    }
};

window.downloadFileFromBytes = (fileName, contentType, base64Data) => {
    const link = document.createElement("a");
    link.download = fileName;
    link.href = `data:${contentType};base64,${base64Data}`;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};