function mbUser() {
  try { return JSON.parse(localStorage.getItem("userData") || "null"); }
  catch { return null; }
}

function mbToken() {
  return localStorage.getItem("authToken");
}

function portalHome(user) {
  user = user || mbUser();
  if (!mbToken() || !user) return "Home.html";
  const type = user.userType || user.UserType;
  const status = String(user.approvalStatus || user.ApprovalStatus || "").toLowerCase();
  if (type === "Content Helper") return "admin.html";
  if (type === "Therapist") return status === "approved" ? "therapist.html" : "waiting-room.html";
  return "client.html";
}

function applyRoleChrome() {
  const user = mbUser();
  const signedIn = !!(mbToken() && user);
  document.body.classList.toggle("role-client", signedIn && (user.userType === "Patient"));
  document.body.classList.toggle("role-therapist", signedIn && user.userType === "Therapist");
  document.body.classList.toggle("role-admin", signedIn && user.userType === "Content Helper");
  const logo = document.querySelector(".logo-header");
  if (logo) logo.setAttribute("href", signedIn ? portalHome(user) : "Home.html");
}

function requireRole(roles) {
  const user = mbUser();
  if (!mbToken() || !user) {
    location.href = "Home.html";
    return false;
  }
  const type = user.userType || user.UserType;
  if (type === "Therapist" && String(user.approvalStatus || "").toLowerCase() !== "approved") {
    location.href = "waiting-room.html";
    return false;
  }
  if (!roles.includes(type)) {
    location.href = portalHome(user);
    return false;
  }
  applyRoleChrome();
  return true;
}

window.mbUser = mbUser;
window.portalHome = portalHome;
window.requireRole = requireRole;
window.applyRoleChrome = applyRoleChrome;

document.addEventListener("mb-auth-changed", applyRoleChrome);
