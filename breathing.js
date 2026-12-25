/**
 * Breathing Techniques Module
 * 
 * Purpose: Timer logic and session management for breathing exercises
 * 
 * Features:
 * - High-precision phase-based countdown
 * - Smooth visual transitions
 * - Session tracking and history
 * - Data-driven technique loading
 */

// Use BREATHING_API_BASE to avoid conflict with authModal.js
const BREATHING_API_BASE = 'http://localhost:5000/api';

// ============================================
// State Management
// ============================================

let state = {
    techniques: [],
    currentTechnique: null,
    currentPhaseIndex: 0,
    sessionDuration: 0, // in seconds
    plannedDuration: 0, // in seconds
    elapsedTime: 0, // in seconds
    cyclesCompleted: 0,
    isRunning: false,
    isPaused: false,
    timerInterval: null,
    phaseTimerInterval: null,
    phaseTimeRemaining: 0,
    sessionStartTime: null,
    pauseStartTime: null,
    totalPauseTime: 0
};

// ============================================
// API Functions
// ============================================

async function apiCall(endpoint, method = 'GET', body = null, requiresAuth = false) {
    const headers = {
        'Content-Type': 'application/json'
    };

    if (requiresAuth) {
        const token = localStorage.getItem('authToken');
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }
    }

    const options = {
        method,
        headers
    };

    if (body) {
        options.body = JSON.stringify(body);
    }

    try {
        const response = await fetch(`${BREATHING_API_BASE}${endpoint}`, options);
        
        if (!response.ok) {
            const errorData = await response.json().catch(() => ({ error: 'Request failed' }));
            throw new Error(errorData.error || errorData.message || `HTTP ${response.status}: ${response.statusText}`);
        }

        const data = await response.json();
        return data;
    } catch (error) {
        console.error('API Error:', error);
        console.error('Endpoint:', endpoint);
        throw error;
    }
}

async function loadTechniques() {
    try {
        console.log('Loading breathing techniques...');
        const response = await apiCall('/breathing/techniques');
        console.log('API Response:', response);
        
        // API returns { success: true, data: [...], message: "..." }
        if (response && response.success && response.data) {
            state.techniques = response.data;
            console.log('Loaded techniques:', state.techniques);
            
            // Show success popup with message after a small delay
            setTimeout(() => {
                if (typeof showSuccess === 'function') {
                    showSuccess(
                        'Well Done!',
                        response.message || 'Techniques loaded successfully'
                    );
                }
            }, 300);
        } else if (Array.isArray(response)) {
            // Fallback: if response is directly an array
            state.techniques = response;
            setTimeout(() => {
                if (typeof showSuccess === 'function') {
                    showSuccess(
                        'Well Done!',
                        'Techniques loaded successfully'
                    );
                }
            }, 300);
        } else {
            throw new Error('Invalid response format');
        }
        
        renderTechniques();
    } catch (error) {
        console.error('Error loading techniques:', error);
        document.getElementById('techniques-grid').innerHTML = 
            `<div class="error">Failed to load techniques: ${error.message}. Please check the console and refresh the page.</div>`;
    }
}

async function loadStatistics() {
    try {
        const token = localStorage.getItem('authToken');
        if (!token) return; // User not logged in

        const response = await apiCall('/breathing/statistics', 'GET', null, true);
        const stats = response.data;

        document.getElementById('total-sessions').textContent = stats.totalSessions || 0;
        document.getElementById('total-time').textContent = `${stats.totalMinutes || 0} min`;
        document.getElementById('completed-sessions').textContent = stats.completedSessions || 0;
    } catch (error) {
        console.error('Error loading statistics:', error);
    }
}

async function saveSession(completed) {
    try {
        const token = localStorage.getItem('authToken');
        if (!token) return; // User not logged in, skip saving

        await apiCall('/breathing/sessions', 'POST', {
            techniqueId: state.currentTechnique.techniqueId,
            sessionDuration: Math.round(state.elapsedTime),
            plannedDuration: state.plannedDuration,
            completed: completed
        }, true);

        // Reload statistics
        loadStatistics();
    } catch (error) {
        console.error('Error saving session:', error);
    }
}

