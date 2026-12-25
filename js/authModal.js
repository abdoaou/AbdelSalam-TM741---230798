/**
 * Global Authentication Modal
 * 
 * Purpose: Provides authentication UI that works on all pages
 * 
 * Features:
 * - Global state management
 * - Works independently of current route
 * - Handles both Sign In and Register modes
 * - Loading states and error handling
 * - Clean close without breaking navigation
 */

// ============================================
// Configuration
// ============================================

const AUTH_API_BASE = 'http://localhost:5000/api';

// ============================================
// State Management
// ============================================

let authState = {
  isAuthenticated: false,
  user: null,
  token: null
};

// Initialize state from localStorage
function loadAuthState() {
  try {
    const token = localStorage.getItem('authToken');
    const userData = localStorage.getItem('userData');
    
    if (token && userData) {
      // Validate token is not empty
      if (token.trim().length === 0) {
        clearAuthState();
        return;
      }
      
      // Parse user data safely
      const parsedUser = JSON.parse(userData);
      
      // Validate user data structure
      if (parsedUser && parsedUser.userId && (parsedUser.email || parsedUser.displayName || parsedUser.fullName)) {
        authState.isAuthenticated = true;
        authState.token = token;
        authState.user = parsedUser;
      } else {
        // Invalid user data, clear it
        clearAuthState();
      }
    }
  } catch (error) {
    console.error('Error loading auth state:', error);
    // If there's an error parsing, clear corrupted data
    clearAuthState();
  }
}

function notifyAuthChanged() {
  try {
    window.dispatchEvent(
      new CustomEvent('mb-auth-changed', {
        detail: {
          isAuthenticated: authState.isAuthenticated,
          user: authState.user
        }
      })
    );
  } catch (_) {}
}

// Save state to localStorage
function saveAuthState(token, user) {
  localStorage.setItem('authToken', token);
  localStorage.setItem('userData', JSON.stringify(user));
  authState.isAuthenticated = true;
  authState.token = token;
  authState.user = user;
  // Update header UI
  updateHeaderAuthState();
  notifyAuthChanged();
}

// Clear state
function clearAuthState() {
  localStorage.removeItem('authToken');
  localStorage.removeItem('userData');
  authState.isAuthenticated = false;
  authState.token = null;
  authState.user = null;
  // Update header UI
  updateHeaderAuthState();
  notifyAuthChanged();
}

// ============================================
// Header UI Update Functions
// ============================================

function isLoggedInForHeader() {
  try {
    const token = localStorage.getItem('authToken');
    if (token && token.trim().length > 0) return true;
  } catch (_) {}
  return !!(authState && authState.isAuthenticated && authState.token);
}

function applyAuthVisibility(root, signedIn) {
  if (!root) return;
  root.classList.toggle('is-signed-in', signedIn);
  const loginLink = root.querySelector ? root.querySelector('#openLogin') : root.getElementById?.('openLogin');
  const settingsLink = root.querySelector ? root.querySelector('#settingsLink') : root.getElementById?.('settingsLink');
  // Clear any old inline overrides so CSS classes control visibility
  if (loginLink) loginLink.style.display = '';
  if (settingsLink) settingsLink.style.display = '';
}

function updateHeaderAuthState() {
  loadAuthState();
  const signedIn = isLoggedInForHeader();

  applyAuthVisibility(document.body, signedIn);
  applyAuthVisibility(document.getElementById('header-root'), signedIn);
  applyAuthVisibility(document.querySelector('.site-header'), signedIn);

  // Legacy iframe header support
  if (window.parent && window.parent !== window) {
    try {
      applyAuthVisibility(window.parent.document.body, signedIn);
      applyAuthVisibility(window.parent.document.getElementById('header-root'), signedIn);
      applyAuthVisibility(window.parent.document.querySelector('.site-header'), signedIn);
    } catch (e) {
      if (window.parent.postMessage) {
        window.parent.postMessage({
          type: 'UPDATE_AUTH_HEADER',
          isAuthenticated: signedIn
        }, '*');
      }
    }
  }

  document.querySelectorAll('iframe').forEach((iframe) => {
    try {
      const doc = iframe.contentDocument || iframe.contentWindow?.document;
      if (!doc) return;
      applyAuthVisibility(doc.body, signedIn);
      applyAuthVisibility(doc.querySelector('.site-header'), signedIn);
    } catch (_) {}
  });
}

