(function ($) {
	'use strict';

	// Preloader JS
	$(function () {
		$('body').addClass('loaded');
	});

})(jQuery);

if (window.jQuery) {
        $(document).ready(function () {
        // Handle open Menu
            let currentUrl = window.location.pathname;

            // Normalize the URL: if it ends with "/Index", remove it
            if (currentUrl.endsWith("/Index")) {
                currentUrl = currentUrl.replace("/Index", "");
            }
            let menuElement = $("[data-url='" + currentUrl + "']");

            if (menuElement.length > 0) {
                menuElement[0].click();
            }
        });
} else {
    console.error("jQuery is not loaded. Check your script order!");
}

function confirm_delete(event, deleteUrl) {
    event.preventDefault(); // Stop default navigation

    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {
        if (result.isConfirmed) {
            window.location.href = deleteUrl; // Redirect to delete action
            //Swal.fire({
            //    title: "Deleted!",
            //    text: "Your file has been deleted.",
            //    icon: "success"
            //});
        }
    });
}