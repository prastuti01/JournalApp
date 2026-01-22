window.quillEditor = {
    quill: null,

    initialize: function (editorId) {

        // Prevent double initialization
        if (this.quill) return;

        const editorElement = document.getElementById(editorId);
        if (!editorElement) {
            console.warn("Quill editor element not found:", editorId);
            return;
        }

        if (typeof Quill === "undefined") {
            console.error("Quill library not loaded");
            return;
        }

        this.quill = new Quill(editorElement, {
            theme: "snow",
            placeholder: "Write your thoughts here...",
            modules: {
                toolbar: [
                    [{ header: [1, 2, 3, false] }],
                    ["bold", "italic", "underline"],
                    [{ list: "ordered" }, { list: "bullet" }],
                    ["link"],
                    ["clean"]
                ]
            }
        });
    },

    getHtml: function () {
        if (!this.quill) return "";
        return this.quill.root.innerHTML;
    },

    setHtml: function (html) {
        if (!this.quill) return;
        this.quill.root.innerHTML = html || "";
    }
};