// Initialize header state on load
function initializeHeaderState() {
  loadAuthState();
  updateHeaderAuthState();
}

// Make function globally available for header iframe
window.updateHeaderAuthState = updateHeaderAuthState;

// ============================================
// API Functions
// ============================================

async function apiCall(endpoint, method = 'GET', body = null, requiresAuth = false) {
  const headers = {
    'Content-Type': 'application/json'
  };

  if (requiresAuth && authState.token) {
    headers['Authorization'] = `Bearer ${authState.token}`;
  }

  const options = {
    method,
    headers
  };

  if (body) {
    options.body = JSON.stringify(body);
  }

  try {
    const response = await fetch(`${AUTH_API_BASE}${endpoint}`, options);
    
    // Handle non-JSON responses
    let data;
    const contentType = response.headers.get('content-type');
    if (contentType && contentType.includes('application/json')) {
      data = await response.json();
    } else {
      const text = await response.text();
      throw new Error(text || `HTTP ${response.status}: ${response.statusText}`);
    }

    if (!response.ok) {
      // Handle 401/403 - token expired or invalid
      const isAuthAttempt = typeof endpoint === 'string' && endpoint.startsWith('/auth/');
      if ((response.status === 401 || response.status === 403) && !isAuthAttempt) {
        clearAuthState();
        throw new Error('Session expired. Please sign in again.');
      }
      // ASP.NET Core API returns error in 'error' or 'message' field
      const errorMessage = data.error || data.message || `Request failed with status ${response.status}`;
      throw new Error(errorMessage);
    }

    return data;
  } catch (error) {
    // Handle network errors
    if (error.name === 'TypeError' && error.message.includes('fetch')) {
      console.error('Network error:', error);
      const errorMsg = 'Network error. Please check your connection and ensure the API server is running on http://localhost:5000';
      throw new Error(errorMsg);
    }
    console.error('API Error:', error);
    throw error;
  }
}

// ============================================
// Authentication Functions
// ============================================

async function register(fullName, email, password, userType, extras = {}) {
  const result = await apiCall('/auth/register', 'POST', {
    fullName,
    nickname: extras.nickname || fullName,
    email: extras.isAnonymous ? null : email,
    password,
    userType,
    isAnonymous: !!extras.isAnonymous
  });

  // ASP.NET Core API returns: { success: true, data: { token: "...", user: {...} } }
  if (result.success && result.data) {
    const authData = result.data;
    // Handle both camelCase and PascalCase properties (ASP.NET Core may use either)
    const token = authData.token || authData.Token;
    const user = authData.user || authData.User;
    
    if (token) {
      saveAuthState(token, {
        userId: user?.userID || user?.userId || user?.UserID,
        fullName: user?.fullName || user?.FullName,
        email: user?.email || user?.Email,
        displayName: user?.displayName || user?.DisplayName || user?.fullName || user?.FullName,
        isAnonymous: !!(user?.isAnonymous || user?.IsAnonymous),
        userType: user?.userType || user?.UserType,
        profilePhoto: user?.profilePhoto || user?.ProfilePhoto,
        approvalStatus: user?.approvalStatus || user?.ApprovalStatus || 'Approved'
      });
      return result;
    }
  }
  
  throw new Error(result.error || result.message || 'Registration failed');
}

function portalHome(user) {
  if (typeof window.portalHome === 'function' && window.portalHome !== portalHome) {
    return window.portalHome(user);
  }
  try {
    user = user || JSON.parse(localStorage.getItem('userData') || 'null');
  } catch (_) { user = null; }
  if (!user) return 'Home.html';
  const type = user.userType || user.UserType;
  const status = String(user.approvalStatus || '').toLowerCase();
  if (type === 'Content Helper') return 'admin.html';
  if (type === 'Therapist') return status === 'approved' ? 'therapist.html' : 'waiting-room.html';
  return 'client.html';
}

