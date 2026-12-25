from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml.ns import qn
from docx.shared import Cm, Inches, Pt, RGBColor

ROOT = Path(r"c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\make the repo")
OUT = ROOT / "MindBalance-4min-Video-Plan.docx"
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


def add_p(doc, text, *, size=11, bold=False, italic=False, align="left", space_after=8, color=None, left=0):
    p = doc.add_paragraph()
    p.paragraph_format.space_after = Pt(space_after)
    p.paragraph_format.space_before = Pt(0)
    p.paragraph_format.line_spacing = 1.08
    if left:
        p.paragraph_format.left_indent = Cm(left)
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
    set_run_font(run, name="Calibri", size=16 if level == 1 else 13, bold=True, color=BROWN)
    return p


def add_bullet(doc, text):
    p = doc.add_paragraph(style="List Bullet")
    p.clear()
    p.paragraph_format.space_after = Pt(3)
    run = p.add_run(text)
    set_run_font(run)
    return p


def add_say(doc, text):
    return add_p(doc, text, italic=True, left=0.6, space_after=8)


def shade_header(cell):
    tc = cell._tc
    tcPr = tc.get_or_add_tcPr()
    shd = tcPr.makeelement(qn("w:shd"), {
        qn("w:fill"): "F3EBE3",
        qn("w:val"): "clear",
    })
    tcPr.append(shd)


