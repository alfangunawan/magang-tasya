window.initHeaderScroll = () => {
    const header = document.querySelector('.page-header');

    let isScrolled = false;

    window.addEventListener('scroll', () => {
        const scrollY = window.scrollY;

        if (!isScrolled && scrollY > 30) {
            isScrolled = true;
            header.classList.add('scrolled');
        }

        if (isScrolled && scrollY < 10) {
            isScrolled = false;
            header.classList.remove('scrolled');
        }
    });
};

window.scrollToElement = (id) => {
    const el = document.getElementById(id);
    if (el) {
        el.scrollIntoView({
            behavior: "smooth",
            block: "center"
        });
    }
};