function redirectIfPendingTherapist(result) {
  const authData = result?.data;
  const user = authData?.user || authData?.User;
  const userType = user?.userType || user?.UserType;
  const approvalStatus = user?.approvalStatus || user?.ApprovalStatus;
  const waitingRoom = result?.waitingRoom === true;

  if (
    waitingRoom ||
    (userType === 'Therapist' &&
      String(approvalStatus || '').toLowerCase() === 'pending')
  ) {
    window.location.href = 'waiting-room.html';
    return true;
  }
  return false;
}

async function login(email, password) {
  const result = await apiCall('/auth/login', 'POST', {
    email,
    password
  });

  // ASP.NET Core API returns: { success: true, data: { token: "...", user: {...} } }
  if (result.success && result.data) {
    const authData = result.data;
    // Handle both camelCase and PascalCase properties (ASP.NET Core may use either)
    const token = authData.token || authData.Token;
    const user = authData.user || authData.User;
    
    if (token) {
      saveAuthState(token, {
        userId: user?.userID || user?.userId || user?.UserID,
        fullName: user?.fullName || user?.FullName,
        email: user?.email || user?.Email,
        displayName: user?.displayName || user?.DisplayName || user?.fullName || user?.FullName,
        isAnonymous: !!(user?.isAnonymous || user?.IsAnonymous),
        userType: user?.userType || user?.UserType,
        profilePhoto: user?.profilePhoto || user?.ProfilePhoto,
        approvalStatus: user?.approvalStatus || user?.ApprovalStatus || 'Approved'
      });
      return result;
    }
  }
  
  throw new Error(result.error || result.message || 'Login failed');
}

function logout() {
  clearAuthState();
  window.location.reload();
}

// ============================================
// Modal HTML Creation
// ============================================

function ensureAuthModalStylesheet() {
  let link = document.getElementById('authModalCssLink') || document.querySelector('link[href*="auth-modal.css"]');
  if (!link) {
    link = document.createElement('link');
    link.id = 'authModalCssLink';
    link.rel = 'stylesheet';
    document.head.appendChild(link);
  }
  link.href = 'auth-modal.css?v=glass';
}

