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

