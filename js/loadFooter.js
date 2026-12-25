/**
 * Injects the site footer into the current page (same document)
 * so height is natural and links navigate without iframe quirks.
 */
(function () {
  const host =
    document.getElementById("footer-root") ||
    document.getElementById("footer-container");

  if (!host) return;

  host.classList.add("mb-footer-host");

  function bindFooter(root) {
    root.querySelectorAll('a[target="_parent"]').forEach((a) => {
      a.removeAttribute("target");
    });

    const logo = root.querySelector(".FooterLogo img");
    if (!logo) return;

    if ("IntersectionObserver" in window) {
      const observer = new IntersectionObserver((entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            entry.target.classList.add("visible");
            observer.unobserve(entry.target);
          }
        });
      });
      observer.observe(logo);
    } else {
      logo.classList.add("visible");
    }
  }

  fetch("Footer.html")
    .then((r) => r.text())
    .then((html) => {
      const doc = new DOMParser().parseFromString(html, "text/html");
      const footer = doc.querySelector(".footerBigContainer");
      if (footer) {
        host.innerHTML = footer.outerHTML;
      } else {
        host.innerHTML = doc.body.innerHTML;
      }
      bindFooter(host);
    })
    .catch((err) => {
      console.error("Failed to load footer:", err);
      host.innerHTML =
        '<div class="footerBigContainer"><div class="FooterContainer"><p>© 2026 MindBalance</p></div></div>';
    });
})();
