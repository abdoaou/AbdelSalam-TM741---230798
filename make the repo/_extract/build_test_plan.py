from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

ROOT = Path(r"c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\make the repo")
OUT = ROOT / "MindBalance-Full-Test-Plan.docx"
LOGO = ROOT / "_extract" / "aou_logo_final.png"
BROWN = RGBColor(0x5A, 0x46, 0x35)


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


def add_table(doc, headers, rows, header_fill="F3EBE3"):
    table = doc.add_table(rows=1 + len(rows), cols=len(headers))
    table.style = "Table Grid"
    for i, header in enumerate(headers):
        cell = table.rows[0].cells[i]
        cell.text = ""
        run = cell.paragraphs[0].add_run(header)
        set_run_font(run, size=10, bold=True)
        shade(cell, header_fill)
    for r, row in enumerate(rows, start=1):
        for c, value in enumerate(row):
            cell = table.rows[r].cells[c]
            cell.text = ""
            run = cell.paragraphs[0].add_run(str(value))
            set_run_font(run, size=10)
    doc.add_paragraph()
    return table


def add_case(doc, case_id, title, role, steps, expected):
    add_h(doc, f"{case_id}  {title}", level=2)
    add_p(doc, f"Role: {role}", bold=True, space_after=4)
    add_p(doc, "Steps:", bold=True, space_after=3)
    for i, step in enumerate(steps, start=1):
        add_bullet(doc, f"{i}. {step}")
    add_p(doc, "Expected result: " + expected, space_after=4)
    add_p(doc, "Result:  Pass    /    Fail          Notes: _______________________________", italic=True)


