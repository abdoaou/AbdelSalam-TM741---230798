from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

ROOT = Path(r"c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\make the repo")
OUT = ROOT / "MindBalance-Full-Test-Results.docx"
TXT = ROOT / "MindBalance-Full-Test-Results.txt"
LOGO = ROOT / "_extract" / "aou_logo_final.png"
BROWN = RGBColor(0x5A, 0x46, 0x35)
GREEN = RGBColor(0x1F, 0x6B, 0x3A)
AMBER = RGBColor(0x8A, 0x5A, 0x00)
RED = RGBColor(0x8B, 0x1E, 0x1E)

CASES = [
    ("S1", "API health", "Pass", "GET http://localhost:5000/api/health returned HTTP 200 with success true and Server is running."),
    ("S2", "Sam health", "Pass", "GET http://127.0.0.1:7861/health returned HTTP 200, success true, backend llama_cpp. Sam was restarted after N3 and health was confirmed again."),
    ("S3", "Website home", "Pass", "http://localhost:5500/Home.html returned HTTP 200. The home page loaded with Sign In and public navigation."),
    ("S4", "Seed catalogue", "Pass", "Breathing API returned 6 techniques, yoga API returned 4 levels, and the directory returned HTTP 200. Browser: breathing.html showed 6 techniques and Box Breathing practice opened; yoga.html showed 4 levels; TherapySession.html opened."),
    ("V1", "Public pages", "Pass with known limit", "Home, Therapy, Approach, Contact, breathing, yoga, and index.html opened without sign-in. Sending a message on the public AI Guide page failed with: Unexpected token '<', \"<!DOCTYPE \"... is not valid JSON. The static server on port 5500 does not provide /chat. Patient check-in is the Sam path."),
    ("V2", "Directory filter", "Pass", "Directory filter API returned HTTP 200. After approval, TherapySession.html listed FullTest Therapist and Ban Therapist. Pending, rejected, and later the pending UI therapist did not appear as public directory cards."),
    ("V3", "Protected pages redirect", "Pass", "While signed out, client.html, care.html, checkin.html, and therapist.html redirected to Home.html. Signed-out admin.html showed: Please sign in with a Content Helper (admin) account. The dashboard stayed hidden."),
    ("V4", "Patient registration", "Pass", "New patient registration returned HTTP 201, UserID 2. The same email again returned HTTP 409 Email already registered. Later UI sign-in of that patient opened client.html."),
    ("V5", "Therapist registration", "Pass", "therapist-register.html opened with the required fields and uploads. API registration returned HTTP 201, UserID 4, waitingRoom true. The pending therapist did not appear in the public directory until approval."),
    ("A1", "Valid and invalid login", "Pass", "UI: existing patient aitest.20261223143821 opened client.html with Welcome, AiTestPatient. Sign Out returned to Home.html. Wrong password stayed on Home.html, showed Invalid email or password, and did not store a token. API: good login 200, bad login 401."),
    ("A2", "Role home pages", "Pass", "Patient opened client.html. Pending therapist opened waiting-room.html. Approved therapist opened therapist.html with Welcome, FullTest Therapist. Content Helper opened admin.html."),
    ("A3", "Password reset", "Pass", "API ran in Development. Reset code was shown. Reset returned HTTP 200 and login with the new password returned HTTP 200. Reset account: reset.fulltest.20261224035116, password changed to NewTest99."),
    ("A4", "Profile settings", "Pass", "API saved FullTest Patient Updated. UI settings.html then saved FullTest Patient Reloaded, showed Profile updated successfully, and kept that name after reload. The name was then restored to FullTest Patient Updated."),
    ("P1", "Client home", "Pass", "client.html showed Welcome, FullTestPatient and cards for intake, check-in, find therapist, booking, payments, mood, journal, homework, library, community, and settings."),
    ("P2", "Intake", "Pass", "Intake save and get returned HTTP 200 with goals Sleep better. Opening intake.html again showed Sleep better, Exam stress, English, and budget 50."),
    ("P3", "Matches and directory", "Pass", "After approval, matches returned 2 therapists including FullTest Therapist. TherapySession.html showed Book and Chat on approved cards. Show my matches loaded for the signed-in patient."),
    ("P4", "Mood, journal, library, notifications", "Pass", "Mood 200, journal 200, library 4 items, notifications 200. care.html listed mood, journal, homework, reminder, and the four library items."),
    ("P5", "Booking", "Pass", "Appointment 2 was booked on slot 2. care.html listed the video appointment and a reminder for 12/25/2026."),
    ("P6", "Demo payment", "Pass", "HTTP 200. Message: Payment recorded (demo checkout). No real card was charged."),
    ("P7", "Join session", "Pass", "Join API returned video room MindBalance-4-a7790766e6. session.html?id=2 opened a video session and loaded the meeting frame."),
    ("P8", "Cancel appointment", "Pass", "Second booking cancelled with HTTP 200. Slot 3 became free again. Database: appointment 3 status cancelled."),
    ("P9", "Review a therapist", "Pass", "Review returned HTTP 200. TherapySession.html showed Rating: 5 (1) and the comment Helpful academic test review."),
    ("P10", "Homework", "Pass", "Homework list and complete returned HTTP 200. care.html showed Practice box breathing for 5 minutes as completed. Database status: completed."),
    ("P11", "Private chat", "Pass", "Thread 2 opened. Message send and report returned HTTP 200. chat.html opened private 1-to-1 chat. After the later P12 block of therapist 4, the same chat page showed Chat is blocked."),
    ("P12", "Community", "Pass", "3 seeded rooms loaded, later 4 rooms including Full Test Support. Send and report returned HTTP 200. Patient create-group API returned 403. Patient community.html had no Create group button. Block of therapist 4 returned 200."),
    ("P13", "Sam check-in", "Pass", "checkin.html showed the research-prototype notice and 988. Begin without consent showed: Please confirm the note above before beginning. API start, message, and end returned HTTP 200. Sam replied: Hi, I'm Sam — a research prototype..."),
    ("P14", "Patient cannot open other roles", "Pass", "While signed in as Patient, therapist.html and admin.html both returned the browser to client.html."),
    ("T1", "Pending waiting room", "Pass", "Pending login returned HTTP 200 with approval Pending. Workspace API returned 403. UI login of pending.ui.2026122404 opened waiting-room.html. Opening therapist.html sent the pending therapist back to the waiting room."),
    ("T2", "Rejected therapist cannot sign in", "Pass", "Spare therapist UserID 5 was rejected. Login returned HTTP 401: Therapist application rejected: Academic reject test."),
    ("T3", "Publish availability", "Pass", "Two slots were saved, IDs 2 and 3. Therapist workspace later showed one booked slot and one open slot."),
    ("T4", "Clients and progress", "Pass", "Clients API returned the booked patient. Progress returned HTTP 200. Therapist UI listed FullTest Patient Updated, ID 2, last mood 7. Progress opened Mood history: 7."),
    ("T5", "Session note", "Pass", "Private note save returned HTTP 200."),
    ("T6", "Assign homework", "Pass", "Homework 2 was assigned with HTTP 200 and later appeared on the patient Homework panel."),
    ("T7", "Earnings and chat", "Pass", "Earnings and chat returned HTTP 200. Therapist workspace showed Total earned $40.00, Pending payout $32.00, Platform fee $8.00."),
    ("T8", "Pre-exam brief", "Pass", "Linked brief returned HTTP 200. Unlinked brief returned 403. client-brief.html?client=2 opened and stated that percentages are criteria coverage, not a diagnostic probability."),
    ("T9", "Support group and hide message", "Pass", "Therapist created a psychologist-led group and hid a message, both HTTP 200. Community UI showed Full Test Support and the Hide selected (moderator) action."),
    ("T10", "Join session", "Pass", "Therapist appointment list returned HTTP 200 and included the booked appointment. session.html?id=2 opened the same video meeting frame for the therapist."),
    ("C1", "Admin gate", "Pass", "Signed-out admin.html asked for a Content Helper sign-in. Patient was sent to client.html. Therapist was sent to therapist.html."),
    ("C2", "Statistics and therapist list", "Pass", "Stats and pending list returned HTTP 200. Admin UI showed 4 total therapists, 1 pending, 2 approved, 1 rejected, 0 banned, 0 deleted, 3 patients, and filters for pending, approved, rejected, banned, and deleted."),
    ("C3", "Approve therapist", "Pass", "Approval returned HTTP 200. Therapist login then showed Approved and the therapist appeared in the public directory. UI login opened therapist.html."),
    ("C4", "Ban, unban, delete, restore", "Pass", "Ban login 401, unban login 200, delete login 401, restore login 200. Ban Therapist was restored to Approved."),
    ("C5", "Chat reports and hide", "Pass", "Admin reports API returned HTTP 200 with 2 reports. Chat Reports tab listed Academic community report and Academic report test."),
    ("C6", "Breathing content", "Pass", "Create 201, edit 200, delete 200. Delete is a deactivate: Full Test Breath 20261224035116 edited remains in the admin list with IsActive 0. Public breathing list returned to 6 active techniques."),
    ("C7", "Yoga content", "Pass", "Create 201, edit 200, delete 200. Delete is a deactivate: Full Test Yoga 20261224035116 edited remains with IsActive 0. Public yoga list returned to 4 active levels."),
    ("N1", "No token", "Pass", "Unauthenticated check-in and mood returned HTTP 401. Signed-out care.html and checkin.html redirected to Home.html and did not show private data."),
    ("N2", "Wrong role API actions", "Pass", "Patient approve returned HTTP 403. Unlinked therapist brief returned 403."),
    ("N3", "Check-in without Sam", "Pass", "Sam was stopped. Check-in returned HTTP 503. AiCheckInReports stayed at 2 rows. Sam was started again with llama_cpp."),
    ("N4", "Duplicate booking", "Pass", "Second booking of the same slot returned HTTP 400: Please choose an available slot."),
    ("N5", "Short password", "Pass", "Registration with a short password returned HTTP 400: Password must be between 6 and 128 characters."),
    ("DB-tables", "Required tables", "Pass", "All 24 expected tables were present, including Users, UserSessions, PasswordResetTokens, BreathingTechniques, YogaLevels, IntakeProfiles, Appointments, Payments, MoodEntries, JournalEntries, HomeworkAssignments, ChatReports, SessionNotes, Notifications, and AiCheckInReports."),
    ("DB-rows", "Rows after functional tests", "Pass", "Users 8 after the extra pending UI therapist. Intake 1. Appointments 2 (scheduled and cancelled). Payments 1. Mood 1. Journal 1. Homework 1 completed. AiCheckInReports: patient 1 session 1 risk low; patient 2 session 1 risk low."),
    ("DB-sessions", "UserSessions after login", "Known issue", "dbo.UserSessions count stayed 0 after successful logins. Login still worked because the browser keeps the JWT. This matches the known defect in the test plan."),
    ("PYTEST", "Sam automated tests", "Pass", "pytest tests -q finished with 36 passed, 1 xfailed, 19 warnings in 7.32s. The xfailed test is the expected fresh-set crisis-recall check."),
]


