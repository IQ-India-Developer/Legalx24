function switchTab(tabName) {

    document.querySelectorAll('.footer-pane')
        .forEach(function (x) {
            x.classList.remove('active');
        });

    document.querySelectorAll('.footer-tabs button')
        .forEach(function (x) {
            x.classList.remove('active');
        });

    document.getElementById('content-' + tabName)
        .classList.add('active');

    document.getElementById('tab-' + tabName)
        .classList.add('active');

    return false;
}


function switchTab(tabName) {
    document.querySelectorAll('.footer-pane').forEach(function (x) {
        x.classList.remove('active');
    });

    document.querySelectorAll('.footer-tabs button').forEach(function (x) {
        x.classList.remove('active');
    });

    var content = document.getElementById('content-' + tabName);
    var tab = document.getElementById('tab-' + tabName);

    if (content && tab) {
        content.classList.add('active');
        tab.classList.add('active');
    }

    return false;
}

// Mobile mega menu
document.addEventListener('DOMContentLoaded', function () {

    document.querySelectorAll(
        '.navbar-nav .group > .menu-parent-link'
    ).forEach(function (menuLink) {

        menuLink.addEventListener('click', function (e) {

            if (window.innerWidth <= 991) {
                e.preventDefault();

                var currentGroup = this.closest('.group');

                document.querySelectorAll(
                    '.navbar-nav .group.menu-open'
                ).forEach(function (group) {

                    if (group !== currentGroup) {
                        group.classList.remove('menu-open');
                    }
                });

                currentGroup.classList.toggle('menu-open');
            }
        });
    });

});