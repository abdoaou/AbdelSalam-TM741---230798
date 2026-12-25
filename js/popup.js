/**
 * Lightweight feedback helpers (no popup overlay UI).
 * Kept for compatibility with existing showSuccess / showError calls.
 */

function showPopup() {
  /* popup UI removed */
}

function closeGlobalPopup() {
  /* no-op */
}

function showAlert() {
  /* no-op */
}

function showSuccess() {
  /* no-op */
}

function showError() {
  /* no-op */
}

function showInfo() {
  /* no-op */
}

function showWarning() {
  /* no-op */
}

window.showPopup = showPopup;
window.closeGlobalPopup = closeGlobalPopup;
window.showAlert = showAlert;
window.showSuccess = showSuccess;
window.showError = showError;
window.showInfo = showInfo;
window.showWarning = showWarning;