// ============================================
// UI Rendering
// ============================================

function renderTechniques() {
    const grid = document.getElementById('techniques-grid');
    
    if (state.techniques.length === 0) {
        grid.innerHTML = '<div class="error">No breathing techniques available.</div>';
        return;
    }

    grid.innerHTML = state.techniques.map(technique => `
        <div class="technique-card" data-technique-id="${technique.techniqueId}">
            <div class="technique-header">
                <h3>${technique.name}</h3>
                <span class="technique-level ${technique.level.toLowerCase()}">${technique.level}</span>
            </div>
            <p class="technique-description">${technique.description || ''}</p>
            <div class="technique-details">
                <div class="detail-item">
                    <span class="detail-label">Purpose:</span>
                    <span class="detail-value">${technique.purpose || 'General wellness'}</span>
                </div>
                <div class="detail-item">
                    <span class="detail-label">Default Duration:</span>
                    <span class="detail-value">${technique.defaultSessionDuration} min</span>
                </div>
                <div class="detail-item">
                    <span class="detail-label">Cycle:</span>
                    <span class="detail-value">${technique.cycleDuration}s</span>
                </div>
            </div>
            <button class="btn-select-technique">Start Practice</button>
        </div>
    `).join('');

    // Add event listeners
    document.querySelectorAll('.btn-select-technique').forEach(btn => {
        btn.addEventListener('click', (e) => {
            const card = e.target.closest('.technique-card');
            const techniqueId = parseInt(card.dataset.techniqueId);
            selectTechnique(techniqueId);
        });
    });
}

function selectTechnique(techniqueId) {
    const technique = state.techniques.find(t => t.techniqueId === techniqueId);
    if (!technique) return;

    // Map phases to match expected format (phaseName, duration)
    const mappedTechnique = {
        ...technique,
        phases: technique.phases ? technique.phases.map(p => ({
            phaseName: p.phaseName,
            duration: p.duration
        })) : []
    };

    state.currentTechnique = mappedTechnique;
    state.currentPhaseIndex = 0;
    // Don't set duration automatically - user must click Apply
    state.plannedDuration = 0;
    state.sessionDuration = 0;
    state.elapsedTime = 0;
    state.cyclesCompleted = 0;
    state.totalPauseTime = 0;

    // Update UI
    document.getElementById('technique-name').textContent = technique.name;
    document.getElementById('session-duration').value = technique.defaultSessionDuration;
    
    // Disable start button until Apply is clicked
    const startBtn = document.getElementById('start-btn');
    startBtn.disabled = true;
    startBtn.style.opacity = '0.6';
    startBtn.style.cursor = 'not-allowed';
    
    // Show timer section, hide selection
    document.getElementById('technique-selection').style.display = 'none';
    document.getElementById('timer-section').style.display = 'block';

    // Reset timer display
    resetTimerDisplay();
    updatePhaseDisplay();
}

function resetTimerDisplay() {
    document.getElementById('phase-label').textContent = 'Ready';
    document.getElementById('phase-timer').textContent = '--';
    document.getElementById('session-progress').textContent = '0:00 / 0:00';
    document.getElementById('cycles-count').textContent = '0';
    
    // Reset circle animation
    const circle = document.getElementById('breathing-circle');
    circle.style.transform = 'scale(1)';
    circle.className = 'breathing-circle';
    
    // Reset progress ring
    updateProgressRing(0);
}

