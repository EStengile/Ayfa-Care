/* Ayfa Care - small UI helpers shared by every page. */
$(function () {
    // GridViews rendered with CssClass "js-datatable" get searching, sorting and paging.
    $("table.js-datatable").each(function () {
        if ($(this).find("thead").length) {
            new DataTable(this, { pageLength: 10, order: [], language: { search: "", searchPlaceholder: "Search..." } });
        }
    });

    // Show / hide password buttons.
    $(document).on("click", ".toggle-password", function () {
        var input = $(this).siblings("input");
        var show = input.attr("type") === "password";
        input.attr("type", show ? "text" : "password");
        $(this).find(".bi").toggleClass("bi-eye bi-eye-slash");
        $(this).attr("aria-label", show ? "Hide password" : "Show password");
    });

    // Mobile sidebar in the portals.
    $(document).on("click", ".sidebar-toggle", function () { $(".sidebar").toggleClass("open"); });
});
