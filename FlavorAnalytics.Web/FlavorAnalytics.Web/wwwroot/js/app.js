window.flavorAnalytics = {
    focusElement: function (elementId) {
        requestAnimationFrame(() => {
            const el = document.getElementById(elementId);
            if (el) el.focus();
        });
    },

    initImageDrop: function (slotId, dotNetRef) {
        requestAnimationFrame(() => {
            const slot = document.getElementById(slotId);
            if (!slot) return;

            slot.addEventListener('dragover', (e) => {
                e.preventDefault();
                e.stopPropagation();
                slot.classList.add('drag-over');
            });

            slot.addEventListener('dragleave', (e) => {
                e.preventDefault();
                slot.classList.remove('drag-over');
            });

            slot.addEventListener('drop', (e) => {
                e.preventDefault();
                e.stopPropagation();
                slot.classList.remove('drag-over');
                const file = e.dataTransfer?.files?.[0];
                if (!file) return;

                const reader = new FileReader();
                reader.onload = () => {
                    const base64 = reader.result.split(',')[1];
                    dotNetRef.invokeMethodAsync('ReceiveDroppedFile',
                        base64, file.name, file.type);
                };
                reader.readAsDataURL(file);
            });
        });
    }
};