function updatePhaseDisplay() {
    if (!state.currentTechnique || !state.isRunning) return;

    const phase = state.currentTechnique.phases[state.currentPhaseIndex];
    if (!phase) return;

    document.getElementById('phase-label').textContent = phase.phaseName.toUpperCase();
    
    // Update circle animation based on phase with dynamic duration
    const circle = document.getElementById('breathing-circle');
    const duration = phase.duration * 1000; // Convert to milliseconds
    
    // Remove existing animation classes
    circle.className = 'breathing-circle';
    
    // Apply appropriate animation with dynamic duration
    if (phase.phaseName.toLowerCase().includes('inhale')) {
        circle.className = 'breathing-circle inhale';
        circle.style.animationDuration = `${duration}ms`;
    } else if (phase.phaseName.toLowerCase().includes('exhale')) {
        circle.className = 'breathing-circle exhale';
        circle.style.animationDuration = `${duration}ms`;
    } else {
        circle.className = 'breathing-circle hold';
        circle.style.animationDuration = `${duration}ms`;
    }
}

function updateProgressRing(progress) {
    const circle = document.querySelector('.progress-ring-circle');
    const radius = 140;
    const circumference = 2 * Math.PI * radius;
    const offset = circumference - (progress * circumference);
    
    circle.style.strokeDasharray = `${circumference} ${circumference}`;
    circle.style.strokeDashoffset = offset;
}

// ============================================
// Timer Logic
// ============================================

function startTimer() {
    if (state.isRunning) return;
    
    // Check if duration has been set
    if (state.plannedDuration === 0) {
        showInfo('Duration Required', 'Please set a session duration and click Apply before starting.');
        return;
    }

    state.isRunning = true;
    state.isPaused = false;
    state.sessionStartTime = Date.now() - (state.elapsedTime * 1000) - (state.totalPauseTime * 1000);
    state.pauseStartTime = null;

    // Show/hide buttons
    document.getElementById('start-btn').style.display = 'none';
    document.getElementById('pause-btn').style.display = 'inline-block';
    document.getElementById('stop-btn').style.display = 'inline-block';
    document.getElementById('resume-btn').style.display = 'none';

    // Start phase timer
    startPhaseTimer();

    // Start session timer
    state.timerInterval = setInterval(() => {
        updateSessionTimer();
    }, 100); // Update every 100ms for smooth progress
}

function pauseTimer() {
    if (!state.isRunning || state.isPaused) return;

    state.isPaused = true;
    state.pauseStartTime = Date.now();
    state.isRunning = false;

    // Stop intervals
    if (state.phaseTimerInterval) {
        clearInterval(state.phaseTimerInterval);
        state.phaseTimerInterval = null;
    }
    if (state.timerInterval) {
        clearInterval(state.timerInterval);
        state.timerInterval = null;
    }

    // Update UI
    document.getElementById('pause-btn').style.display = 'none';
    document.getElementById('resume-btn').style.display = 'inline-block';
    document.getElementById('phase-label').textContent = 'PAUSED';
}

function resumeTimer() {
    if (!state.isPaused) return;

    // Calculate pause duration
    if (state.pauseStartTime) {
        const pauseDuration = (Date.now() - state.pauseStartTime) / 1000;
        state.totalPauseTime += pauseDuration;
        state.pauseStartTime = null;
    }

    state.isPaused = false;
    state.isRunning = true;
    state.sessionStartTime = Date.now() - (state.elapsedTime * 1000) - (state.totalPauseTime * 1000);

    // Resume timers
    startPhaseTimer();
    state.timerInterval = setInterval(() => {
        updateSessionTimer();
    }, 100);

    // Update UI
    document.getElementById('pause-btn').style.display = 'inline-block';
    document.getElementById('resume-btn').style.display = 'none';
    updatePhaseDisplay();
}

