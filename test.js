// Open and close modals
const loginModal = document.getElementById("loginModal");
const registerModal = document.getElementById("registerModal");

// Open buttons
document.getElementById("openLogin").onclick = () => {
  loginModal.classList.add("show");
};
document.getElementById("openRegisterFromLogin").onclick = () => {
  loginModal.classList.remove("show");
  registerModal.classList.add("show");
};
document.getElementById("openLoginFromRegister").onclick = () => {
  registerModal.classList.remove("show");
  loginModal.classList.add("show");
};

// Close buttons
document.querySelectorAll(".close-btn").forEach((btn) => {
  btn.onclick = () => {
    document.getElementById(btn.dataset.close).classList.remove("show");
  };
});

// Close when clicking outside
window.onclick = (e) => {
  if (e.target === loginModal) loginModal.classList.remove("show");
  if (e.target === registerModal) registerModal.classList.remove("show");
};
