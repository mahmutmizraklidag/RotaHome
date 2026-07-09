$(function () {
    if ($.fn.venobox) {
        $('.venobox').venobox();
    }

    if ($.fn.meanmenu) {
        $('.mobile-menu nav').meanmenu({
            meanScreenWidth: '991',
            meanMenuContainer: '.mobile-menu'
        });
    }

    if ($.fn.owlCarousel) {
        $('.rota-hero-slides').owlCarousel({
            loop: true,
            items: 1,
            nav: false,
            dots: true,
            autoplay: true,
            autoplayTimeout: 6500,
            animateOut: 'fadeOut'
        });
    }

    if ($.fn.imagesLoaded && $.fn.isotope) {
        var $grid = $('.image_load');
        $grid.imagesLoaded(function () {
            $grid.isotope({
                itemSelector: '.grid-item',
                percentPosition: true
            });
        });

        $('.menu-filtering li').on('click', function () {
            $('.menu-filtering li').removeClass('current_menu_item');
            $(this).addClass('current_menu_item');
            $grid.isotope({ filter: $(this).attr('data-filter') });
        });
    }
});
