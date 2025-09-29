// Lookbook Widget JavaScript
class LookbookSlider {
  constructor(element) {
    this.slider = element;
    this.wrapper = this.slider.querySelector('.lookbook-wrapper');
    this.slides = this.slider.querySelectorAll('.lookbook-slide');
    this.prevBtn = this.slider.querySelector('.lookbook-btn-prev');
    this.nextBtn = this.slider.querySelector('.lookbook-btn-next');
    this.pagination = this.slider.querySelector('.lookbook-pagination');
    this.bullets = this.slider.querySelectorAll('.pagination-bullet');

    this.currentSlide = 0;
    this.totalSlides = this.slides.length;

    // Get settings from data attributes
    this.autoplay = this.slider.dataset.autoplay === 'true';
    this.autoplayDelay = parseInt(this.slider.dataset.autoplayDelay) || 5000;
    this.showNavigation = this.slider.dataset.showNavigation === 'true';
    this.showPagination = this.slider.dataset.showPagination === 'true';
    this.transition = this.slider.dataset.transition || 'slide';

    this.autoplayTimer = null;

    this.init();
  }

  init() {
    if (this.totalSlides <= 1) return;

    this.bindEvents();

    if (this.autoplay) {
      this.startAutoplay();
    }

    // Initialize hotspot tooltips
    this.initHotspots();
  }

  bindEvents() {
    // Navigation buttons
    if (this.prevBtn) {
      this.prevBtn.addEventListener('click', () => this.prevSlide());
    }

    if (this.nextBtn) {
      this.nextBtn.addEventListener('click', () => this.nextSlide());
    }

    // Pagination bullets
    this.bullets.forEach((bullet, index) => {
      bullet.addEventListener('click', () => this.goToSlide(index));
    });

    // Pause autoplay on hover
    this.slider.addEventListener('mouseenter', () => this.pauseAutoplay());
    this.slider.addEventListener('mouseleave', () => this.resumeAutoplay());

    // Touch/swipe events for mobile
    this.initTouchEvents();
  }

  initTouchEvents() {
    let startX = 0;
    let currentX = 0;
    let isDragging = false;

    this.slider.addEventListener('touchstart', (e) => {
      startX = e.touches[0].clientX;
      isDragging = true;
      this.pauseAutoplay();
    });

    this.slider.addEventListener('touchmove', (e) => {
      if (!isDragging) return;
      currentX = e.touches[0].clientX;
    });

    this.slider.addEventListener('touchend', () => {
      if (!isDragging) return;

      const diffX = startX - currentX;
      const threshold = 50;

      if (Math.abs(diffX) > threshold) {
        if (diffX > 0) {
          this.nextSlide();
        } else {
          this.prevSlide();
        }
      }

      isDragging = false;
      this.resumeAutoplay();
    });
  }

  initHotspots() {
    const hotspots = this.slider.querySelectorAll('.lookbook-hotspot');

    hotspots.forEach(hotspot => {
      const tooltip = hotspot.querySelector('.hotspot-tooltip');

      // Position tooltip to stay within viewport
      hotspot.addEventListener('mouseenter', () => {
        this.positionTooltip(hotspot, tooltip);
      });

      // Prevent tooltip from disappearing when hovering over it
      tooltip.addEventListener('mouseenter', () => {
        hotspot.classList.add('tooltip-hover');
      });

      tooltip.addEventListener('mouseleave', () => {
        hotspot.classList.remove('tooltip-hover');
      });
    });
  }

  positionTooltip(hotspot, tooltip) {
    const hotspotRect = hotspot.getBoundingClientRect();
    const sliderRect = this.slider.getBoundingClientRect();
    const tooltipRect = tooltip.getBoundingClientRect();

    // Reset positioning
    tooltip.style.left = '50%';
    tooltip.style.right = 'auto';
    tooltip.style.transform = 'translateX(-50%)';

    // Check if tooltip goes outside viewport
    const tooltipLeft = hotspotRect.left + hotspotRect.width / 2 - tooltipRect.width / 2;
    const tooltipRight = tooltipLeft + tooltipRect.width;

    if (tooltipLeft < 0) {
      tooltip.style.left = '10px';
      tooltip.style.transform = 'none';
    } else if (tooltipRight > window.innerWidth) {
      tooltip.style.left = 'auto';
      tooltip.style.right = '10px';
      tooltip.style.transform = 'none';
    }
  }

  goToSlide(index) {
    if (index < 0 || index >= this.totalSlides || index === this.currentSlide) return;

    this.currentSlide = index;
    this.updateSlider();
    this.updatePagination();

    this.restartAutoplay();
  }

  nextSlide() {
    const next = (this.currentSlide + 1) % this.totalSlides;
    this.goToSlide(next);
  }

  prevSlide() {
    const prev = this.currentSlide === 0 ? this.totalSlides - 1 : this.currentSlide - 1;
    this.goToSlide(prev);
  }

  updateSlider() {
    if (this.transition === 'fade') {
      this.slides.forEach((slide, index) => {
        slide.style.opacity = index === this.currentSlide ? '1' : '0';
      });
    } else {
      const translateX = -this.currentSlide * 100;
      this.wrapper.style.transform = `translateX(${translateX}%)`;
    }
  }

  updatePagination() {
    this.bullets.forEach((bullet, index) => {
      bullet.classList.toggle('active', index === this.currentSlide);
    });
  }

  startAutoplay() {
    if (!this.autoplay || this.totalSlides <= 1) return;

    this.autoplayTimer = setInterval(() => {
      this.nextSlide();
    }, this.autoplayDelay);
  }

  pauseAutoplay() {
    if (this.autoplayTimer) {
      clearInterval(this.autoplayTimer);
      this.autoplayTimer = null;
    }
  }

  resumeAutoplay() {
    if (this.autoplay) {
      this.startAutoplay();
    }
  }

  restartAutoplay() {
    this.pauseAutoplay();
    this.resumeAutoplay();
  }
}

// Initialize all lookbook sliders when DOM is ready
document.addEventListener('DOMContentLoaded', function () {
  const sliders = document.querySelectorAll('.lookbook-slider');
  sliders.forEach(slider => {
    new LookbookSlider(slider);
  });
});

// Handle responsive behavior
window.addEventListener('resize', function () {
  // Reposition tooltips on window resize
  const tooltips = document.querySelectorAll('.hotspot-tooltip');
  tooltips.forEach(tooltip => {
    const hotspot = tooltip.closest('.lookbook-hotspot');
    if (hotspot && hotspot.matches(':hover')) {
      // Reposition if currently visible
      setTimeout(() => {
        const slider = hotspot.closest('.lookbook-slider');
        if (slider && slider.lookbookSlider) {
          slider.lookbookSlider.positionTooltip(hotspot, tooltip);
        }
      }, 100);
    }
  });
});