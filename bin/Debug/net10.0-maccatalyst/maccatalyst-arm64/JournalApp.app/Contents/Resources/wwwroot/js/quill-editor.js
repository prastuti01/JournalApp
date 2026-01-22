window.quillEditor = {
    quill: null,

    initialize: function (editorId) {
        this.quill = new Quill(`#${editorId}`, {
            theme: 'snow',
            placeholder: 'Write your thoughts here...',
            modules: {
                toolbar: [
                    [{ header: [1, 2, 3, false] }],
                    ['bold', 'italic', 'underline'],
                    [{ list: 'ordered' }, { list: 'bullet' }],
                    ['link'],
                    ['clean']
                ]
            }
        });
    },

    getHtml: function () {
        return this.quill.root.innerHTML;
    },

    setHtml: function (html) {
        this.quill.root.innerHTML = html;
    }
};
