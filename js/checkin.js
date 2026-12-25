(function () {
  if (!requireRole(["Patient"])) return;

  const consentCard = document.getElementById("consentCard");
  const chatCard = document.getElementById("chatCard");
  const doneCard = document.getElementById("doneCard");
  const consentBox = document.getElementById("consentBox");
  const errorEl = document.getElementById("checkinError");
  const chatEl = document.getElementById("checkinChat");
  const statusEl = document.getElementById("checkinStatus");
  const messageEl = document.getElementById("checkinMessage");
  const startBtn = document.getElementById("startCheckinBtn");
  const sendBtn = document.getElementById("sendCheckinBtn");
  const endBtn = document.getElementById("endCheckinBtn");

  let transcript = [];

  function setBusy(busy, label) {
    startBtn.disabled = busy;
    sendBtn.disabled = busy;
    endBtn.disabled = busy;
    messageEl.disabled = busy;
    statusEl.textContent = label || (busy ? "Sam is writing a reply..." : "Sam is ready.");
  }

  function bubbleHtml(item) {
    const isUser = item.role === "user";
    const who = isUser ? "You" : "Sam";
    return `<div class="checkin-bubble ${isUser ? "user" : "sam"}"><span class="checkin-who">${who}</span><div class="checkin-text">${escapeHtml(item.content || "")}</div></div>`;
  }

  function typingHtml() {
    return `<div class="checkin-bubble sam checkin-typing-bubble" aria-live="polite"><span class="checkin-who">Sam</span><div class="checkin-typing"><span>Sam is writing a reply</span><span class="checkin-dots" aria-hidden="true"><span></span><span></span><span></span></span></div></div>`;
  }

  function renderTranscript(items, options) {
    const pendingUser = options && options.pendingUser;
    const typing = options && options.typing;
    const rows = [...(items || [])];
    if (pendingUser) rows.push({ role: "user", content: pendingUser });
    chatEl.innerHTML = rows.map(bubbleHtml).join("") + (typing ? typingHtml() : "");
    chatEl.scrollTop = chatEl.scrollHeight;
  }

  function escapeHtml(value) {
    return String(value)
      .replaceAll("&", "&amp;")
      .replaceAll("<", "&lt;")
      .replaceAll(">", "&gt;")
      .replaceAll('"', "&quot;");
  }

  function showChat() {
    consentCard.hidden = true;
    doneCard.hidden = true;
    chatCard.hidden = false;
  }

  async function startCheckin() {
    errorEl.textContent = "";
    if (!consentBox.checked) {
      errorEl.textContent = "Please confirm the note above before beginning.";
      return;
    }
    setBusy(true, "Sam is writing a reply...");
    showChat();
    renderTranscript([], { typing: true });
    try {
      const result = await careFetch("/checkin/start", { method: "POST", body: "{}" });
      transcript = result.data.transcript || [{ role: "assistant", content: result.data.reply }];
      renderTranscript(transcript);
      messageEl.focus();
    } catch (err) {
      chatCard.hidden = true;
      consentCard.hidden = false;
      errorEl.textContent = err.message || "Could not start the check-in.";
    } finally {
      setBusy(false);
    }
  }

  startBtn.addEventListener("click", startCheckin);

  document.getElementById("checkinForm").addEventListener("submit", async (event) => {
    event.preventDefault();
    const message = messageEl.value.trim();
    if (!message) return;
    messageEl.value = "";
    setBusy(true, "Sam is writing a reply...");
    renderTranscript(transcript, { pendingUser: message, typing: true });
    try {
      const result = await careFetch("/checkin/message", {
        method: "POST",
        body: JSON.stringify({ message })
      });
      transcript = result.data.transcript || transcript.concat([
        { role: "user", content: message },
        { role: "assistant", content: result.data.reply || "" }
      ]);
      renderTranscript(transcript);
      setBusy(false, result.data.crisis
        ? "Please use the crisis resources above if you need immediate support."
        : "Sam is ready.");
    } catch (err) {
      transcript = transcript.concat([{ role: "user", content: message }]);
      renderTranscript(transcript);
      setBusy(false, err.message || "Could not send that message.");
    } finally {
      messageEl.focus();
    }
  });

  const endOverlay = document.getElementById("checkinEndOverlay");
  const endTitle = document.getElementById("checkinEndTitle");
  const endText = document.getElementById("checkinEndText");

  function wait(ms) {
    return new Promise((resolve) => setTimeout(resolve, ms));
  }

  function showEndOverlay() {
    endOverlay.hidden = false;
    endOverlay.classList.remove("is-saved", "is-leaving");
    endTitle.textContent = "Saving your check-in";
    endText.textContent = "Sam is preparing the private brief for your therapist.";
  }

  function hideEndOverlay() {
    endOverlay.hidden = true;
    endOverlay.classList.remove("is-saved", "is-leaving");
  }

  function goHome() {
    const home = typeof portalHome === "function" ? portalHome() : "client.html";
    window.location.href = home + (home.includes("?") ? "&" : "?") + "v=checkin-bg";
  }

  endBtn.addEventListener("click", async () => {
    const MAX_MS = 2500;
    setBusy(true, "Preparing the therapist brief...");
    showEndOverlay();
    const started = Date.now();
    sessionStorage.setItem("checkinSavePending", String(started));

    const saveWork = careFetch("/checkin/end", {
      method: "POST",
      body: "{}",
      keepalive: true
    }).then((result) => {
      sessionStorage.removeItem("checkinSavePending");
      return { ok: true, result };
    }).catch((err) => ({ ok: false, err }));

    const winner = await Promise.race([
      saveWork,
      wait(MAX_MS).then(() => ({ timeout: true }))
    ]);

    if (winner.timeout) {
      goHome();
      return;
    }

    if (!winner.ok) {
      sessionStorage.removeItem("checkinSavePending");
      sessionStorage.removeItem("checkinSaveError");
      hideEndOverlay();
      const message = (winner.err && winner.err.message) || "Could not finish the check-in.";
      statusEl.textContent = message;
      setBusy(false, message);
      return;
    }

    endOverlay.classList.add("is-saved");
    endTitle.textContent = "Check-in saved";
    endText.textContent = winner.result.message || "Your therapist can review the brief before the session.";
    const remaining = MAX_MS - (Date.now() - started);
    if (remaining > 350) await wait(Math.min(700, remaining - 280));
    endOverlay.classList.add("is-leaving");
    const fadeMs = Math.max(0, Math.min(280, MAX_MS - (Date.now() - started)));
    if (fadeMs) await wait(fadeMs);
    goHome();
  });

  careFetch("/checkin/status").then((result) => {
    const active = result.data && result.data.active;
    if (active && active.active && Array.isArray(active.transcript) && active.transcript.length) {
      consentBox.checked = true;
      transcript = active.transcript;
      renderTranscript(transcript);
      showChat();
    }
  }).catch(() => {});
})();
