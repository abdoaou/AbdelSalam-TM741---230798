/**
 * Injects the glass header into the current page (same document)
 * so backdrop-filter can blur the page content behind it.
 */
(function () {
  const host =
    document.getElementById("header-root") ||
    document.getElementById("header-container");

  if (!host) return;

  host.classList.add("mb-header-host");

  function openSignIn(e) {
    if (e) e.preventDefault();
    if (typeof window.openAuthModal === "function") {
      window.openAuthModal("signin");
    } else {
      console.error("openAuthModal missing — is js/authModal.js loaded?");
      window.location.href = "Home.html";
    }
  }

  function bindHeader(root) {
    const menuToggle = root.querySelector("#menu-toggle");
    const navLinks = root.querySelector("#nav-links");

    if (menuToggle && navLinks) {
      menuToggle.addEventListener("click", () => {
        navLinks.classList.toggle("active");
      });
    }

    const loginLink = root.querySelector("#openLogin");
    if (loginLink) {
      loginLink.addEventListener("click", openSignIn);
    }

    root.querySelectorAll('a[target="_parent"]').forEach((a) => {
      a.removeAttribute("target");
    });

    if (typeof window.updateHeaderAuthState === "function") {
      window.updateHeaderAuthState();
    } else {
      const token = localStorage.getItem("authToken");
      const signedIn = !!(token && token.trim().length > 0);
      document.body.classList.toggle("is-signed-in", signedIn);
      host.classList.toggle("is-signed-in", signedIn);
      const header = root.querySelector(".site-header");
      if (header) header.classList.toggle("is-signed-in", signedIn);
    }
  }

  if (!window.portalHome) {
    const s = document.createElement("script");
    s.src = "js/portal.js";
    document.head.appendChild(s);
  }

  fetch("Header.html")
    .then((r) => r.text())
    .then((html) => {
      const doc = new DOMParser().parseFromString(html, "text/html");
      const header = doc.querySelector(".site-header");
      if (header) {
        host.innerHTML = header.outerHTML;
      } else {
        host.innerHTML = doc.body.innerHTML;
      }
      bindHeader(host);
      if (typeof window.updateHeaderAuthState === "function") {
        window.updateHeaderAuthState();
      }
      if (typeof window.applyRoleChrome === "function") {
        window.applyRoleChrome();
      }
      const user = (function () {
        try { return JSON.parse(localStorage.getItem("userData") || "null"); }
        catch { return null; }
      })();
      const token = localStorage.getItem("authToken");
      host.classList.remove("role-client", "role-therapist", "role-admin");
      document.body.classList.remove("role-client", "role-therapist", "role-admin");
      if (token && user) {
        const roleClass = user.userType === "Therapist" ? "role-therapist" : user.userType === "Content Helper" ? "role-admin" : "role-client";
        host.classList.add(roleClass);
        document.body.classList.add(roleClass);
        const logo = host.querySelector(".logo-header");
        if (logo && typeof window.portalHome === "function") logo.setAttribute("href", window.portalHome(user));
      }
    })
    .catch((err) => {
      console.error("Failed to load glass header:", err);
      host.innerHTML =
        '<header class="site-header"><div class="liquidGlass-header"><div class="liquidGlass-content"><a class="logo-header" href="Home.html">MindBalance</a><div class="header-actions"><a href="#" id="openLogin" class="auth-link">Sign In</a></div></div></div></header>';
      bindHeader(host);
    });
})();
