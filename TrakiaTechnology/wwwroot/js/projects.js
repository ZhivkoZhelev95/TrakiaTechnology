document.addEventListener("DOMContentLoaded", function () {

    const searchInput = document.getElementById("projectSearch");
    const statusFilter = document.getElementById("statusFilter");
    const technologyFilter = document.getElementById("technologyFilter");
    const categoryFilter = document.getElementById("categoryFilter");

    const projectList = document.getElementById("projectList");
    const projects = document.querySelectorAll(".project-filter-item");

    const gridView = document.getElementById("gridView");
    const listView = document.getElementById("listView");

    const noProjects = document.getElementById("noProjects");
    const resetFilters = document.getElementById("resetFilters");

    if (!searchInput) {
        return;
    }

    function filterProjects() {

        const searchTerm = searchInput.value.trim().toLowerCase();
        const status = statusFilter.value;
        const technology = technologyFilter.value;
        const category = categoryFilter.value;

        let visibleCount = 0;

        projects.forEach(function (project) {

            const text = project.textContent.toLowerCase();
            const projectStatus = project.dataset.status;
            const technologies = project.dataset.technology.split(" ");
            const projectCategory = project.dataset.category;

            const matchesSearch =
                text.includes(searchTerm);

            const matchesStatus =
                status === "" || projectStatus === status;

            const matchesTechnology =
                technology === "" || technologies.includes(technology);

            const matchesCategory =
                category === "" || projectCategory === category;

            const isVisible =
                matchesSearch &&
                matchesStatus &&
                matchesTechnology &&
                matchesCategory;

            project.hidden = !isVisible;

            if (isVisible) {
                visibleCount++;
            }
        });

        noProjects.hidden = visibleCount !== 0;
    }

    searchInput.addEventListener("input", filterProjects);

    statusFilter.addEventListener("change", filterProjects);
    technologyFilter.addEventListener("change", filterProjects);
    categoryFilter.addEventListener("change", filterProjects);

    resetFilters.addEventListener("click", function () {

        searchInput.value = "";
        statusFilter.value = "";
        technologyFilter.value = "";
        categoryFilter.value = "";

        filterProjects();
    });

    gridView.addEventListener("click", function () {

        projectList.classList.remove("list-view");

        gridView.classList.add("active");
        listView.classList.remove("active");

        gridView.setAttribute("aria-pressed", "true");
        listView.setAttribute("aria-pressed", "false");
    });

    listView.addEventListener("click", function () {

        projectList.classList.add("list-view");

        listView.classList.add("active");
        gridView.classList.remove("active");

        listView.setAttribute("aria-pressed", "true");
        gridView.setAttribute("aria-pressed", "false");
    });

});