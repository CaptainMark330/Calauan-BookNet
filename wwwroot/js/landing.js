// Smooth scroll for anchor links – only on the landing page
document.querySelectorAll('a[href*="#"]').forEach(anchor => {
    anchor.addEventListener('click', function(e) {
        const url = new URL(this.href, window.location.origin);
        // Check if the link points to the landing page (controller: Home, action: Index)
        if (url.pathname === '/' || url.pathname.toLowerCase().endsWith('/home/index')) {
            const hash = url.hash.substring(1);
            if (hash) {
                const target = document.getElementById(hash);
                if (target) {
                    e.preventDefault();
                    target.scrollIntoView({ behavior: 'smooth' });
                    // Update URL without page reload
                    history.pushState(null, '', '#' + hash);
                }
            }
        }
    });
});

// Navbar background change on scroll
window.addEventListener('scroll', function() {
    const nav = document.getElementById('mainNav');
    if (window.scrollY > 50) {
        nav.classList.add('scrolled');
    } else {
        nav.classList.remove('scrolled');
    }
});

// Initialize AOS (already done inline, but here for completeness)
AOS.init({
    duration: 800,
    easing: 'ease-in-out',
    once: true
});