def set_run_font(run, name="Calibri", size=11, bold=False, italic=False, color=None):
    run.font.name = name
    run._element.rPr.rFonts.set(qn("w:eastAsia"), name)
    run.font.size = Pt(size)
    run.bold = bold
    run.italic = italic
    if color is not None:
        run.font.color.rgb = color


def add_p(doc, text, *, size=11, bold=False, italic=False, align="left", space_after=8, color=None):
    p = doc.add_paragraph()
    p.paragraph_format.space_after = Pt(space_after)
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.line_spacing = 1.08
    if align == "center":
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = p.add_run(text)
    set_run_font(run, size=size, bold=bold, italic=italic, color=color)
    return p


def add_h(doc, text, level=1):
    p = doc.add_paragraph()
    p.paragraph_format.space_before = Pt(14 if level == 1 else 10)
    p.paragraph_format.space_after = Pt(6)
    run = p.add_run(text)
    set_run_font(run, size=16 if level == 1 else 13, bold=True, color=BROWN)
    return p


def add_bullet(doc, text):
    p = doc.add_paragraph(style="List Bullet")
    p.clear()
    p.paragraph_format.space_after = Pt(3)
    run = p.add_run(text)
    set_run_font(run)
    return p


def shade(cell, fill):
    tc = cell._tc
    tcPr = tc.get_or_add_tcPr()
    shd = tcPr.makeelement(qn("w:shd"), {qn("w:fill"): fill, qn("w:val"): "clear"})
    tcPr.append(shd)


