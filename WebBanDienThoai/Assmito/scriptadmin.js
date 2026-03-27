// Add active class to navigation
document.querySelectorAll(".nav-link").forEach((link) => {
  link.addEventListener("click", function (e) {
    if (window.matchMedia("(max-width: 768px)").matches) {
      document.body.classList.remove("admin-sidebar-open");
    }

    // Remove active class from all links
    document
      .querySelectorAll(".nav-link")
      .forEach((l) => l.classList.remove("active"));

    // Add active class to clicked link
    this.classList.add("active");
  });
});

// Set active link by current URL
(() => {
  const currentPath = window.location.pathname.toLowerCase();
  document.querySelectorAll(".nav-link").forEach((link) => {
    const href = (link.getAttribute("href") || "").toLowerCase();
    if (href && currentPath.includes(href.replace(window.location.origin.toLowerCase(), ""))) {
      link.classList.add("active");
    }
  });
})();

// Sidebar collapse toggle
(() => {
  var toggleBtn = document.getElementById("adminSidebarToggle");
  var backdrop = document.getElementById("adminSidebarBackdrop");
  if (!toggleBtn) return;

  var body = document.body;
  var storageKey = "admin.sidebar.collapsed";
  var mobileQuery = window.matchMedia("(max-width: 768px)");

  if (!mobileQuery.matches && localStorage.getItem(storageKey) === "1") {
    body.classList.add("admin-collapsed");
  }

  toggleBtn.addEventListener("click", function () {
    if (mobileQuery.matches) {
      body.classList.toggle("admin-sidebar-open");
      return;
    }

    body.classList.toggle("admin-collapsed");
    localStorage.setItem(storageKey, body.classList.contains("admin-collapsed") ? "1" : "0");
  });

  if (backdrop) {
    backdrop.addEventListener("click", function () {
      body.classList.remove("admin-sidebar-open");
    });
  }

  window.addEventListener("resize", function () {
    if (!mobileQuery.matches) {
      body.classList.remove("admin-sidebar-open");
    }
  });
})();

// Add click animation to buttons
document.querySelectorAll(".btn").forEach((button) => {
  button.addEventListener("click", function () {
    this.style.transform = "scale(0.95)";
    setTimeout(() => {
      this.style.transform = "";
    }, 150);
  });
});

// Add hover effect to table rows
document.querySelectorAll(".table tr").forEach((row) => {
  row.addEventListener("mouseenter", function () {
    this.style.transform = "scale(1.02)";
    this.style.transition = "all 0.2s ease";
  });

  row.addEventListener("mouseleave", function () {
    this.style.transform = "scale(1)";
  });
});

// Simulate real-time updates
// (disabled) avoid changing real business data in UI automatically

