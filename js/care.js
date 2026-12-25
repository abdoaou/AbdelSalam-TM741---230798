const CARE_API = "http://localhost:5000/api";

function careToken() {
  return localStorage.getItem("authToken");
}

function requireCareAuth() {
  if (!careToken()) {
    if (typeof openAuthModal === "function") openAuthModal("signin");
    return false;
  }
  return true;
}

async function careFetch(path, options = {}) {
  const headers = { ...(options.headers || {}) };
  const token = careToken();
  if (token) headers.Authorization = "Bearer " + token;
  if (options.body && !(options.body instanceof FormData) && !headers["Content-Type"]) {
    headers["Content-Type"] = "application/json";
  }
  const res = await fetch(CARE_API + path, { ...options, headers });
  const data = await res.json().catch(() => ({}));
  if (!res.ok) throw new Error(data.error || data.message || "Request failed");
  return data;
}

function careUser() {
  try { return JSON.parse(localStorage.getItem("userData") || "null"); }
  catch { return null; }
}
