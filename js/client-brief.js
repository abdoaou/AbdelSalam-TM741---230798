(function () {
  if (!requireRole(["Therapist"])) return;

  const params = new URLSearchParams(location.search);
  const hashParams = new URLSearchParams(String(location.hash || "").replace(/^#/, ""));
  const clientId = Number(params.get("client") || hashParams.get("client") || sessionStorage.getItem("briefClientId") || 0);
  if (clientId) sessionStorage.setItem("briefClientId", String(clientId));
  const body = document.getElementById("briefBody");
  const errorEl = document.getElementById("briefError");

  function escapeHtml(value) {
    return String(value ?? "")
      .replaceAll("&", "&amp;")
      .replaceAll("<", "&lt;")
      .replaceAll(">", "&gt;")
      .replaceAll('"', "&quot;");
  }

  function list(items) {
    if (!items || !items.length) return "<p class=\"tp-meta\">None noted.</p>";
    return `<ul class="brief-list">${items.map((item) => `<li>${escapeHtml(item)}</li>`).join("")}</ul>`;
  }

  if (!clientId) {
    errorEl.textContent = "Choose a client from the therapist workspace.";
    body.innerHTML = "";
    return;
  }

  careFetch("/checkin/brief/" + clientId).then((result) => {
    const data = result.data || {};
    document.getElementById("briefTitle").textContent = (data.clientName || "Client") + " pre-exam brief";

    if (!data.hasBrief) {
      body.innerHTML = `<h2>No check-in yet</h2><p class="tp-lead">This client has not completed a Sam check-in. You can still begin the session and gather history directly.</p>`;
      return;
    }

    const report = data.report || {};
    const impressions = report.provisional_impressions || report.provisionalImpressions || [];
    const rows = impressions.map((imp) => `
      <tr>
        <td>${escapeHtml(imp.condition)}</td>
        <td>${escapeHtml(imp.criteria_met ?? imp.criteriaMet)} / ${escapeHtml(imp.criteria_required ?? imp.criteriaRequired)}</td>
        <td>${escapeHtml(imp.criteria_match_pct ?? imp.criteriaMatchPct)}%</td>
        <td>${imp.duration_met || imp.durationMet ? "Yes" : "Unclear"}</td>
        <td>${imp.impairment_present || imp.impairmentPresent ? "Yes" : "Unclear"}</td>
        <td>${escapeHtml((imp.evidence || []).slice(0, 2).join(" · ") || "—")}</td>
      </tr>`).join("");

    body.innerHTML = `
      <div class="brief-meta">
        <span>Session ${escapeHtml(data.session)}</span>
        <span>Risk level: ${escapeHtml(data.riskLevel || report.risk_level || "low")}</span>
        <span>${data.completedAt ? new Date(data.completedAt).toLocaleString() : ""}</span>
      </div>
      <p class="brief-disclaimer">${escapeHtml(report.disclaimer || "Provisional research summary only. Confirm all impressions with a licensed clinician.")}</p>
      <h2>Summary</h2>
      <p>${escapeHtml(report.summary || "No summary was returned.")}</p>
      <h2>Provisional impressions</h2>
      <div class="brief-table-wrap">
        <table class="brief-table">
          <thead>
            <tr>
              <th>Area discussed</th>
              <th>Criteria</th>
              <th>Coverage</th>
              <th>Duration</th>
              <th>Impairment</th>
              <th>Evidence</th>
            </tr>
          </thead>
          <tbody>${rows || `<tr><td colspan="6">No impressions recorded.</td></tr>`}</tbody>
        </table>
      </div>
      <h2>Themes</h2>
      ${list(report.themes)}
      <h2>Suggested focus for the session</h2>
      ${list(report.next_session_focus || report.nextSessionFocus)}
      <h2>Non-medication practice ideas</h2>
      ${list(report.homework)}
    `;
  }).catch((err) => {
    errorEl.textContent = err.message || "Could not load this brief.";
    body.innerHTML = "";
  });
})();
