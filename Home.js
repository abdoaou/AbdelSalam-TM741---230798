// ✅ Register GSAP plugins
gsap.registerPlugin(ScrollTrigger);

// 🔹 Animate each Properties section when it scrolls into view
document.querySelectorAll(".Properties").forEach((section) => {
  const image = section.querySelector(".PropertiesImage");
  const description = section.querySelector(".PropertiesDescription");

  gsap
    .timeline({
      scrollTrigger: {
        trigger: section,
        start: "top 80%",
        end: "bottom 60%",
        toggleActions: "play none none reverse",
      },
    })
    .to(image, {
      opacity: 1,
      x: 0,
      duration: 1.2,
      ease: "power3.out",
    })
    .to(
      description,
      {
        opacity: 1,
        x: 0,
        duration: 1.2,
        ease: "power3.out",
      },
      "-=0.8"
    );
});

// 🌀 Horizontal Scrolling Animation
const slider = document.querySelector(".slider");

if (slider) {
  let tl = gsap.timeline({
    scrollTrigger: {
      trigger: slider,
      pin: true,
      scrub: 2,
      end: () => "+=" + slider.offsetWidth,
    },
  });

  tl.to(slider, { xPercent: -66 });
}

// Listen for messages from the iframe
window.addEventListener("message", (event) => {
  if (event.data === "openLoginModal") {
    if (typeof openAuthModal === 'function') {
      openAuthModal('signin');
    }
  }
});

// Remove old modal code - now using global auth modal
// The global auth modal (authModal.js) handles all authentication UI