function createAuthModal() {
  ensureAuthModalStylesheet();

  if (document.getElementById('globalAuthModal')) {
    attachModalEvents();
    return;
  }

  const modal = document.createElement('div');
  modal.id = 'globalAuthModal';
  modal.className = 'auth-modal';
  modal.setAttribute('aria-hidden', 'true');
  modal.innerHTML = `
      <div class="auth-modal-overlay" data-auth-overlay="1"></div>
      <div class="auth-modal-content" role="dialog" aria-modal="true" aria-labelledby="authModalTitle">
        <button type="button" class="auth-modal-close" id="authModalCloseBtn" aria-label="Close">&times;</button>
        <div id="signInForm" class="auth-form active">
          <h2 id="authModalTitle">Sign In</h2>
          <form id="loginForm">
            <div class="form-group">
              <label>Email or nickname</label>
              <input type="text" name="email" required autocomplete="username" />
            </div>
            <div class="form-group">
              <label>Password</label>
              <input type="password" name="password" required autocomplete="current-password" />
            </div>
            <p class="forgot-row">
              <a href="#" id="forgotPasswordLink">Forgot password?</a>
            </p>
            <div id="loginError" class="error-message"></div>
            <div id="loginSuccess" class="success-message"></div>
            <button type="submit" class="btn-primary" id="loginBtn">Sign In</button>
            <p class="switch-form">
              Don't have an account?
              <a href="#" id="switchToRegisterLink">Register</a>
            </p>
          </form>
        </div>
        <div id="registerForm" class="auth-form">
          <h2>Create Account</h2>
          <form id="registerFormElement">
            <div class="form-group">
              <label>Name or nickname</label>
              <input type="text" name="fullName" required autocomplete="nickname" />
            </div>
            <div class="form-group">
              <label>
                <input type="checkbox" name="isAnonymous" id="registerAnonymous" />
                Register anonymously / use a nickname only
              </label>
            </div>
            <div class="form-group" id="registerEmailGroup">
              <label>Email</label>
              <input type="email" name="email" id="registerEmail" autocomplete="email" />
            </div>
            <div class="form-group">
              <label>Password</label>
              <input type="password" name="password" required minlength="6" autocomplete="new-password" />
            </div>
            <div class="form-group">
              <label>User Type</label>
              <select name="userType" id="registerUserType" required>
                <option value="">Select your role</option>
                <option value="Patient">Patient (Normal User)</option>
                <option value="Therapist">Therapist (requires verification)</option>
              </select>
            </div>
            <p class="switch-form" id="therapistRegisterHint" style="display:none; margin-top:0;">
              Therapists need personal info, a photo, and a psychology degree upload.
              <a href="therapist-register.html">Continue to therapist registration</a>
            </p>
            <div id="registerError" class="error-message"></div>
            <button type="submit" class="btn-primary" id="registerBtn">Register</button>
            <p class="switch-form">
              Already have an account?
              <a href="#" id="switchToSignInLink">Sign In</a>
            </p>
          </form>
        </div>
        <div id="forgotForm" class="auth-form">
          <h2>Forgot Password</h2>
          <form id="forgotRequestForm">
            <p class="auth-hint">Enter the email or nickname you use to sign in. A 6-digit reset code will appear so you can choose a new password.</p>
            <div class="form-group">
              <label>Email or nickname</label>
              <input type="text" name="email" id="forgotEmail" required autocomplete="username" />
            </div>
            <div id="forgotRequestError" class="error-message"></div>
            <button type="submit" class="btn-primary" id="forgotRequestBtn">Send reset code</button>
            <p class="switch-form">
              Remembered your password?
              <a href="#" id="forgotBackToSignInLink">Sign In</a>
            </p>
          </form>
          <form id="forgotResetForm" hidden>
            <p class="auth-hint">Enter the 6-digit code and a new password of at least 6 characters.</p>
            <div id="forgotDevCode" class="reset-code" hidden></div>
            <div class="form-group">
              <label>Reset code</label>
              <input type="text" name="code" id="forgotCode" inputmode="numeric" maxlength="6" autocomplete="one-time-code" required />
            </div>
            <div class="form-group">
              <label>New password</label>
              <input type="password" name="newPassword" id="forgotNewPassword" required minlength="6" autocomplete="new-password" />
            </div>
            <div class="form-group">
              <label>Confirm new password</label>
              <input type="password" name="confirmPassword" id="forgotConfirmPassword" required minlength="6" autocomplete="new-password" />
            </div>
            <div id="forgotResetError" class="error-message"></div>
            <button type="submit" class="btn-primary" id="forgotResetBtn">Update password</button>
            <p class="switch-form">
              Need a new code?
              <a href="#" id="forgotResendLink">Send again</a>
            </p>
            <p class="switch-form">
              <a href="#" id="forgotResetBackToSignInLink">Back to Sign In</a>
            </p>
          </form>
        </div>
      </div>
  `;

  document.body.appendChild(modal);
  attachModalEvents();
}

// ============================================
// Modal Functions
// ============================================

function openAuthModal(mode) {
  mode = mode || 'signin';
  try {
    createAuthModal();
    const modal = document.getElementById('globalAuthModal');
    if (!modal) {
      console.error('Auth modal could not be created');
      return false;
    }

    if (modal.parentElement !== document.body) {
      document.body.appendChild(modal);
    }

    if (mode === 'register') switchToRegister();
    else switchToSignIn();

    modal.classList.add('is-open');
    modal.setAttribute('aria-hidden', 'false');
    document.body.style.overflow = 'hidden';

    const firstInput = modal.querySelector('.auth-form.active input');
    if (firstInput) setTimeout(function () { firstInput.focus(); }, 40);
    return true;
  } catch (err) {
    console.error('Failed to open auth modal:', err);
    return false;
  }
}