def status_color(status):
    if status == "Pass":
        return GREEN
    if status.startswith("Pass"):
        return AMBER
    if status == "Known issue":
        return AMBER
    return RED


def add_table(doc, headers, rows):
    table = doc.add_table(rows=1 + len(rows), cols=len(headers))
    table.style = "Table Grid"
    for i, header in enumerate(headers):
        cell = table.rows[0].cells[i]
        cell.text = ""
        run = cell.paragraphs[0].add_run(header)
        set_run_font(run, size=10, bold=True)
        shade(cell, "F3EBE3")
    for r, row in enumerate(rows, start=1):
        for c, value in enumerate(row):
            cell = table.rows[r].cells[c]
            cell.text = ""
            run = cell.paragraphs[0].add_run(str(value))
            color = status_color(str(value)) if c == 2 and headers[c] == "Result" else None
            set_run_font(run, size=9, bold=(c == 2), color=color)
    doc.add_paragraph()
    return table


def counts(prefix=None, ids=None):
    selected = CASES
    if ids:
        selected = [c for c in CASES if c[0] in ids]
    elif prefix:
        selected = [c for c in CASES if c[0].startswith(prefix)]
    passed = sum(1 for c in selected if c[2] == "Pass")
    known = sum(1 for c in selected if c[2] != "Pass" and c[2] != "Fail")
    failed = sum(1 for c in selected if c[2] == "Fail")
    return passed, failed, known, len(selected)


