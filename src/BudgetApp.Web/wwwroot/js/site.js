$(function () {
        const $toast = $('#toastContainer .toast');
        function showToast(error) {
            if (!$toast.length) return;
            if (error) {
                $toast.attr('role', 'alert').find('span').text(error);
                $toast.find('i').attr('class', 'bi bi-exclamation-circle-fill text-danger fs-5');
            }
            bootstrap.Toast.getOrCreateInstance($toast[0]).show();
        }

        if ($toast.find('span').text()) showToast();

        function showModal(buttonSelector, placeholder, modalSelector) {
            $(document).on('click', buttonSelector, function () {
                const url = $(this).data('url');
                $.get(url, function (data) {
                    $(placeholder).html(data);
                    $(modalSelector).modal('show');
                });
            });
        }

        function bindModalSave(options) {
            options = options || {};
            $(document).on('submit', options.modalId + ' form', function (e) {
                e.preventDefault();
                $(options.dataSaveSelector).trigger('click');
            });
            $(document).on('click', options.dataSaveSelector, function (e) {
                e.preventDefault();

                const $button = $(this);
                const $placeholder = $(options.placeholderId);
                const $modal = $(options.modalId);
                const $form = $placeholder.find('form');

                if (!$form.length) return;

                // UI: disable button and show simple spinner text
                const originalHtml = $button.html();
                $button.prop('disabled', true).html('<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Saving...');

                const formData = new FormData($form[0]);
                const method = ($form.attr('method') || 'POST').toUpperCase();
                const url = $form.attr('action') || $form.data('url');

                $.ajax({
                    url: url,
                    type: method,
                    data: formData,
                    processData: false,
                    contentType: false,
                    success: function (response, _, xhr) {
                        if (xhr.status === 204) {
                            location.reload();
                            return;
                        }

                        const $result = $(response);
                        if ($result.is('.toast')) {
                            showToast($result.find('span').text());
                        } else if ($result.is('.modal')) {
                            $modal.find('.modal-body').replaceWith($result.find('.modal-body'));
                            showToast('Check the highlighted fields and try again.');
                        } else {
                            showToast('Unable to confirm the save. Refresh the page.');
                        }
                    },
                    error: function () {
                        showToast('Unable to save. Please try again.');
                    },
                    complete: function () {
                        // restore button state
                        $button.prop('disabled', false).html(originalHtml);
                    }
                });
            });
        }


// Transactions
        showModal('button[data-toggle="transaction-detail-modal"]',
            '#detailTransactionModalPlaceholder', '#transactionDetailModal');

        showModal('button[data-toggle="create-transaction-modal"]',
            '#createTransactionModalPlaceholder', '#createTransactionModal');

        bindModalSave({
            placeholderId: '#createTransactionModalPlaceholder',
            dataSaveSelector: '[data-save="create-transaction-modal"]',
            modalId: '#createTransactionModal',
        });

        showModal('button[data-toggle="edit-transaction-modal"]', '#editTransactionModalPlaceholder', '#editTransactionModal')

        bindModalSave({
            placeholderId: '#editTransactionModalPlaceholder',
            dataSaveSelector: '[data-save="edit-transaction-modal"]',
            modalId: '#editTransactionModal',
        });

        showModal('button[data-toggle="delete-transaction-modal"]', '#deleteTransactionModalPlaceholder', '#deleteModal');

// Categories
        showModal('button[data-toggle="create-category-modal"]',
            '#createCategoryModalPlaceholder', '#createCategoryModal');

        bindModalSave({
            placeholderId: '#createCategoryModalPlaceholder',
            dataSaveSelector: '[data-save="create-category-modal"]',
            modalId: '#createCategoryModal',
        });

        showModal('button[data-toggle="edit-category-modal"]', '#editCategoryModalPlaceholder', '#editCategoryModal')

        bindModalSave({
            placeholderId: '#editCategoryModalPlaceholder',
            dataSaveSelector: '[data-save="edit-category-modal"]',
            modalId: '#editCategoryModal',
        });

        showModal('button[data-toggle="delete-category-modal"]', '#deleteCategoryModalPlaceholder', '#deleteCategoryModal');

    }
)