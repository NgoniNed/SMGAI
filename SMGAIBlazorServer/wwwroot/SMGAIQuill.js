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
            // Assuming quillContent is a string of HTML
            quillControl.innerHTML = quillContent;
            // If you want to use Quill's API to set contents, you need to convert it to Delta:
            //quillControl.setContents(delta, 'api');
        }

    };
})();