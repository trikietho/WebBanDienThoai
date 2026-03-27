function closeNotification(id) {
  document.getElementById(id).style.display = "none";
}

// Tự động ẩn thông báo sau 5 giây
$(document).ready(function () {
  setTimeout(function () {
    $(".notification").fadeOut();
  }, 5000);

  $("#navToggle").on("click", function () {
    $("#customerNavMenu").toggleClass("is-open");
  });
});


// Itm kiem
