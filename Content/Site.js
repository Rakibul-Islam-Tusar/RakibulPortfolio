//// Experience tab switching
//function switchExp(index) {
//    document.querySelectorAll('.exp-tab').forEach(function (t, i) {
//        t.classList.toggle('active', i === index);
//    });
//    document.querySelectorAll('.exp-detail').forEach(function (d, i) {
//        d.classList.toggle('active', i === index);
//    });
//}

//// Experience tab switching
function switchExp(index) {
    document.querySelectorAll('.exp-tab').forEach(function (t, i) {
        t.classList.toggle('active', i === index);
    });
    document.querySelectorAll('.exp-detail').forEach(function (d, i) {
        d.classList.toggle('active', i === index);
    });
}

// Project modal
function openModal(index) {
    var p = projects[index];

    document.getElementById('modalIcon').textContent = p.Icon;
    document.getElementById('modalTitle').textContent = p.Title;
    document.getElementById('modalDesc').textContent = p.LongDescription || p.Description;
    document.getElementById('modalHeader').style.setProperty('--card-color', p.Color);

    document.getElementById('modalMeta').innerHTML =
        '<span class="proj-client">' + p.Client + '</span>' +
        '&nbsp;<span class="proj-client-tag">' + p.ClientTag + '</span>';

    var featuresHtml = '';
    p.Features.forEach(function (f) {
        featuresHtml += '<li><span class="feature-dot" style="background:' + p.Color + '"></span>' + f + '</li>';
    });
    document.getElementById('modalFeatures').innerHTML = featuresHtml;

    var techHtml = '';
    p.Tech.forEach(function (t) {
        techHtml += '<span class="tech-pill">' + t + '</span>';
    });
    document.getElementById('modalTech').innerHTML = techHtml;

    document.getElementById('modalOverlay').classList.add('open');
    document.body.style.overflow = 'hidden';
}

function closeModal() {
    document.getElementById('modalOverlay').classList.remove('open');
    document.body.style.overflow = '';
}

// Close modal with Escape key
document.addEventListener('keydown', function (e) {
    if (e.key === 'Escape') closeModal();
});