function stopTimer() {
    const wasRunning = state.isRunning || state.isPaused;
    
    // Stop all intervals
    if (state.phaseTimerInterval) {
        clearInterval(state.phaseTimerInterval);
        state.phaseTimerInterval = null;
    }
    if (state.timerInterval) {
        clearInterval(state.timerInterval);
        state.timerInterval = null;
    }

    // Reset state
    state.isRunning = false;
    state.isPaused = false;
    state.currentPhaseIndex = 0;
    state.phaseTimeRemaining = 0;
    state.totalPauseTime = 0;

    // Save session if it was running
    if (wasRunning && state.elapsedTime > 0) {
        const completed = state.elapsedTime >= state.plannedDuration * 0.9; // 90% completion threshold
        saveSession(completed);
    }

    // Reset UI
    resetTimerDisplay();
    const startBtn = document.getElementById('start-btn');
    startBtn.style.display = 'inline-block';
    // Keep start button enabled if duration is set, otherwise disable it
    if (state.plannedDuration > 0) {
        startBtn.disabled = false;
        startBtn.style.opacity = '1';
        startBtn.style.cursor = 'pointer';
    } else {
        startBtn.disabled = true;
        startBtn.style.opacity = '0.6';
        startBtn.style.cursor = 'not-allowed';
    }
    document.getElementById('pause-btn').style.display = 'none';
    document.getElementById('resume-btn').style.display = 'none';
    document.getElementById('stop-btn').style.display = 'none';
}

function startPhaseTimer() {
    if (!state.currentTechnique) return;

    const phase = state.currentTechnique.phases[state.currentPhaseIndex];
    if (!phase) {
        // Cycle complete, start over
        state.cyclesCompleted++;
        state.currentPhaseIndex = 0;
        updatePhaseDisplay();
        return startPhaseTimer();
    }

    state.phaseTimeRemaining = phase.duration;

    // Update display immediately
    document.getElementById('phase-timer').textContent = formatTime(state.phaseTimeRemaining);
    updatePhaseDisplay();

    // Update progress ring for current phase
    const phaseProgress = 0;
    updateProgressRing(phaseProgress);

    // Start phase countdown
    state.phaseTimerInterval = setInterval(() => {
        state.phaseTimeRemaining -= 0.1;

        if (state.phaseTimeRemaining <= 0) {
            // Phase complete, move to next phase
            clearInterval(state.phaseTimerInterval);
            state.phaseTimerInterval = null;
            
            state.currentPhaseIndex++;
            if (state.currentPhaseIndex >= state.currentTechnique.phases.length) {
                // Cycle complete
                state.cyclesCompleted++;
                state.currentPhaseIndex = 0;
            }
            
            // Start next phase
            if (state.isRunning && !state.isPaused) {
                startPhaseTimer();
            }
        } else {
            // Update phase timer display
            document.getElementById('phase-timer').textContent = formatTime(state.phaseTimeRemaining);
            
            // Update progress ring
            const currentPhase = state.currentTechnique.phases[state.currentPhaseIndex];
            const phaseProgress = 1 - (state.phaseTimeRemaining / currentPhase.duration);
            updateProgressRing(phaseProgress);
        }
    }, 100); // Update every 100ms for smooth animation
}

function updateSessionTimer() {
    if (!state.isRunning || state.isPaused) return;

    const now = Date.now();
    state.elapsedTime = Math.floor((now - state.sessionStartTime - (state.totalPauseTime * 1000)) / 1000);

    // Update session progress display
    const elapsedFormatted = formatTime(state.elapsedTime);
    const plannedFormatted = formatTime(state.plannedDuration);
    document.getElementById('session-progress').textContent = `${elapsedFormatted} / ${plannedFormatted}`;

    // Update cycles count
    document.getElementById('cycles-count').textContent = state.cyclesCompleted;

    // Check if session is complete
    if (state.elapsedTime >= state.plannedDuration) {
        stopTimer();
        showSuccess('Session Complete!', 'Great job! Your breathing session is complete.');
    }
}

function formatTime(seconds) {
    const mins = Math.floor(seconds / 60);
    const secs = Math.floor(seconds % 60);
    return `${mins}:${secs.toString().padStart(2, '0')}`;
}

// ============================================
// Popup Functions
// ============================================