function closeAuthModal() {
  const modal = document.getElementById('globalAuthModal');
  if (!modal) return;
  modal.classList.remove('is-open');
  modal.setAttribute('aria-hidden', 'true');
  document.body.style.overflow = '';

  const loginForm = document.getElementById('loginForm');
  const registerForm = document.getElementById('registerFormElement');
  const forgotRequestForm = document.getElementById('forgotRequestForm');
  const forgotResetForm = document.getElementById('forgotResetForm');
  if (loginForm) loginForm.reset();
  if (registerForm) registerForm.reset();
  if (forgotRequestForm) forgotRequestForm.reset();
  if (forgotResetForm) forgotResetForm.reset();
  const loginError = document.getElementById('loginError');
  const registerError = document.getElementById('registerError');
  const loginSuccess = document.getElementById('loginSuccess');
  const forgotRequestError = document.getElementById('forgotRequestError');
  const forgotResetError = document.getElementById('forgotResetError');
  const forgotDevCode = document.getElementById('forgotDevCode');
  if (loginError) loginError.textContent = '';
  if (registerError) registerError.textContent = '';
  if (loginSuccess) loginSuccess.textContent = '';
  if (forgotRequestError) forgotRequestError.textContent = '';
  if (forgotResetError) forgotResetError.textContent = '';
  if (forgotDevCode) {
    forgotDevCode.textContent = '';
    forgotDevCode.hidden = true;
  }
  showForgotRequestStep();
}

function setAuthForms(activeId) {
  ['signInForm', 'registerForm', 'forgotForm'].forEach((id) => {
    const form = document.getElementById(id);
    if (form) form.classList.toggle('active', id === activeId);
  });
}

function showForgotRequestStep() {
  const requestForm = document.getElementById('forgotRequestForm');
  const resetForm = document.getElementById('forgotResetForm');
  if (requestForm) requestForm.hidden = false;
  if (resetForm) resetForm.hidden = true;
}

function showForgotResetStep(devCode) {
  const requestForm = document.getElementById('forgotRequestForm');
  const resetForm = document.getElementById('forgotResetForm');
  const codeBox = document.getElementById('forgotDevCode');
  if (requestForm) requestForm.hidden = true;
  if (resetForm) resetForm.hidden = false;
  if (codeBox) {
    if (devCode) {
      codeBox.hidden = false;
      codeBox.textContent = 'Your reset code: ' + devCode;
    } else {
      codeBox.hidden = true;
      codeBox.textContent = '';
    }
  }
  const codeInput = document.getElementById('forgotCode');
  if (codeInput) setTimeout(function () { codeInput.focus(); }, 40);
}

function switchToSignIn() {
  setAuthForms('signInForm');
  showForgotRequestStep();
  const title = document.getElementById('authModalTitle');
  if (title) title.textContent = 'Sign In';
}

function switchToRegister() {
  setAuthForms('registerForm');
  const title = document.getElementById('authModalTitle');
  if (title) title.textContent = 'Create Account';
}

function switchToForgot() {
  setAuthForms('forgotForm');
  showForgotRequestStep();
  const loginEmail = document.querySelector('#loginForm input[name="email"]');
  const forgotEmail = document.getElementById('forgotEmail');
  if (loginEmail && forgotEmail && loginEmail.value && !forgotEmail.value) {
    forgotEmail.value = loginEmail.value;
  }
  const title = document.getElementById('authModalTitle');
  if (title) title.textContent = 'Forgot Password';
  if (forgotEmail) setTimeout(function () { forgotEmail.focus(); }, 40);
}

// ============================================
// Event Handlers
// ============================================

