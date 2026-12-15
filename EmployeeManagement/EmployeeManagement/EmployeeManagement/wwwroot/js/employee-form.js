// Employee Create/Edit form behaviour (jQuery):
//   1. Pincode -> City -> State -> Country lookup
//   2. Add / Remove past experience rows
//   3. Photo preview + client-side checks
// The server validates everything again; this script only makes the form friendlier.

$(function () {
    var $form = $('#employee-form');

    // ------------------------------------------------------------------ 1. Location

    var $pincode = $('#Pincode');
    var $city = $('#CityId');
    var $state = $('#StateName');
    var $country = $('#CountryName');
    var $pincodeMessage = $('#pincode-message');

    function showPincodeMessage(text, cssClass) {
        $pincodeMessage.text(text).attr('class', 'small mt-1 ' + (cssClass || ''));
    }

    // Requirement: changing the pincode must clear the old city/state/country.
    function clearLocation(placeholder) {
        $city.empty().append($('<option>', { value: '', text: placeholder }));
        $state.val('');
        $country.val('');
    }

    function fillStateAndCountry() {
        var $selected = $city.find('option:selected');
        $state.val($selected.data('state') || '');
        $country.val($selected.data('country') || '');
    }

    function lookupPincode(code) {
        showPincodeMessage('Searching...', 'text-muted');

        $.getJSON($pincode.data('lookup-url'), { pincode: code })
            .done(function (cities) {
                // User may have typed something else while we waited.
                if ($pincode.val().trim() !== code) {
                    return;
                }

                if (cities.length === 0) {
                    clearLocation('-- No city found --');
                    showPincodeMessage('No location found for this pincode.', 'text-danger');
                    return;
                }

                clearLocation('-- Select City --');
                $.each(cities, function (i, c) {
                    $city.append($('<option>', {
                        value: c.cityId,
                        text: c.cityName,
                        'data-state': c.stateName,
                        'data-country': c.countryName
                    }));
                });

                if (cities.length === 1) {
                    $city.val(cities[0].cityId);          // only one city: select it automatically
                    fillStateAndCountry();
                    showPincodeMessage('Location found.', 'text-success');
                } else {
                    showPincodeMessage(cities.length + ' cities found for this pincode. Please select one.', 'text-primary');
                }
                $city.valid();
            })
            .fail(function () {
                clearLocation('-- Enter pincode first --');
                showPincodeMessage('Could not load location. Please try again.', 'text-danger');
            });
    }

    $pincode.on('input', function () {
        // Allow digits only.
        var code = $(this).val().replace(/\D/g, '').substring(0, 6);
        $(this).val(code);

        clearLocation('-- Enter pincode first --');
        showPincodeMessage('');

        if (code.length === 6) {
            lookupPincode(code);
        }
    });

    $city.on('change', fillStateAndCountry);

    // ------------------------------------------------------------------ 2. Experience rows

    var $list = $('#experience-list');
    var template = $('#experience-template').html();

    // After adding/removing rows, tell jQuery Unobtrusive Validation to read the new fields.
    function refreshValidation() {
        $form.removeData('validator').removeData('unobtrusiveValidation');
        $.validator.unobtrusive.parse($form);
    }

    // MVC binds Experiences[0], Experiences[1], ... and stops at the first missing number,
    // so after a Remove we renumber all rows to keep the indexes 0..n-1 without gaps.
    function renumberRows() {
        $list.find('.experience-row').each(function (index) {
            $(this).find('.experience-title').text('Experience ' + (index + 1));
            $(this).find('[name]').each(function () {
                this.name = this.name.replace(/Experiences\[\d+\]/, 'Experiences[' + index + ']');
            });
            $(this).find('[id]').each(function () {
                this.id = this.id.replace(/Experiences_\d+__/, 'Experiences_' + index + '__');
            });
            $(this).find('label[for]').each(function () {
                $(this).attr('for', $(this).attr('for').replace(/Experiences_\d+__/, 'Experiences_' + index + '__'));
            });
            $(this).find('[data-valmsg-for]').each(function () {
                $(this).attr('data-valmsg-for',
                    $(this).attr('data-valmsg-for').replace(/Experiences\[\d+\]/, 'Experiences[' + index + ']'));
            });
        });

        $('#no-experience').toggleClass('d-none', $list.find('.experience-row').length > 0);
        refreshValidation();
    }

    $('#add-experience').on('click', function () {
        var index = $list.find('.experience-row').length;
        var html = template.replace(/__index__/g, index);
        $list.append(html);
        renumberRows();
        $list.find('.experience-row').last().find('input:visible').first().trigger('focus');
    });

    $list.on('click', '.remove-experience', function () {
        $(this).closest('.experience-row').remove();
        renumberRows();
    });

    // Client-side date rules (same rules as ExperienceViewModel.Validate on the server).
    var today = new Date().toISOString().substring(0, 10);   // yyyy-MM-dd, compares as text

    $.validator.addMethod('notFuture', function (value) {
        return !value || value <= today;
    }, 'Date cannot be in the future.');

    $.validator.addMethod('endAfterStart', function (value, element) {
        var start = $(element).closest('.experience-row').find('.exp-start').val();
        return !value || !start || value >= start;
    }, 'End Date must be on or after Start Date.');

    $.validator.addClassRules('exp-start', { notFuture: true });
    $.validator.addClassRules('exp-end', { notFuture: true, endAfterStart: true });

    // Re-check End Date as soon as Start Date changes.
    $list.on('change', '.exp-start', function () {
        var $end = $(this).closest('.experience-row').find('.exp-end');
        if ($end.val()) {
            $end.valid();
        }
    });

    renumberRows(); // sets the "Experience 1, 2..." titles for rows rendered by the server

    // ------------------------------------------------------------------ 3. Photo

    var $photo = $('#Photo');
    var $preview = $('#photo-preview');
    var originalPreview = $preview.attr('src');
    var maxBytes = 2 * 1024 * 1024;
    var allowed = ['jpg', 'jpeg', 'png'];

    $photo.on('change', function () {
        var file = this.files[0];
        $('#photo-message').text('');

        if (!file) {
            $preview.attr('src', originalPreview);
            return;
        }

        var extension = file.name.split('.').pop().toLowerCase();
        var error = null;
        if (allowed.indexOf(extension) === -1) {
            error = 'Only JPG, JPEG and PNG files are allowed.';
        } else if (file.size > maxBytes) {
            error = 'Photo must be 2 MB or smaller.';
        }

        if (error) {
            $('#photo-message').text(error);
            $(this).val('');                       // clear the invalid file
            $preview.attr('src', originalPreview);
            return;
        }

        // Show the chosen image before it is uploaded.
        $preview.attr('src', URL.createObjectURL(file));
    });
});