def main():
    doc = Document()
    section = doc.sections[0]
    section.top_margin = Cm(1.7)
    section.bottom_margin = Cm(1.7)
    section.left_margin = Cm(1.8)
    section.right_margin = Cm(1.8)
    style = doc.styles["Normal"]
    style.font.name = "Calibri"
    style.font.size = Pt(11)

    if LOGO.exists():
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.add_run().add_picture(str(LOGO), height=Cm(1.6))

    add_p(doc, "MindBalance", size=22, bold=True, align="center", space_after=2, color=BROWN)
    add_p(doc, "Full Project Test Plan", size=16, align="center", space_after=2)
    add_p(doc, "TM471-II Final Project", size=12, align="center", space_after=2)
    add_p(doc, "Abdo Sekran", size=12, align="center", space_after=2)
    add_p(doc, "Supervisor: Dr Khouloud Samrouth", size=11, align="center", space_after=2)
    add_p(doc, "Academic Year 25-26", size=11, align="center", space_after=10)

    add_h(doc, "1. How to use this document")
    add_p(doc, "Use this plan to test the whole MindBalance project by hand. Follow the sections in order. Later tests need accounts, slots, and a finished check-in created earlier. After each case, mark Pass or Fail and write a short note if something differs.")
    add_p(doc, "Use fictional test data only. Do not enter real personal distress, real licence numbers, or real payment details. Sam is a research prototype. It does not diagnose or replace a clinician.")
    add_p(doc, "Tester name: ______________________    Date: ______________    Build / folder: FinaleYearProject-V2")

    add_h(doc, "2. What must be running")
    add_table(
        doc,
        ["Service", "Address", "How to confirm"],
        [
            ["SQL Server Express", r"localhost\SQLEXPRESS", "Database MindBalanceDB opens"],
            ["MindBalance API", "http://localhost:5000", "http://localhost:5000/api/health returns success"],
            ["Website", "http://localhost:5500/Home.html", "Home page loads"],
            ["Sam check-in", "http://127.0.0.1:7861/health", "JSON shows success and a backend name"],
        ],
    )
    add_p(doc, "If a service is stopped, start it before testing:")
    add_bullet(doc, r"API: open MindBalance.Api and run the project so it listens on http://localhost:5000. For the password-reset test, start the API in Development so the 6-digit code can appear on screen.")
    add_bullet(doc, r"Website: from FinaleYearProject-V2 run a static server on port 5500, for example python -m http.server 5500.")
    add_bullet(doc, r"Sam: from therapi-AI(V2) start app\api_server.py on 127.0.0.1:7861 with the llama_cpp backend and the two GGUF files.")
    add_p(doc, "Open the website only through http://localhost:5500. The pages call the API at http://localhost:5000/api.")

    add_h(doc, "3. Test accounts")
    add_p(doc, "The public register form creates Patient accounts only. Therapist accounts are created on therapist-register.html. A Content Helper account is not created by the website; promote a registered patient in SQL Server, then sign in again.")
    add_table(
        doc,
        ["Account", "How to get it", "Suggested login"],
        [
            ["Existing patient", "Already in the database from earlier testing", "aitest.20261223143821@mindbalance.local / Test1234"],
            ["New patient", "Register on Home.html", "Write the email and password you choose"],
            ["Pending therapist", "Register on therapist-register.html", "Write the email and password you choose"],
            ["Approved therapist", "Admin approves the pending therapist", "Same therapist login after approval"],
            ["Content Helper", "Register a patient, then run the SQL in section 4", "That patient email, after role change"],
        ],
    )
    add_p(doc, "Keep a note of every UserID. Booking, homework, notes, chat, and the therapist brief all use those IDs.")

    add_h(doc, "4. Create the Content Helper account")
    add_p(doc, "Register a new patient first. Then run this in SQL Server Management Studio or sqlcmd, using that email:")
    add_p(doc, "UPDATE dbo.Users SET UserType = N'Content Helper', ApprovalStatus = N'Approved' WHERE Email = N'your.admin.email@example.com';", italic=True)
    add_p(doc, "Sign out, then sign in again. The account should open admin.html. If the old Patient role is still stored in the browser, clear localStorage or use a private window.")

    add_h(doc, "5. Suggested test order")
    for item in [
        "Smoke checks: health, home page, catalogue counts.",
        "Visitor pages and registration.",
        "Patient login, intake, self-care, booking, payment, check-in.",
        "Therapist registration, waiting room, approval, workspace.",
        "Admin dashboard, content, reports.",
        "Role blocking and security checks.",
        "Database checks and Sam automated tests.",
    ]:
        add_bullet(doc, item)

    add_h(doc, "6. Smoke tests")
    add_case(
        doc, "S1", "API health", "Any",
        ["Open http://localhost:5000/api/health."],
        "The response contains success true and Server is running.",
    )
    add_case(
        doc, "S2", "Sam health", "Any",
        ["Open http://127.0.0.1:7861/health."],
        "The response contains success true. For the full AI path, backend should be llama_cpp.",
    )
    add_case(
        doc, "S3", "Website home", "Visitor",
        ["Open http://localhost:5500/Home.html."],
        "The MindBalance home page loads, with Sign In and public navigation.",
    )
    add_case(
        doc, "S4", "Seed catalogue", "Visitor",
        [
            "Open breathing.html and confirm techniques load from the API.",
            "Open yoga.html and confirm levels load.",
            "Open TherapySession.html and confirm the directory page loads.",
        ],
        "Breathing shows the seeded techniques, yoga shows the seeded levels, and the directory page opens without a server error.",
    )

    add_h(doc, "7. Visitor tests")
    add_case(
        doc, "V1", "Public pages", "Visitor",
        [
            "From the header open Home, Therapy, Approach, and Contact.",
            "Open breathing.html and start one technique, then go back.",
            "Open yoga.html and open one level.",
            "Open index.html, the public AI Guide page.",
        ],
        "Public pages open without sign-in. Breathing and yoga content is visible. If the AI Guide cannot reach a /chat service on port 5500, record that as a known limit of that page. The patient check-in is the Sam path.",
    )
    add_case(
        doc, "V2", "Directory filter", "Visitor",
        [
            "Open TherapySession.html.",
            "Filter by language, gender, or maximum price.",
        ],
        "The directory refreshes. If no therapist is approved yet, the list can be empty. After approval, only approved therapists appear.",
    )
    add_case(
        doc, "V3", "Protected pages redirect", "Visitor",
        [
            "While signed out, open client.html, care.html, checkin.html, therapist.html, and admin.html.",
        ],
        "Patient and therapist pages send you to Home.html. Admin asks for a Content Helper sign-in or redirects.",
    )
    add_case(
        doc, "V4", "Patient registration", "Visitor",
        [
            "Open Sign In, switch to Register.",
            "Register with a new email, a password of at least 6 characters, and role Patient.",
            "Try the same email again.",
        ],
        "The first registration succeeds and opens the client portal. The second registration is rejected because the email already exists.",
    )
    add_case(
        doc, "V5", "Therapist registration", "Visitor",
        [
            "Open therapist-register.html.",
            "Complete the required fields: name, email, password, phone, specialization, experience, languages, price, licence number, bio of at least 20 characters.",
            "Upload a degree document and a licence file. Any small PDF or image is enough for this academic test.",
            "Submit the form.",
        ],
        "The account is created as Pending and the waiting room opens. The therapist does not appear in the public directory yet.",
    )

    add_h(doc, "8. Sign-in, password, and profile")
    add_case(
        doc, "A1", "Valid and invalid login", "Patient",
        [
            "Sign in with the existing patient: aitest.20261223143821@mindbalance.local / Test1234.",
            "Sign out.",
            "Try the same email with a wrong password.",
        ],
        "The correct password opens client.html. The wrong password shows an error and does not sign in.",
    )
    add_case(
        doc, "A2", "Role home pages", "All signed-in roles",
        [
            "Sign in as Patient and note the landing page.",
            "Sign in as a pending therapist.",
            "Sign in as an approved therapist.",
            "Sign in as Content Helper.",
        ],
        "Patient opens client.html. Pending therapist opens waiting-room.html. Approved therapist opens therapist.html. Content Helper opens admin.html.",
    )
    add_case(
        doc, "A3", "Password reset", "Visitor",
        [
            "Start the API in Development.",
            "On the sign-in modal choose Forgot password.",
            "Enter the patient email and request a code.",
            "Enter the 6-digit code and a new password, then sign in with the new password.",
            "Change the password back if you still need the old one.",
        ],
        "In Development the reset code appears on screen. After the update, the new password works. If the API is in Production, the code is not shown; record that and skip the rest of this case.",
    )
    add_case(
        doc, "A4", "Profile settings", "Patient",
        [
            "Sign in as Patient and open settings.html.",
            "Change the full name and save.",
            "Reload the page.",
        ],
        "The new name is kept after reload.",
    )

    add_h(doc, "9. Patient tests")
    add_p(doc, "Sign in as the patient before this section. Write down the patient UserID.")
    add_case(
        doc, "P1", "Client home", "Patient",
        ["Open client.html and confirm the care cards are visible."],
        "Cards appear for intake, check-in, find therapist, booking, payments, mood, journal, homework, library, community, and settings.",
    )
    add_case(
        doc, "P2", "Intake", "Patient",
        [
            "Open intake.html.",
            "Enter goals, concerns, language, therapist gender preference, and budget.",
            "Save and see matches.",
        ],
        "The form saves and returns to client home. Opening intake again shows the saved values.",
    )
    add_case(
        doc, "P3", "Matches and directory", "Patient",
        [
            "Open TherapySession.html.",
            "Click Show my matches.",
            "Open one approved therapist card if one exists.",
        ],
        "Matches load for a signed-in patient. After a therapist is approved, Book and Chat actions appear on the card.",
    )
    add_case(
        doc, "P4", "Mood, journal, library, notifications", "Patient",
        [
            "Open care.html.",
            "Save a mood score from 1 to 10 with a short note.",
            "Save a journal title and body.",
            "Open Library and confirm the four seeded items.",
            "Check that reminders or notifications can be listed.",
        ],
        "Mood and journal entries appear in their lists. Library items load. No server error is shown.",
    )
    add_case(
        doc, "P5", "Booking", "Patient",
        [
            "Ask the approved therapist to publish a future slot first, or do T3 before this case.",
            "Open care.html, enter the therapist ID, load slots, choose a slot, and book a video, voice, or chat session.",
            "Confirm the appointment appears under My appointments.",
        ],
        "The slot can be booked once. The appointment shows as scheduled. The same slot cannot be booked again.",
    )
    add_case(
        doc, "P6", "Demo payment", "Patient",
        [
            "Open the Pay panel.",
            "Enter therapist ID, optional appointment ID, amount, and package type.",
            "Submit Pay securely (demo).",
        ],
        "The page records a demonstration payment. If an appointment ID was given, that appointment becomes paid. No real card is charged.",
    )
    add_case(
        doc, "P7", "Join session", "Patient",
        [
            "From My appointments click Join.",
        ],
        "A chat session opens private chat. A video or voice session opens the meeting frame.",
    )
    add_case(
        doc, "P8", "Cancel appointment", "Patient",
        [
            "Book a second slot if needed, then click Cancel on an appointment.",
        ],
        "The appointment is cancelled and the slot becomes free again.",
    )
    add_case(
        doc, "P9", "Review a therapist", "Patient",
        [
            "On TherapySession.html submit a rating from 1 to 5 and a short comment.",
        ],
        "The review is accepted and the rating count increases after reload.",
    )
    add_case(
        doc, "P10", "Homework", "Patient",
        [
            "After the therapist assigns homework in T6, open care.html Homework.",
            "Mark the item complete.",
        ],
        "The assigned homework is listed and can be marked complete.",
    )
    add_case(
        doc, "P11", "Private chat", "Patient",
        [
            "Open chat.html from a therapist card.",
            "Send a short message.",
            "Use Report if you want to create an admin report.",
        ],
        "The thread opens and the message appears. Report stores a chat report for the admin.",
    )
    add_case(
        doc, "P12", "Community", "Patient",
        [
            "Open community.html.",
            "Enter Anxiety Circle, Grief Support, or Stress Reset.",
            "Send a message.",
            "Click a message, then try Report and Block.",
            "Confirm the create-group form is hidden for a patient.",
        ],
        "Rooms load, the message appears, report and block work, and a patient cannot create a psychologist-led group.",
    )
    add_case(
        doc, "P13", "Sam check-in", "Patient",
        [
            "Open checkin.html.",
            "Confirm the prototype and crisis notice are visible.",
            "Try Begin check-in without ticking consent.",
            "Tick consent and begin.",
            "Send one fictional message, for example: I have been sleeping badly and feeling tense before exams.",
            "Wait for Sam to reply. Local model replies can take several seconds.",
            "Click End check-in.",
        ],
        "Consent is required. Sam replies. Ending the check-in shows that the brief was saved. If Sam is stopped, the page shows an error and does not invent a report.",
    )
    add_case(
        doc, "P14", "Patient cannot open other roles", "Patient",
        [
            "While signed in as Patient, open therapist.html and admin.html.",
        ],
        "The patient is sent back to the client portal or blocked from the admin dashboard.",
    )

    add_h(doc, "10. Therapist tests")
    add_case(
        doc, "T1", "Pending waiting room", "Pending therapist",
        [
            "Sign in with the newly registered therapist.",
            "Try to open therapist.html.",
        ],
        "Login opens waiting-room.html. The workspace stays closed until approval.",
    )
    add_case(
        doc, "T2", "Rejected therapist cannot sign in", "Admin then therapist",
        [
            "Register a second therapist, or use a spare pending account.",
            "As Content Helper, reject that therapist.",
            "Try to sign in as the rejected therapist.",
        ],
        "Login is refused with a rejection message. Skip this case if you only have one therapist account and still need it for later tests.",
    )
    add_case(
        doc, "T3", "Publish availability", "Approved therapist",
        [
            "After admin approval, sign in as the therapist.",
            "Open therapist.html.",
            "Save a future start and end time.",
        ],
        "The slot appears in Your slots and can be loaded by the patient booking form.",
    )
    add_case(
        doc, "T4", "Clients and progress", "Approved therapist",
        [
            "After the patient has booked, open Clients and progress.",
            "Click Progress for that client.",
        ],
        "The booked patient appears in the client list. Progress can be opened.",
    )
    add_case(
        doc, "T5", "Session note", "Approved therapist",
        [
            "Enter the patient UserID and a private note.",
            "Save the note.",
        ],
        "The note saves. It is not shown on the patient pages.",
    )
    add_case(
        doc, "T6", "Assign homework", "Approved therapist",
        [
            "Enter the patient UserID, a title, and instructions.",
            "Assign homework.",
        ],
        "The assignment is saved and later appears on the patient Homework panel.",
    )
    add_case(
        doc, "T7", "Earnings and chat", "Approved therapist",
        [
            "Check the Earnings panel.",
            "Open private chat with the booked client and send a reply.",
        ],
        "Earnings load without error. The therapist can read and send chat messages.",
    )
    add_case(
        doc, "T8", "Pre-exam brief", "Approved therapist",
        [
            "After the patient has finished a check-in and has an appointment with this therapist, open Pre-exam brief.",
            "If possible, also try a client ID that has no appointment with this therapist.",
        ],
        "The linked brief opens and is labelled as provisional criteria coverage, not a diagnosis. A therapist without an appointment link is refused.",
    )
    add_case(
        doc, "T9", "Support group and hide message", "Approved therapist",
        [
            "Open community.html.",
            "Create a psychologist-led support group.",
            "Enter a room, click a message, and hide it.",
        ],
        "The group is created. The hidden message disappears from the room.",
    )
    add_case(
        doc, "T10", "Join session", "Approved therapist",
        [
            "Open the booked appointment from the therapist side if a join link is available, or open session.html with the appointment ID while signed in as the therapist.",
        ],
        "The therapist can open the same session type the patient booked.",
    )

    add_h(doc, "11. Content Helper / admin tests")
    add_p(doc, "Sign in with the Content Helper account created in section 4.")
    add_case(
        doc, "C1", "Admin gate", "Visitor and other roles",
        [
            "Open admin.html while signed out.",
            "Open admin.html as Patient and as Therapist.",
        ],
        "Signed-out users are asked to sign in as Content Helper. Other roles are redirected away.",
    )
    add_case(
        doc, "C2", "Statistics and therapist list", "Content Helper",
        [
            "Open admin.html.",
            "Confirm statistics load.",
            "Filter therapists by pending, approved, rejected, banned, and deleted.",
        ],
        "The dashboard opens. Statistics and the therapist list load from the API.",
    )
    add_case(
        doc, "C3", "Approve therapist", "Content Helper",
        [
            "Find the pending therapist.",
            "Click Approve.",
            "Sign in as that therapist.",
        ],
        "The therapist becomes Approved, appears in the public directory, and can open therapist.html.",
    )
    add_case(
        doc, "C4", "Ban, unban, delete, restore", "Content Helper",
        [
            "Use a spare therapist if possible.",
            "Ban the account, then try that therapist login.",
            "Unban, then delete, then restore.",
        ],
        "A banned or deleted therapist cannot use the account. Unban and restore make the account usable again. Do not delete the only approved therapist until the patient tests are finished.",
    )
    add_case(
        doc, "C5", "Chat reports and hide", "Content Helper",
        [
            "Open the Chat Reports tab.",
            "Confirm a report created in P11 or P12 is listed.",
            "If needed, hide a community message through the API or community moderator action.",
        ],
        "Reports are listed for the admin. Hidden messages no longer appear in the room.",
    )
    add_case(
        doc, "C6", "Breathing content", "Content Helper",
        [
            "Open the Breathing Techniques tab.",
            "Add a short test technique with at least one phase.",
            "Edit it, then delete the test technique.",
            "Open breathing.html and confirm the public list still works.",
        ],
        "Admin can add, edit, and delete a technique. The public breathing page still loads.",
    )
    add_case(
        doc, "C7", "Yoga content", "Content Helper",
        [
            "Open the Yoga Sessions tab.",
            "Add a test yoga level, edit it, then delete it.",
            "Open yoga.html and confirm the catalogue still loads.",
        ],
        "Admin can add, edit, and delete a yoga level. The public yoga page still loads.",
    )

    add_h(doc, "12. Security and negative tests")
    add_case(
        doc, "N1", "No token", "Visitor",
        [
            "Sign out.",
            "Open checkin.html and care.html.",
        ],
        "Protected pages do not show private data.",
    )
    add_case(
        doc, "N2", "Wrong role API actions", "Patient",
        [
            "While signed in as Patient, try to open admin therapist actions or the therapist brief page.",
        ],
        "The action is blocked. A patient cannot approve therapists or read another user's brief.",
    )
    add_case(
        doc, "N3", "Check-in without Sam", "Patient",
        [
            "Stop Sam only for this case, or note the result if Sam is already down.",
            "Try to start a check-in.",
            "Start Sam again afterwards.",
        ],
        "The check-in fails with an error. No fake report is stored.",
    )
    add_case(
        doc, "N4", "Duplicate booking", "Patient",
        [
            "Try to book a slot that is already booked.",
        ],
        "The second booking is rejected.",
    )
    add_case(
        doc, "N5", "Short password", "Visitor",
        [
            "Try to register with a password shorter than 6 characters.",
        ],
        "Registration is refused.",
    )

    add_h(doc, "13. Database checks")
    add_p(doc, r"Run these in sqlcmd or SSMS against localhost\SQLEXPRESS, database MindBalanceDB.")
    add_p(doc, "SELECT name FROM sys.tables ORDER BY name;", italic=True)
    add_p(doc, "Expected tables include Users, UserSessions, PasswordResetTokens, BreathingTechniques, BreathingTechniquePhases, YogaLevels, IntakeProfiles, TherapistReviews, AvailabilitySlots, Appointments, Payments, MoodEntries, JournalEntries, HomeworkAssignments, LibraryItems, ChatThreads, ChatMessages, CommunityRooms, CommunityMessages, UserBlocks, ChatReports, SessionNotes, Notifications, and AiCheckInReports.")
    add_p(doc, "After the patient tests, check that rows exist:")
    add_bullet(doc, "SELECT UserID, Email, UserType, ApprovalStatus FROM dbo.Users;")
    add_bullet(doc, "SELECT * FROM dbo.IntakeProfiles;")
    add_bullet(doc, "SELECT * FROM dbo.Appointments;")
    add_bullet(doc, "SELECT * FROM dbo.Payments;")
    add_bullet(doc, "SELECT * FROM dbo.MoodEntries;")
    add_bullet(doc, "SELECT * FROM dbo.JournalEntries;")
    add_bullet(doc, "SELECT * FROM dbo.HomeworkAssignments;")
    add_bullet(doc, "SELECT PatientID, SessionNumber, RiskLevel, CreatedAt FROM dbo.AiCheckInReports;")
    add_p(doc, "Known defect to record: after a successful login, dbo.UserSessions may still be empty because the login path creates the session row and does not save it. Login can still work because the browser keeps the JWT. Mark this as a known issue, not as a failed sign-in.")

    add_h(doc, "14. Sam automated tests")
    add_p(doc, r"From the Sam project folder, run the existing test suite:")
    add_p(doc, r'cd "c:\Users\Abdo Sekran\OneDrive\Desktop\therapi-AI(V2)"', italic=True)
    add_p(doc, r'.\.venv-local\Scripts\python.exe -m pytest tests -q', italic=True)
    add_p(doc, "Expected result from the last full run: 36 passed and 1 xfailed. The xfailed test is the expected fresh-set crisis-recall check. Record the actual numbers from your run.")
    add_p(doc, "Result:  Pass    /    Fail          Notes: _______________________________")

    add_h(doc, "15. Known limits to record, not hide")
    for item in [
        "Payment is a demonstration record. No card processor is contacted.",
        "Sam is a local research prototype. A fluent reply is not a clinical result.",
        "The crisis notice must stay visible. Do not treat the detector as reliable.",
        "The public AI Guide page is separate from the patient Sam check-in.",
        "Password reset shows the code only when the API runs in Development.",
        "UserSessions may not be written at login.",
        "Content Helper accounts are created by changing UserType in the database.",
        "Video and voice sessions use an external meeting frame and need internet access.",
    ]:
        add_bullet(doc, item)

    add_h(doc, "16. Results summary")
    add_table(
        doc,
        ["Area", "Cases", "Pass", "Fail", "Notes"],
        [
            ["Smoke", "S1-S4", "", "", ""],
            ["Visitor", "V1-V5", "", "", ""],
            ["Auth and profile", "A1-A4", "", "", ""],
            ["Patient", "P1-P14", "", "", ""],
            ["Therapist", "T1-T10", "", "", ""],
            ["Admin", "C1-C7", "", "", ""],
            ["Security", "N1-N5", "", "", ""],
            ["Database", "Section 13", "", "", ""],
            ["Sam pytest", "Section 14", "", "", ""],
        ],
    )
    add_p(doc, "Overall result:  Pass    /    Fail with known issues    /    Fail")
    add_p(doc, "Tester signature: ______________________")

    doc.save(OUT)
    print(f"Saved {OUT}")


if __name__ == "__main__":
    main()