function attachModalEvents() {
  const modal = document.getElementById('globalAuthModal');
  if (!modal || modal.dataset.eventsBound === '1') return;
  modal.dataset.eventsBound = '1';

  const registerLink = document.getElementById('switchToRegisterLink');
  const signInLink = document.getElementById('switchToSignInLink');
  const forgotLink = document.getElementById('forgotPasswordLink');
  const forgotBackLink = document.getElementById('forgotBackToSignInLink');
  const forgotResetBackLink = document.getElementById('forgotResetBackToSignInLink');
  const forgotResendLink = document.getElementById('forgotResendLink');
  if (registerLink) {
    registerLink.addEventListener('click', function (e) {
      e.preventDefault();
      switchToRegister();
    });
  }
  if (signInLink) {
    signInLink.addEventListener('click', function (e) {
      e.preventDefault();
      switchToSignIn();
    });
  }
  if (forgotLink) {
    forgotLink.addEventListener('click', function (e) {
      e.preventDefault();
      switchToForgot();
    });
  }
  if (forgotBackLink) {
    forgotBackLink.addEventListener('click', function (e) {
      e.preventDefault();
      switchToSignIn();
    });
  }
  if (forgotResetBackLink) {
    forgotResetBackLink.addEventListener('click', function (e) {
      e.preventDefault();
      switchToSignIn();
    });
  }
  if (forgotResendLink) {
    forgotResendLink.addEventListener('click', async function (e) {
      e.preventDefault();
      await requestPasswordReset();
    });
  }

  // Login form
  const loginForm = document.getElementById('loginForm');
  if (loginForm) {
    loginForm.addEventListener('submit', async (e) => {
      e.preventDefault();
      const formData = new FormData(e.target);
      const email = formData.get('email');
      const password = formData.get('password');

      const loginBtn = document.getElementById('loginBtn');
      const errorDiv = document.getElementById('loginError');

      // Basic client-side validation (before loading state)
      if (!email || !password) {
        errorDiv.textContent = 'Email or nickname and password are required';
        return;
      }

      // Trim inputs
      const trimmedEmail = email.trim();
      const trimmedPassword = password.trim();

      if (!trimmedEmail || !trimmedPassword) {
        errorDiv.textContent = 'Email and password cannot be empty';
        return;
      }

      // Loading state
      loginBtn.disabled = true;
      loginBtn.textContent = 'Signing In...';
      errorDiv.textContent = '';

      try {
        const loginResult = await login(trimmedEmail, trimmedPassword);
        closeAuthModal();
        if (redirectIfPendingTherapist(loginResult)) {
          return;
        }
        updateHeaderAuthState();
        if (typeof portalHome === 'function') {
          window.location.href = portalHome();
          return;
        }
        if (typeof showSuccess === 'function') {
          showSuccess('Welcome Back!', 'You have successfully signed in.');
        }
      } catch (error) {
        errorDiv.textContent = error.message || 'Login failed. Please try again.';
      } finally {
        loginBtn.disabled = false;
        loginBtn.textContent = 'Sign In';
      }
    });
  }

  // Therapist role redirects to dedicated registration page
  const userTypeSelect = document.getElementById('registerUserType');
  const therapistHint = document.getElementById('therapistRegisterHint');
  if (userTypeSelect && therapistHint) {
    userTypeSelect.addEventListener('change', () => {
      const isTherapist = userTypeSelect.value === 'Therapist';
      therapistHint.style.display = isTherapist ? 'block' : 'none';
      const registerBtn = document.getElementById('registerBtn');
      if (registerBtn) {
        registerBtn.style.display = isTherapist ? 'none' : 'block';
      }
    });
  }

  // Register form
  const registerForm = document.getElementById('registerFormElement');
  if (registerForm) {
    registerForm.addEventListener('submit', async (e) => {
      e.preventDefault();
      const formData = new FormData(e.target);
      const fullName = formData.get('fullName');
      const email = formData.get('email');
      const password = formData.get('password');
      const userType = formData.get('userType');
      const isAnonymous = !!document.getElementById('registerAnonymous')?.checked;

      const registerBtn = document.getElementById('registerBtn');
      const errorDiv = document.getElementById('registerError');

      if (userType === 'Therapist') {
        window.location.href = 'therapist-register.html';
        return;
      }

      // Basic client-side validation (before loading state)
      if (!fullName || !password || !userType || (!isAnonymous && !email)) {
        errorDiv.textContent = 'Please fill in the required fields';
        return;
      }

      // Trim inputs
      const trimmedFullName = fullName.trim();
      const trimmedEmail = (email || '').trim();
      const trimmedPassword = password.trim();

      if (!trimmedFullName || !trimmedPassword || !userType || (!isAnonymous && !trimmedEmail)) {
        errorDiv.textContent = 'Required fields cannot be empty';
        return;
      }

      if (trimmedPassword.length < 6) {
        errorDiv.textContent = 'Password must be at least 6 characters';
        return;
      }

      // Loading state
      registerBtn.disabled = true;
      registerBtn.textContent = 'Registering...';
      errorDiv.textContent = '';

      try {
        await register(trimmedFullName, trimmedEmail, trimmedPassword, userType, { isAnonymous, nickname: trimmedFullName });
        closeAuthModal();
        updateHeaderAuthState();
        if (userType === 'Patient') {
          window.location.href = 'client.html';
          return;
        }
        if (typeof showSuccess === 'function') {
          showSuccess('Account Created!', 'Welcome to MindBalance! Your account has been created successfully.');
        }
      } catch (error) {
        errorDiv.textContent = error.message || 'Registration failed. Please try again.';
      } finally {
        registerBtn.disabled = false;
        registerBtn.textContent = 'Register';
      }
    });
  }

  const anonBox = document.getElementById('registerAnonymous');
  const emailGroup = document.getElementById('registerEmailGroup');
  const emailInput = document.getElementById('registerEmail');
  if (anonBox && emailGroup) {
    const syncAnon = () => {
      const on = anonBox.checked;
      emailGroup.style.display = on ? 'none' : '';
      if (emailInput) emailInput.required = !on;
    };
    anonBox.addEventListener('change', syncAnon);
    syncAnon();
  }

  const forgotRequestForm = document.getElementById('forgotRequestForm');
  if (forgotRequestForm) {
    forgotRequestForm.addEventListener('submit', async (e) => {
      e.preventDefault();
      await requestPasswordReset();
    });
  }

  const forgotResetForm = document.getElementById('forgotResetForm');
  if (forgotResetForm) {
    forgotResetForm.addEventListener('submit', async (e) => {
      e.preventDefault();
      const email = (document.getElementById('forgotEmail')?.value || '').trim();
      const code = (document.getElementById('forgotCode')?.value || '').trim();
      const newPassword = (document.getElementById('forgotNewPassword')?.value || '').trim();
      const confirmPassword = (document.getElementById('forgotConfirmPassword')?.value || '').trim();
      const errorDiv = document.getElementById('forgotResetError');
      const resetBtn = document.getElementById('forgotResetBtn');

      if (!email) {
        if (errorDiv) errorDiv.textContent = 'Email or nickname is required';
        return;
      }
      if (!/^\d{6}$/.test(code)) {
        if (errorDiv) errorDiv.textContent = 'Enter the 6-digit reset code';
        return;
      }
      if (newPassword.length < 6) {
        if (errorDiv) errorDiv.textContent = 'Password must be at least 6 characters';
        return;
      }
      if (newPassword !== confirmPassword) {
        if (errorDiv) errorDiv.textContent = 'Passwords do not match';
        return;
      }

      if (resetBtn) {
        resetBtn.disabled = true;
        resetBtn.textContent = 'Updating...';
      }
      if (errorDiv) errorDiv.textContent = '';

      try {
        const result = await apiCall('/auth/reset-password', 'POST', {
          email,
          code,
          newPassword
        });
        const loginEmail = document.querySelector('#loginForm input[name="email"]');
        const loginPassword = document.querySelector('#loginForm input[name="password"]');
        const loginSuccess = document.getElementById('loginSuccess');
        const loginError = document.getElementById('loginError');
        if (loginEmail) loginEmail.value = email;
        if (loginPassword) loginPassword.value = '';
        if (loginError) loginError.textContent = '';
        if (loginSuccess) {
          loginSuccess.textContent = result.message || 'Password updated. You can sign in with your new password.';
        }
        switchToSignIn();
        if (loginPassword) setTimeout(function () { loginPassword.focus(); }, 40);
      } catch (error) {
        if (errorDiv) errorDiv.textContent = error.message || 'Could not update the password. Please try again.';
      } finally {
        if (resetBtn) {
          resetBtn.disabled = false;
          resetBtn.textContent = 'Update password';
        }
      }
    });
  }

  const overlay = modal.querySelector('[data-auth-overlay]');
  if (overlay) overlay.addEventListener('click', closeAuthModal);
  const closeBtn = document.getElementById('authModalCloseBtn');
  if (closeBtn) closeBtn.addEventListener('click', closeAuthModal);

  // Close on Escape key (once)
  if (!window.__authEscapeBound) {
    window.__authEscapeBound = true;
    document.addEventListener('keydown', (e) => {
      if (e.key === 'Escape') closeAuthModal();
    });
  }
}