def main():
    doc = Document()
    section = doc.sections[0]
    section.top_margin = Cm(1.7)
    section.bottom_margin = Cm(1.7)
    section.left_margin = Cm(1.6)
    section.right_margin = Cm(1.6)
    style = doc.styles["Normal"]
    style.font.name = "Calibri"
    style.font.size = Pt(11)

    if LOGO.exists():
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.add_run().add_picture(str(LOGO), height=Cm(1.6))

    add_p(doc, "MindBalance", size=22, bold=True, align="center", space_after=2, color=BROWN)
    add_p(doc, "Full Project Test Results", size=16, align="center", space_after=2)
    add_p(doc, "TM471-II Final Project", size=12, align="center", space_after=2)
    add_p(doc, "Abdo Sekran", size=12, align="center", space_after=2)
    add_p(doc, "Supervisor: Dr Khouloud Samrouth", size=11, align="center", space_after=2)
    add_p(doc, "Test date: 24 December 2026", size=11, align="center", space_after=10)

    add_h(doc, "1. Overall result")
    add_p(doc, "Overall result: Pass with known issues.", bold=True)
    add_p(doc, "Every functional case in MindBalance-Full-Test-Plan.docx was executed against the live local stack. No functional case failed. Two items are recorded as known issues or known limits: the public AI Guide page cannot call /chat on the static server, and dbo.UserSessions stays empty after login.")
    add_p(doc, "Services used: SQL Server Express localhost\\SQLEXPRESS, database MindBalanceDB; API http://localhost:5000 in Development; website http://localhost:5500; Sam http://127.0.0.1:7861 with backend llama_cpp.")

    add_h(doc, "2. Results summary")
    summary_rows = []
    groups = [
        ("Smoke", ["S1", "S2", "S3", "S4"]),
        ("Visitor", ["V1", "V2", "V3", "V4", "V5"]),
        ("Auth and profile", ["A1", "A2", "A3", "A4"]),
        ("Patient", [f"P{i}" for i in range(1, 15)]),
        ("Therapist", [f"T{i}" for i in range(1, 11)]),
        ("Admin", [f"C{i}" for i in range(1, 8)]),
        ("Security", [f"N{i}" for i in range(1, 6)]),
        ("Database", ["DB-tables", "DB-rows", "DB-sessions"]),
        ("Sam pytest", ["PYTEST"]),
    ]
    for name, ids in groups:
        passed, failed, known, total = counts(ids=ids)
        note = ""
        if known:
            note = f"{known} known issue or known limit"
        summary_rows.append([name, ", ".join(ids) if len(ids) <= 6 else f"{ids[0]}-{ids[-1]}", str(passed), str(failed), note or "All passed"])
    add_table(doc, ["Area", "Cases", "Pass", "Fail", "Notes"], summary_rows)

    total_pass = sum(1 for c in CASES if c[2] == "Pass")
    total_known = sum(1 for c in CASES if c[2] != "Pass")
    add_p(doc, f"Recorded outcomes: {len(CASES)}. Pass: {total_pass}. Fail: 0. Known issue or known limit: {total_known}.")

    add_h(doc, "3. Test accounts used")
    add_table(
        doc,
        ["Account", "UserID", "Email", "Final status"],
        [
            ["Existing patient", "1", "aitest.20261223143821@mindbalance.local", "Patient / Approved"],
            ["Full-test patient", "2", "patient.fulltest.20261224035116@mindbalance.local", "Patient / Approved"],
            ["Reset patient", "3", "reset.fulltest.20261224035116@mindbalance.local", "Patient / Approved"],
            ["Approved therapist", "4", "therapist.fulltest.20261224035116@mindbalance.local", "Therapist / Approved"],
            ["Rejected therapist", "5", "spare.therapist.20261224035116@mindbalance.local", "Therapist / Rejected"],
            ["Content Helper", "6", "admin.fulltest.20261224035116@mindbalance.local", "Content Helper / Approved"],
            ["Ban/restore therapist", "7", "ban.therapist.20261224035116@mindbalance.local", "Therapist / Approved"],
            ["Pending UI therapist", "8", "pending.ui.2026122404@mindbalance.local", "Therapist / Pending"],
        ],
    )
    add_p(doc, "Passwords used in this run: Test1234, except the reset patient which was changed to NewTest99. JWT tokens are omitted from this file.")

    add_h(doc, "4. Case results")
    add_table(doc, ["ID", "Case", "Result", "Evidence"], [[c[0], c[1], c[2], c[3]] for c in CASES])

    add_h(doc, "5. Known issues and limits recorded")
    for item in [
        "Public AI Guide (index.html) posts to /chat on port 5500. The static server returns HTML, so the page shows a JSON parse error. Patient check-in through Sam passed.",
        "dbo.UserSessions stayed empty after login. Sign-in still worked through the JWT stored in the browser.",
        "Payment is a demonstration record. No card processor is contacted.",
        "Sam is a local research prototype. A fluent reply is not a clinical result.",
        "Password reset showed the 6-digit code because the API ran in Development.",
        "Content Helper was created by changing UserType in SQL Server.",
        "Admin delete of breathing and yoga content deactivates the row. The public pages hide inactive items.",
        "Video sessions use an external meeting frame at meet.jit.si.",
        "After the community block test, private chat with therapist 4 showed Chat is blocked.",
    ]:
        add_bullet(doc, item)

    add_h(doc, "6. Database snapshot after testing")
    add_bullet(doc, "Tables: 24 present, none missing.")
    add_bullet(doc, "Users: 8 rows, listed in section 3.")
    add_bullet(doc, "IntakeProfiles: 1. Appointments: 2 and 3. Payments: 1. MoodEntries: 1. JournalEntries: 1.")
    add_bullet(doc, "HomeworkAssignments: HomeworkID 2, client 2, status completed.")
    add_bullet(doc, "AiCheckInReports: PatientID 1 and PatientID 2, both risk low.")
    add_bullet(doc, "UserSessions: 0.")
    add_bullet(doc, "BreathingTechniques: 6 active seed rows plus 1 inactive test row. YogaLevels: 4 active seed rows plus 1 inactive test row.")

    add_p(doc, "Tester: Abdo Sekran", space_after=2)
    add_p(doc, "Build / folder: FinaleYearProject-V2")

    doc.save(OUT)

    lines = [
        "MindBalance Full Project Test Results",
        "TM471-II Final Project",
        "Abdo Sekran",
        "Test date: 24 December 2026",
        "",
        "Overall result: Pass with known issues.",
        f"Recorded outcomes: {len(CASES)}. Pass: {total_pass}. Fail: 0. Known issue or known limit: {total_known}.",
        "",
        "Services: SQL Server Express localhost\\SQLEXPRESS / MindBalanceDB; API http://localhost:5000 Development; website http://localhost:5500; Sam http://127.0.0.1:7861 llama_cpp.",
        "",
        "CASE RESULTS",
    ]
    for case_id, title, status, detail in CASES:
        lines.append(f"{case_id} | {title} | {status}")
        lines.append(f"  {detail}")
        lines.append("")
    lines.extend([
        "KNOWN ISSUES AND LIMITS",
        "- Public AI Guide /chat is not available on the static server.",
        "- UserSessions stayed empty after login.",
        "- Payment is demo only.",
        "- Sam is a research prototype.",
        "- Password reset code is shown only in Development.",
        "- Content Helper accounts are created in SQL Server.",
        "- Breathing and yoga delete deactivates the row.",
        "",
        "JWT tokens are omitted from this file.",
    ])
    TXT.write_text("\n".join(lines), encoding="utf-8")
    print(f"Saved {OUT}")
    print(f"Saved {TXT}")


if __name__ == "__main__":
    main()