window.setupAdminList = function (options) {
  var searchInput = document.querySelector(options.searchInputSelector);
  var table = document.querySelector(options.tableSelector);
  var rowSelector = options.rowSelector;
  var rows = table ? Array.prototype.slice.call(table.querySelectorAll(rowSelector)) : [];
  var originalRows = rows.slice();
  var tableBody = table ? table.querySelector("tbody") : null;
  var pager = document.querySelector(options.paginationSelector);
  var emptyMessage = document.querySelector(options.emptyMessageSelector);
  var statusFilter = options.statusFilterSelector
    ? document.querySelector(options.statusFilterSelector)
    : null;
  var sortFilter = options.sortSelector
    ? document.querySelector(options.sortSelector)
    : null;
  var pageSizeFilter = options.pageSizeSelector
    ? document.querySelector(options.pageSizeSelector)
    : null;
  var resetButton = options.resetButtonSelector
    ? document.querySelector(options.resetButtonSelector)
    : null;

  if (!table || rows.length === 0) {
    return;
  }

  function normalizePageSize(value) {
    var size = parseInt(value || "10", 10);
    return isNaN(size) || size < 1 ? 10 : size;
  }

  function parseRowId(row) {
    var raw = row.getAttribute("data-id") || "";
    var num = parseInt(raw, 10);
    return isNaN(num) ? raw : num;
  }

  var pageSize = pageSizeFilter ? normalizePageSize(pageSizeFilter.value) : 10;
  var currentPage = 1;
  var filteredRows = rows.slice();

  function renderPagination() {
    var totalPages = Math.max(1, Math.ceil(filteredRows.length / pageSize));
    if (currentPage > totalPages) currentPage = totalPages;

    rows.forEach(function (r) {
      r.style.display = "none";
    });

    var start = (currentPage - 1) * pageSize;
    var end = start + pageSize;
    for (var i = start; i < end && i < filteredRows.length; i++) {
      filteredRows[i].style.display = "";
    }

    if (!pager) return;

    pager.innerHTML = "";

    if (filteredRows.length === 0) {
      if (emptyMessage) emptyMessage.style.display = "block";
      return;
    }

    if (emptyMessage) emptyMessage.style.display = "none";

    var prev = document.createElement("button");
    prev.className = "btn btn-outline-secondary btn-sm";
    prev.type = "button";
    prev.innerHTML = "&laquo;";
    prev.disabled = currentPage === 1;
    prev.onclick = function () {
      if (currentPage > 1) {
        currentPage--;
        renderPagination();
      }
    };
    pager.appendChild(prev);

    var info = document.createElement("span");
    info.className = "admin-page-info";
    info.textContent = "Trang " + currentPage + "/" + totalPages;
    pager.appendChild(info);

    var next = document.createElement("button");
    next.className = "btn btn-outline-secondary btn-sm";
    next.type = "button";
    next.innerHTML = "&raquo;";
    next.disabled = currentPage === totalPages;
    next.onclick = function () {
      if (currentPage < totalPages) {
        currentPage++;
        renderPagination();
      }
    };
    pager.appendChild(next);

    // Basic pager only: previous + page info + next
  }

  function applyFilter() {
    var keyword = searchInput ? (searchInput.value || "").toLowerCase() : "";
    var statusValue = statusFilter ? statusFilter.value : "";

    filteredRows = rows.filter(function (row) {
      var text = (row.innerText || row.textContent || "").toLowerCase();
      var rowStatus = row.getAttribute("data-status") || "";
      var matchKeyword = text.indexOf(keyword) > -1;
      var matchStatus = !statusValue || rowStatus === statusValue;
      return matchKeyword && matchStatus;
    });

    currentPage = 1;
    renderPagination();
  }

  function applySort() {
    if (!sortFilter) return;
    var mode = sortFilter.value;

    rows.sort(function (a, b) {
      if (mode === "id-asc") {
        var aId = parseRowId(a);
        var bId = parseRowId(b);
        return aId > bId ? 1 : aId < bId ? -1 : 0;
      }
      if (mode === "id-desc") {
        var aIdDesc = parseRowId(a);
        var bIdDesc = parseRowId(b);
        return aIdDesc > bIdDesc ? -1 : aIdDesc < bIdDesc ? 1 : 0;
      }
      if (mode === "name-asc") {
        return (a.getAttribute("data-name") || "").localeCompare(b.getAttribute("data-name") || "");
      }
      if (mode === "name-desc") {
        return (b.getAttribute("data-name") || "").localeCompare(a.getAttribute("data-name") || "");
      }
      return 0;
    });

    var host = tableBody || table;
    rows.forEach(function (row) {
      host.appendChild(row);
    });

    currentPage = 1;
    applyFilter();
  }

  function resetFilters() {
    if (searchInput) searchInput.value = "";
    if (statusFilter) statusFilter.value = "";
    if (sortFilter) sortFilter.value = "";
    if (pageSizeFilter) {
      pageSizeFilter.value = "10";
      pageSize = 10;
    }

    rows = originalRows.slice();

    var host = tableBody || table;
    rows.forEach(function (row) {
      host.appendChild(row);
    });

    currentPage = 1;
    applyFilter();
  }

  if (searchInput) searchInput.addEventListener("input", applyFilter);
  if (statusFilter) statusFilter.addEventListener("change", applyFilter);
  if (sortFilter) sortFilter.addEventListener("change", applySort);
  if (pageSizeFilter) {
    pageSizeFilter.addEventListener("change", function () {
      pageSize = normalizePageSize(pageSizeFilter.value);
      currentPage = 1;
      renderPagination();
    });
  }
  if (resetButton) resetButton.addEventListener("click", resetFilters);

  applyFilter();
};
