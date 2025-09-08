(function () {
    window.QuillFunctions = {
        createQuill: function (quillElement) {
            var options = {
                debug: 'info',
                modules: {
                    toolbar: '#toolbar'
                },
                placeholder: 'Compose an epic....',
                readOnly: false,
                theme: 'snow'
            };
            new Quill(quillElement, options);
        },
        getQuillContent: function (quillControl, quillContent) {
            content = JSON.parse(quillContent);
            return quillControl.__quill.setContents(content, 'api');
        },
        getQuillText: function (quillControl) {
            return JSON.stringify(quillControl.getContents());
        },
        getQuillHTML: function (quillControl) {
            return quillControl.innerHTML;
        },
        loadQuillContent: function (quillControl, quillContent) {
            quillControl.innerHTML = quillContent;
        }

    };
})();