// ============================================
// Global Functions (for onclick handlers)
// ============================================

async function requestPasswordReset() {
  const emailInput = document.getElementById('forgotEmail');
  const email = (emailInput?.value || '').trim();
  const errorDiv = document.getElementById('forgotRequestError');
  const resetError = document.getElementById('forgotResetError');
  const requestBtn = document.getElementById('forgotRequestBtn');

  if (!email) {
    if (errorDiv) errorDiv.textContent = 'Email or nickname is required';
    return;
  }

  if (requestBtn) {
    requestBtn.disabled = true;
    requestBtn.textContent = 'Sending...';
  }
  if (errorDiv) errorDiv.textContent = '';
  if (resetError) resetError.textContent = '';

  try {
    const result = await apiCall('/auth/forgot-password', 'POST', { email });
    const devCode = result?.data?.devCode || result?.data?.DevCode || '';
    showForgotResetStep(devCode);
  } catch (error) {
    const message = error.message || 'Could not start a password reset. Please try again.';
    if (document.getElementById('forgotResetForm') && !document.getElementById('forgotResetForm').hidden) {
      if (resetError) resetError.textContent = message;
    } else if (errorDiv) {
      errorDiv.textContent = message;
    }
  } finally {
    if (requestBtn) {
      requestBtn.disabled = false;
      requestBtn.textContent = 'Send reset code';
    }
  }
}