function showSuccessPopup(title, message) {
    const popup = document.getElementById('success-popup');
    const titleEl = document.getElementById('popup-title');
    const messageEl = document.getElementById('popup-message');
    
    if (popup && titleEl && messageEl) {
        titleEl.textContent = title;
        messageEl.textContent = message;
        popup.classList.add('active');
    }
}

function closeSuccessPopup() {
    const popup = document.getElementById('success-popup');
    if (popup) {
        popup.classList.remove('active');
    }
}

// Make function globally available for onclick
window.closeSuccessPopup = closeSuccessPopup;

// ============================================
// Event Listeners
// ============================================

document.addEventListener('DOMContentLoaded', () => {
    // Load techniques and statistics
    loadTechniques();
    loadStatistics();

    // Timer controls
    document.getElementById('start-btn').addEventListener('click', startTimer);
    document.getElementById('pause-btn').addEventListener('click', pauseTimer);
    document.getElementById('resume-btn').addEventListener('click', resumeTimer);
    document.getElementById('stop-btn').addEventListener('click', stopTimer);

    // Back button
    document.getElementById('back-btn').addEventListener('click', () => {
        if (state.isRunning || state.isPaused) {
            // Note: confirm() replacement requires custom implementation
        if (!confirm('Are you sure you want to go back? Your current session will be saved.')) {
                return;
            }
            stopTimer();
        }
        
        document.getElementById('technique-selection').style.display = 'block';
        document.getElementById('timer-section').style.display = 'none';
        state.currentTechnique = null;
    });

    // Session duration settings - Apply button handler
    document.getElementById('apply-settings-btn').addEventListener('click', () => {
        if (state.isRunning || state.isPaused) {
            showInfo('Session Active', 'Please stop the current session before changing duration.');
            // Revert the change if session is running
            const currentDuration = Math.floor(state.plannedDuration / 60);
            document.getElementById('session-duration').value = currentDuration;
            return;
        }

        const duration = parseInt(document.getElementById('session-duration').value);
        if (duration < 1 || duration > 60) {
            showWarning('Invalid Duration', 'Duration must be between 1 and 60 minutes.');
            // Clamp the value
            const clampedValue = Math.max(1, Math.min(60, duration));
            document.getElementById('session-duration').value = clampedValue;
            return;
        }

        // Apply the duration
        state.plannedDuration = duration * 60;
        state.sessionDuration = state.plannedDuration;
        
        // Enable start button
        const startBtn = document.getElementById('start-btn');
        startBtn.disabled = false;
        startBtn.style.opacity = '1';
        startBtn.style.cursor = 'pointer';
        
        // Reset timer display with new duration
        resetTimerDisplay();
        
        // Show confirmation
        const applyBtn = document.getElementById('apply-settings-btn');
        const originalText = applyBtn.textContent;
        applyBtn.textContent = '✓ Applied!';
        applyBtn.style.background = 'linear-gradient(135deg, var(--color-golden-beige) 0%, var(--color-golden-brown) 100%)';
        
        setTimeout(() => {
            applyBtn.textContent = originalText;
            applyBtn.style.background = '';
        }, 1500);
    });
});

// ============================================
// Popup Functions
// ============================================

function showSuccessPopup(title, message) {
    const popup = document.getElementById('success-popup');
    const titleEl = document.getElementById('popup-title');
    const messageEl = document.getElementById('popup-message');
    
    if (popup && titleEl && messageEl) {
        titleEl.textContent = title;
        messageEl.textContent = message;
        popup.classList.add('active');
    }
}

function closeSuccessPopup() {
    const popup = document.getElementById('success-popup');
    if (popup) {
        popup.classList.remove('active');
    }
}

// Make function globally available for onclick
window.closeSuccessPopup = closeSuccessPopup;

// Handle page visibility changes (pause when minimized, if needed)
document.addEventListener('visibilitychange', () => {
    if (document.hidden && state.isRunning && !state.isPaused) {
        // Optionally pause when tab is hidden
        // pauseTimer();
    }
});

