function downloadFileFromBase64(base64Data, fileName) {
    const link = document.createElement('a');
    link.href = 'data:application/octet-stream;base64,' + base64Data;
    link.download = fileName;
    link.click();
}