def main():
    doc = Document()
    section = doc.sections[0]
    section.top_margin = Cm(1.8)
    section.bottom_margin = Cm(1.8)
    section.left_margin = Cm(2.0)
    section.right_margin = Cm(2.0)

    style = doc.styles["Normal"]
    style.font.name = "Calibri"
    style.font.size = Pt(11)

    if LOGO.exists():
        p = doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.add_run().add_picture(str(LOGO), height=Cm(1.6))

    add_p(doc, "MindBalance", size=22, bold=True, align="center", space_after=2, color=BROWN)
    add_p(doc, "4-Minute Demonstration Video Plan", size=16, align="center", space_after=2)
    add_p(doc, "TM471-II Final Project", size=12, align="center", space_after=2)
    add_p(doc, "Abdo Sekran", size=12, align="center", space_after=2)
    add_p(doc, "Supervisor: Dr Khouloud Samrouth", size=11, align="center", space_after=2)
    add_p(doc, "Academic Year 25-26", size=11, align="center", space_after=10)

    add_h(doc, "Purpose")
    add_p(doc, "This document is the recording plan for a 4-minute video of MindBalance. Four minutes is enough to show the full pathway, not every click. Record one story: visitor, patient, therapist, then administrator. Prepare the slow parts before you press record.")

    add_h(doc, "Before you record")
    add_h(doc, "Start these first and leave them running", level=2)
    for item in [
        "SQL Server",
        "MindBalance API on port 5000",
        "The website on port 5500",
        "Sam on 127.0.0.1:7861, with the local models loaded",
    ]:
        add_bullet(doc, item)

    add_h(doc, "Prepare four test accounts", level=2)
    add_p(doc, "Keep the passwords on a card beside you:")
    for item in [
        "A patient",
        "An approved therapist linked to that patient by an appointment",
        "A pending therapist",
        "A Content Helper admin account",
    ]:
        add_bullet(doc, item)

    add_p(doc, "Seed the patient account so you do not wait on forms: intake saved, one booked slot, one mood entry, one journal entry, one homework item, and one finished Sam check-in. The therapist brief must already open. Use fictional wording only, such as: I have been sleeping badly and feeling tense before exams.")

    add_h(doc, "Recording setup", level=2)
    for item in [
        "1920x1080, browser zoom 100%, bookmarks bar hidden",
        "OBS or Xbox Game Bar, microphone on, notifications off",
        "Speak at a calm pace, about 130 words a minute",
        "Do one silent rehearsal with a timer, then record",
    ]:
        add_bullet(doc, item)
    add_p(doc, "If Sam takes more than 8 seconds to reply, do not wait on camera. Cut to the already finished brief.")

    add_h(doc, "Shot list and what to say")

    shots = [
        (
            "0:00-0:18  Title",
            "The home page, or slide 1 of MindBalance-Presentation-TM471-II.pptx.",
            "Hello, I am Abdo Sekran. This is MindBalance, my TM471 final project. It joins self-care, therapist booking, and a local AI check-in called Sam. Sam is a research prototype. It does not diagnose, prescribe, or replace a clinician.",
        ),
        (
            "0:18-0:40  Visitor",
            "Scroll Home, open Therapy, filter the directory, then flash breathing and yoga.",
            "A visitor can browse the public pages without an account: home, the therapist directory, breathing, and yoga. A therapist appears here only after admin approval. A visitor can register as a patient or as a therapist, then sign in.",
        ),
        (
            "0:40-1:35  Patient",
            "Sign in as the patient. Show the client home cards, then intake, matches, booking, demo payment, mood, journal, homework, library, and community. Spend only 2-3 seconds on each panel.",
            "After sign-in, the patient lands on the care space. Intake stores goals, language, preference, and budget. Matching uses the approved directory. The patient can book a slot, record a demonstration payment, log mood, write a journal, complete homework, and open the library. Community rooms allow chat, blocking, and reporting.",
        ),
        (
            "1:35-2:10  Sam check-in",
            "Open the check-in page. Show the disclaimer and consent. If a reply is fast, send one short message. Then open the already finished result.",
            "Before a session, the patient can complete a check-in with Sam. The page states that this is not emergency care. Crisis resources stay visible. Sam runs on this machine, so the interview text stays local. When the session ends, the API stores a provisional report for the linked therapist.",
        ),
        (
            "2:10-2:50  Therapist",
            "Sign out, then sign in as the approved therapist. Show availability, client list, progress, notes, homework, earnings, chat, then open the pre-exam brief.",
            "An approved therapist uses this workspace. A new therapist stays pending until approval. Here the therapist publishes availability, reviews clients, writes a private note, assigns homework, and reads earnings. The pre-exam brief opens only because an appointment links this therapist to that patient. The percentages are criteria coverage from the interview, not a diagnosis.",
        ),
        (
            "2:50-3:20  Content Helper / admin",
            "Sign in as Content Helper. Show stats, therapist approval actions, chat reports, yoga, and breathing.",
            "The Content Helper role is the administrator. This dashboard shows platform statistics, pending therapists, approve, reject, ban, and restore. The admin can review reported messages and manage yoga and breathing content.",
        ),
        (
            "3:20-3:45  Design and results",
            "The architecture figure or ERD for 8 seconds, then one results line from the report.",
            "The system is a static website, an ASP.NET Core API, SQL Server, and Sam as a local service. Passwords are hashed, and protected routes need a token. In testing, the assessor beat the keyword baseline on fictional cases, and the crisis guard recalled 21 of 30 locked prompts. That is why the crisis notice stays on the page.",
        ),
        (
            "3:45-4:00  Close",
            "Return to the home page.",
            "MindBalance shows the joined pathway from self-care to a therapist brief. The limits are clear: payment is a demonstration, crisis detection is not reliable enough to stand alone, and this prototype is for academic demonstration, not clinical use. Thank you.",
        ),
    ]

    for title, show, say in shots:
        add_h(doc, title, level=2)
        add_p(doc, "Show: " + show)
        add_p(doc, "Say:", bold=True, space_after=4)
        add_say(doc, say)
        if title.startswith("2:10"):
            add_p(doc, "If you have 5 seconds, flash the pending therapist waiting room.")
            add_p(doc, "Say:", bold=True, space_after=4)
            add_say(doc, "A pending therapist sees the waiting room and cannot use this workspace yet.")

    add_h(doc, "Timing overview")
    table = doc.add_table(rows=9, cols=3)
    table.style = "Table Grid"
    headers = ["Time", "Shot", "What the viewer should understand"]
    rows = [
        ["0:00-0:18", "Title / home", "Project name, student, and that Sam is a prototype"],
        ["0:18-0:40", "Visitor pages", "Public browsing, directory, self-care, registration"],
        ["0:40-1:35", "Patient care space", "Intake, matching, booking, payment, mood, journal, homework, community"],
        ["1:35-2:10", "Sam check-in", "Local interview, safety notice, stored therapist report"],
        ["2:10-2:50", "Therapist workspace", "Approval, clients, notes, homework, linked AI brief"],
        ["2:50-3:20", "Admin dashboard", "Therapist approval, reports, yoga and breathing content"],
        ["3:20-3:45", "Design and results", "Architecture, security, and measured AI limits"],
        ["3:45-4:00", "Close", "What was achieved and what is not claimed"],
    ]
    for i, header in enumerate(headers):
        cell = table.rows[0].cells[i]
        cell.text = ""
        run = cell.paragraphs[0].add_run(header)
        set_run_font(run, size=10, bold=True)
        shade_header(cell)
    for r, row in enumerate(rows, start=1):
        for c, value in enumerate(row):
            cell = table.rows[r].cells[c]
            cell.text = ""
            run = cell.paragraphs[0].add_run(value)
            set_run_font(run, size=10)

    add_h(doc, "What everything means in 4 minutes")
    add_p(doc, "Show each role and each major feature once. Do not fill forms live, do not run a full Sam interview, and do not open code unless the supervisor asked for a technical demo.")
    add_p(doc, "If you overrun, cut in this order: yoga and breathing flash, earnings, community, then the architecture still. Keep the patient booking, the Sam disclaimer, the therapist brief, and the admin approval. Those four shots prove the project.")

    add_h(doc, "After recording")
    add_p(doc, "Watch once with sound. Check that names, emails, and passwords are not readable, that Sam is described as a prototype, and that the video ends at or before 4:00.")

    add_h(doc, "Spoken script, continuous")
    add_p(doc, "Read this straight through if you prefer one block of narration. Pause only to change screens.")
    script = [
        "Hello, I am Abdo Sekran. This is MindBalance, my TM471 final project. It joins self-care, therapist booking, and a local AI check-in called Sam. Sam is a research prototype. It does not diagnose, prescribe, or replace a clinician.",
        "A visitor can browse the public pages without an account: home, the therapist directory, breathing, and yoga. A therapist appears here only after admin approval. A visitor can register as a patient or as a therapist, then sign in.",
        "After sign-in, the patient lands on the care space. Intake stores goals, language, preference, and budget. Matching uses the approved directory. The patient can book a slot, record a demonstration payment, log mood, write a journal, complete homework, and open the library. Community rooms allow chat, blocking, and reporting.",
        "Before a session, the patient can complete a check-in with Sam. The page states that this is not emergency care. Crisis resources stay visible. Sam runs on this machine, so the interview text stays local. When the session ends, the API stores a provisional report for the linked therapist.",
        "An approved therapist uses this workspace. A new therapist stays pending until approval. Here the therapist publishes availability, reviews clients, writes a private note, assigns homework, and reads earnings. The pre-exam brief opens only because an appointment links this therapist to that patient. The percentages are criteria coverage from the interview, not a diagnosis. A pending therapist sees the waiting room and cannot use this workspace yet.",
        "The Content Helper role is the administrator. This dashboard shows platform statistics, pending therapists, approve, reject, ban, and restore. The admin can review reported messages and manage yoga and breathing content.",
        "The system is a static website, an ASP.NET Core API, SQL Server, and Sam as a local service. Passwords are hashed, and protected routes need a token. In testing, the assessor beat the keyword baseline on fictional cases, and the crisis guard recalled 21 of 30 locked prompts. That is why the crisis notice stays on the page.",
        "MindBalance shows the joined pathway from self-care to a therapist brief. The limits are clear: payment is a demonstration, crisis detection is not reliable enough to stand alone, and this prototype is for academic demonstration, not clinical use. Thank you.",
    ]
    for line in script:
        add_say(doc, line)

    doc.save(OUT)
    print(f"Saved {OUT}")


if __name__ == "__main__":
    main()