window.openAuthModal = openAuthModal;
window.closeAuthModal = closeAuthModal;
window.switchToSignIn = switchToSignIn;
window.switchToRegister = switchToRegister;
window.switchToForgot = switchToForgot;

// Delegated clicks: header Sign In + any [data-open-auth] buttons
document.addEventListener('click', function (e) {
  const opener = e.target.closest('#openLogin, #gateSignInBtn, [data-open-auth="signin"]');
  if (opener) {
    e.preventDefault();
    openAuthModal('signin');
    return;
  }
  const registerOpener = e.target.closest('#gateRegisterBtn, [data-open-auth="register"]');
  if (registerOpener) {
    e.preventDefault();
    openAuthModal('register');
  }
});

// ============================================
// Initialize
// ============================================

// Create modal when DOM is ready
function initializeAuth() {
  createAuthModal();
  loadAuthState();
}

function scheduleHeaderSync() {
  initializeHeaderState();
  // Header may inject after auth script; sync a few times
  setTimeout(initializeHeaderState, 150);
  setTimeout(initializeHeaderState, 600);
  setTimeout(initializeHeaderState, 1200);
}

if (document.readyState === 'loading') {
  document.addEventListener('DOMContentLoaded', () => {
    initializeAuth();
    scheduleHeaderSync();
  });
} else {
  initializeAuth();
  scheduleHeaderSync();
}

// Open modal from iframe header (or any child frame)
window.addEventListener('message', (event) => {
  const data = event.data;
  if (data === 'openLoginModal' || data?.type === 'OPEN_AUTH_MODAL') {
    openAuthModal(data?.mode || 'signin');
  }
  if (data?.type === 'UPDATE_AUTH_HEADER') {
    authState.isAuthenticated = !!data.isAuthenticated;
    updateHeaderAuthState();
  }
});

// Also update header when auth state changes (for cross-frame communication)
window.addEventListener('storage', (e) => {
  if (e.key === 'authToken' || e.key === 'userData') {
    loadAuthState();
    updateHeaderAuthState();
  }
});

// Export for use in other modules
if (typeof module !== 'undefined' && module.exports) {
  module.exports = {
    openAuthModal,
    closeAuthModal,
    login,
    register,
    logout,
    isAuthenticated: () => authState.isAuthenticated,
    getCurrentUser: () => authState.user
  };
}


