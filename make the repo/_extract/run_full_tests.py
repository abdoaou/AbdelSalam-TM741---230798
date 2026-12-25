"""Execute MindBalance full test plan cases against the live local stack."""
from __future__ import annotations

import json
import subprocess
import time
import uuid
from datetime import datetime, timedelta, timezone
from pathlib import Path
from urllib.error import HTTPError, URLError
from urllib.request import Request, urlopen

API = "http://localhost:5000"
SITE = "http://localhost:5500"
SAM = "http://127.0.0.1:7861"
SQLCMD = r"C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\180\Tools\Binn\SQLCMD.EXE"
DEGREE = Path(r"c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\MindBalance.Api\wwwroot\uploads\degrees\therapist_20261220190412_degree.png")
LICENSE = Path(r"c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\MindBalance.Api\wwwroot\uploads\degrees\therapist_20261220213917_license.pdf")
OUT = Path(r"c:\Users\Abdo Sekran\OneDrive\Desktop\FinaleYearProject-V2\make the repo\_extract\full_test_results.json")
STAMP = datetime.now().strftime("%Y%m%d%H%M%S")
PASSWORD = "Test1234"

results = []
ctx = {}


def rec(case_id, title, status, detail):
    results.append({
        "id": case_id,
        "title": title,
        "status": status,
        "detail": detail,
        "time": datetime.now().isoformat(timespec="seconds"),
    })
    print(f"[{status}] {case_id} {title} :: {detail}")


def pick(obj, *names, default=None):
    if not isinstance(obj, dict):
        return default
    lower = {str(k).lower(): v for k, v in obj.items()}
    for name in names:
        if name.lower() in lower:
            return lower[name.lower()]
    return default


def http(method, url, body=None, token=None, timeout=30, raw=False, content_type="application/json"):
    data = None
    headers = {}
    if body is not None and not isinstance(body, (bytes, bytearray)):
        data = json.dumps(body).encode("utf-8")
        headers["Content-Type"] = content_type
    elif isinstance(body, (bytes, bytearray)):
        data = body
        headers["Content-Type"] = content_type
    if token:
        headers["Authorization"] = f"Bearer {token}"
    req = Request(url, data=data, headers=headers, method=method)
    try:
        with urlopen(req, timeout=timeout) as resp:
            payload = resp.read()
            if raw:
                return resp.status, payload
            text = payload.decode("utf-8", errors="replace")
            try:
                parsed = json.loads(text) if text else {}
            except json.JSONDecodeError:
                parsed = {"raw": text}
            return resp.status, parsed
    except HTTPError as err:
        payload = err.read()
        text = payload.decode("utf-8", errors="replace")
        try:
            parsed = json.loads(text) if text else {}
        except json.JSONDecodeError:
            parsed = {"raw": text, "error": str(err)}
        return err.code, parsed
    except URLError as err:
        return 0, {"error": str(err.reason)}


def api(method, path, body=None, token=None, timeout=30):
    return http(method, API + path, body=body, token=token, timeout=timeout)


def sql(query):
    cmd = [SQLCMD, "-S", r"localhost\SQLEXPRESS", "-E", "-C", "-d", "MindBalanceDB", "-W", "-h", "-1", "-Q", "SET NOCOUNT ON; " + query]
    proc = subprocess.run(cmd, capture_output=True, text=True, encoding="utf-8", errors="replace")
    return proc.returncode, (proc.stdout or "") + (proc.stderr or "")


def multipart(fields, files):
    boundary = "----MindBalanceTest" + uuid.uuid4().hex
    chunks = []
    for name, value in fields.items():
        chunks.append(f"--{boundary}\r\nContent-Disposition: form-data; name=\"{name}\"\r\n\r\n{value}\r\n".encode("utf-8"))
    for name, path in files.items():
        filename = Path(path).name
        content = Path(path).read_bytes()
        chunks.append(
            (
                f"--{boundary}\r\nContent-Disposition: form-data; name=\"{name}\"; filename=\"{filename}\"\r\n"
                f"Content-Type: application/octet-stream\r\n\r\n"
            ).encode("utf-8")
            + content
            + b"\r\n"
        )
    chunks.append(f"--{boundary}--\r\n".encode("utf-8"))
    return b"".join(chunks), f"multipart/form-data; boundary={boundary}"


def register_patient(email, password=PASSWORD, name="FullTest Patient"):
    return api("POST", "/api/auth/register", {
        "fullName": name,
        "nickname": name.replace(" ", ""),
        "email": email,
        "password": password,
        "userType": "Patient",
        "isAnonymous": False,
    })


def login(email, password=PASSWORD):
    return api("POST", "/api/auth/login", {"email": email, "password": password})


def token_of(payload):
    data = pick(payload, "data", default={}) or {}
    return pick(data, "token")


def user_of(payload):
    data = pick(payload, "data", default={}) or {}
    return pick(data, "user", default={}) or {}


def uid_of(payload):
    user = user_of(payload)
    return pick(user, "userID", "userId", "id")


def register_therapist(email, name):
    fields = {
        "FullName": name,
        "Email": email,
        "Password": PASSWORD,
        "PhoneNumber": "+96170000000",
        "Specialization": "Clinical Psychology",
        "Bio": "Academic test therapist used only for MindBalance demonstration checks.",
        "YearsOfExperience": "5",
        "LicenseNumber": "TEST-LIC-001",
        "HasClinic": "false",
        "Languages": "English, Arabic",
        "Gender": "Female",
        "SessionPrice": "40",
        "SlidingScaleMin": "20",
    }
    body, ctype = multipart(fields, {"DegreeDocument": DEGREE, "LicenseDocument": LICENSE})
    return http("POST", API + "/api/auth/register-therapist", body=body, content_type=ctype, timeout=60)


def main():
    # S1-S4
    st, health = api("GET", "/api/health")
    rec("S1", "API health", "Pass" if st == 200 and pick(health, "success") else "Fail", f"HTTP {st} {health}")

    st, sam = http("GET", SAM + "/health")
    rec("S2", "Sam health", "Pass" if st == 200 and pick(sam, "success") else "Fail", f"HTTP {st} {sam}")

    st, home = http("GET", SITE + "/Home.html", raw=True)
    rec("S3", "Website home", "Pass" if st == 200 and b"MindBalance" in home or (st == 200 and b"Home" in home) else "Fail", f"HTTP {st} bytes={len(home) if isinstance(home, (bytes, bytearray)) else 0}")

    st_b, breathing = api("GET", "/api/breathing/techniques")
    st_y, yoga = api("GET", "/api/yoga/levels")
    st_d, directory = api("GET", "/api/care/directory")
    bcount = len(pick(breathing, "data", default=[]) or [])
    ycount = len(pick(yoga, "data", default=[]) or [])
    rec(
        "S4",
        "Seed catalogue",
        "Pass" if st_b == 200 and st_y == 200 and st_d == 200 and bcount >= 1 and ycount >= 1 else "Fail",
        f"breathing={bcount} yoga={ycount} directoryHTTP={st_d}",
    )

    # V2 directory filter
    st, filtered = api("GET", "/api/care/directory?language=English&maxPrice=100")
    rec("V2", "Directory filter", "Pass" if st == 200 else "Fail", f"HTTP {st} count={len(pick(filtered, 'data', default=[]) or [])}")

    # V4 patient registration
    patient_email = f"patient.fulltest.{STAMP}@mindbalance.local"
    st, reg = register_patient(patient_email, name="FullTest Patient")
    ctx["patient_email"] = patient_email
    ctx["patient_token"] = token_of(reg)
    ctx["patient_id"] = uid_of(reg)
    rec("V4a", "Patient registration", "Pass" if st in (200, 201) and ctx["patient_token"] else "Fail", f"HTTP {st} userId={ctx['patient_id']}")
    st2, dup = register_patient(patient_email, name="FullTest Patient")
    rec("V4", "Patient registration", "Pass" if results[-1]["status"] == "Pass" and st2 == 409 else "Fail", f"first={st} duplicate={st2} {pick(dup, 'error', 'message', default=dup)}")

    # N5 short password
    st, short = register_patient(f"short.{STAMP}@mindbalance.local", password="123", name="Short Pass")
    rec("N5", "Short password", "Pass" if st in (400, 422) else "Fail", f"HTTP {st} {short}")

    # A1 login
    st, ok_login = login("aitest.20261223143821@mindbalance.local", "Test1234")
    st_bad, bad_login = login("aitest.20261223143821@mindbalance.local", "WrongPass")
    rec("A1", "Valid and invalid login", "Pass" if st == 200 and token_of(ok_login) and st_bad == 401 else "Fail", f"good={st} bad={st_bad}")
    ctx["existing_patient_token"] = token_of(ok_login)
    ctx["existing_patient_id"] = uid_of(ok_login)

    # A3 password reset on dedicated account
    reset_email = f"reset.fulltest.{STAMP}@mindbalance.local"
    st, reset_reg = register_patient(reset_email, name="Reset Patient")
    st, forgot = api("POST", "/api/auth/forgot-password", {"email": reset_email})
    code = pick(pick(forgot, "data", default={}) or {}, "devCode", "DevCode")
    if st == 200 and code:
        st_r, reset = api("POST", "/api/auth/reset-password", {"email": reset_email, "code": str(code), "newPassword": "NewTest99"})
        st_n, new_login = login(reset_email, "NewTest99")
        rec("A3", "Password reset", "Pass" if st_r == 200 and st_n == 200 and token_of(new_login) else "Fail", f"codeShown=yes reset={st_r} loginNew={st_n}")
    else:
        rec("A3", "Password reset", "Fail", f"forgot HTTP {st} code={code} body={forgot}")

    # A4 profile
    st, profile = api("PUT", "/api/users/profile", {"fullName": "FullTest Patient Updated"}, token=ctx["patient_token"])
    st_me, me = api("GET", "/api/users/me", token=ctx["patient_token"])
    me_data = pick(me, "data", default=me) or me
    name_now = pick(me_data, "fullName", "FullName")
    rec("A4", "Profile settings", "Pass" if st == 200 and name_now == "FullTest Patient Updated" else "Fail", f"put={st} me={st_me} name={name_now}")

    # P2 intake
    st, intake = api("POST", "/api/care/intake", {
        "goals": "Sleep better",
        "concerns": "Exam stress",
        "preferredLanguage": "English",
        "preferredTherapistGender": "any",
        "budget": 50,
    }, token=ctx["patient_token"])
    st_g, intake_get = api("GET", "/api/care/intake", token=ctx["patient_token"])
    goals = pick(pick(intake_get, "data", default={}) or {}, "goals")
    rec("P2", "Intake", "Pass" if st == 200 and goals == "Sleep better" else "Fail", f"save={st} get={st_g} goals={goals}")

    # P3 matches
    st, matches = api("GET", "/api/care/matches", token=ctx["patient_token"])
    rec("P3", "Matches and directory", "Pass" if st == 200 else "Fail", f"HTTP {st} count={len(pick(matches, 'data', default=[]) or [])}")

    # P4 mood journal library notifications
    st_m, mood = api("POST", "/api/care/mood", {"score": 7, "note": "Full test mood"}, token=ctx["patient_token"])
    st_j, journal = api("POST", "/api/care/journal", {"title": "Full test journal", "body": "Fictional journal entry."}, token=ctx["patient_token"])
    st_l, library = api("GET", "/api/care/library")
    st_n, notes = api("GET", "/api/care/notifications", token=ctx["patient_token"])
    lib_count = len(pick(library, "data", default=[]) or [])
    rec("P4", "Mood, journal, library, notifications", "Pass" if st_m == 200 and st_j == 200 and st_l == 200 and lib_count >= 4 and st_n == 200 else "Fail", f"mood={st_m} journal={st_j} library={lib_count} notifications={st_n}")

    # V5 therapist registration
    therapist_email = f"therapist.fulltest.{STAMP}@mindbalance.local"
    st, treg = register_therapist(therapist_email, "FullTest Therapist")
    ctx["therapist_email"] = therapist_email
    ctx["therapist_token"] = token_of(treg)
    ctx["therapist_id"] = uid_of(treg)
    waiting = pick(treg, "waitingRoom")
    rec("V5", "Therapist registration", "Pass" if st in (200, 201) and ctx["therapist_id"] else "Fail", f"HTTP {st} id={ctx['therapist_id']} waiting={waiting} bodyKeys={list(treg)[:8]}")

    # T1 pending login / workspace blocked
    st, tlogin = login(therapist_email)
    ctx["therapist_token"] = token_of(tlogin) or ctx["therapist_token"]
    ctx["therapist_id"] = uid_of(tlogin) or ctx["therapist_id"]
    approval = pick(user_of(tlogin), "approvalStatus", "ApprovalStatus")
    st_ws, ws = api("GET", "/api/workspace/clients", token=ctx["therapist_token"])
    rec("T1", "Pending waiting room", "Pass" if st == 200 and str(approval).lower() == "pending" and st_ws in (401, 403) else "Fail", f"login={st} approval={approval} workspace={st_ws}")

    # spare therapist for reject / ban
    spare_email = f"spare.therapist.{STAMP}@mindbalance.local"
    st, spare = register_therapist(spare_email, "Spare Therapist")
    ctx["spare_email"] = spare_email
    ctx["spare_id"] = uid_of(spare)
    rec("T2-setup", "Spare therapist registration", "Pass" if ctx["spare_id"] else "Fail", f"HTTP {st} id={ctx['spare_id']}")

    # Create admin patient then promote
    admin_email = f"admin.fulltest.{STAMP}@mindbalance.local"
    st, areg = register_patient(admin_email, name="FullTest Admin")
    code_sql, sql_out = sql(f"UPDATE dbo.Users SET UserType = N'Content Helper', ApprovalStatus = N'Approved' WHERE Email = N'{admin_email}'; SELECT UserType FROM dbo.Users WHERE Email = N'{admin_email}';")
    st, alogin = login(admin_email)
    ctx["admin_email"] = admin_email
    ctx["admin_token"] = token_of(alogin)
    ctx["admin_id"] = uid_of(alogin)
    role = pick(user_of(alogin), "userType", "UserType")
    rec("C-setup", "Create Content Helper", "Pass" if role == "Content Helper" and ctx["admin_token"] else "Fail", f"sql={code_sql} role={role} login={st} {sql_out.strip()}")

    # C2 stats and list
    st_s, stats = api("GET", "/api/therapists/admin/stats", token=ctx["admin_token"])
    st_l, tlist = api("GET", "/api/therapists?status=pending", token=ctx["admin_token"])
    rec("C2", "Statistics and therapist list", "Pass" if st_s == 200 and st_l == 200 else "Fail", f"stats={st_s} pendingList={st_l} pendingCount={len(pick(tlist, 'data', default=[]) or [])}")

    # N2 patient cannot approve
    st, forbid = api("POST", f"/api/therapists/{ctx['therapist_id']}/approve", {}, token=ctx["patient_token"])
    rec("N2", "Wrong role API actions", "Pass" if st in (401, 403) else "Fail", f"patient approve HTTP {st}")

    # C3 approve main therapist
    st, approved = api("POST", f"/api/therapists/{ctx['therapist_id']}/approve", {}, token=ctx["admin_token"])
    st, tlogin = login(therapist_email)
    ctx["therapist_token"] = token_of(tlogin)
    approval = pick(user_of(tlogin), "approvalStatus", "ApprovalStatus")
    st_dir, directory = api("GET", "/api/care/directory")
    ids = [pick(x, "userID", "userId", "id") for x in (pick(directory, "data", default=[]) or [])]
    rec("C3", "Approve therapist", "Pass" if st == 200 and str(approval).lower() == "approved" and ctx["therapist_id"] in ids else "Fail", f"approveLogin={st} approval={approval} inDirectory={ctx['therapist_id'] in ids}")

    # T2 reject spare
    if ctx.get("spare_id"):
        st, rejected = api("POST", f"/api/therapists/{ctx['spare_id']}/reject", {"reason": "Academic reject test"}, token=ctx["admin_token"])
        st_l, spare_login = login(spare_email)
        rec("T2", "Rejected therapist cannot sign in", "Pass" if st == 200 and st_l == 401 else "Fail", f"reject={st} login={st_l} {pick(spare_login, 'error', default=spare_login)}")
    else:
        rec("T2", "Rejected therapist cannot sign in", "Fail", "Spare therapist was not created")

    # T3 availability: two future slots
    start1 = datetime.now(timezone.utc) + timedelta(days=1)
    end1 = start1 + timedelta(hours=1)
    start2 = datetime.now(timezone.utc) + timedelta(days=2)
    end2 = start2 + timedelta(hours=1)
    st1, slot1 = api("POST", "/api/workspace/availability", {"startsAt": start1.isoformat(), "endsAt": end1.isoformat()}, token=ctx["therapist_token"])
    st2, slot2 = api("POST", "/api/workspace/availability", {"startsAt": start2.isoformat(), "endsAt": end2.isoformat()}, token=ctx["therapist_token"])
    slot1_id = pick(pick(slot1, "data", default={}) or {}, "slotID", "slotId")
    slot2_id = pick(pick(slot2, "data", default={}) or {}, "slotID", "slotId")
    ctx["slot1"] = slot1_id
    ctx["slot2"] = slot2_id
    rec("T3", "Publish availability", "Pass" if st1 == 200 and st2 == 200 and slot1_id and slot2_id else "Fail", f"slot1={st1}/{slot1_id} slot2={st2}/{slot2_id}")

    # P5 booking
    st, booked = api("POST", "/api/appointments", {"slotID": slot1_id, "sessionType": "video"}, token=ctx["patient_token"])
    appt = pick(booked, "data", default={}) or {}
    ctx["appointment_id"] = pick(appt, "appointmentID", "appointmentId")
    rec("P5", "Booking", "Pass" if st == 200 and ctx["appointment_id"] else "Fail", f"HTTP {st} appointment={ctx['appointment_id']} {booked if st != 200 else ''}")

    # N4 duplicate booking
    st, dup_book = api("POST", "/api/appointments", {"slotID": slot1_id, "sessionType": "video"}, token=ctx["patient_token"])
    rec("N4", "Duplicate booking", "Pass" if st in (400, 409) else "Fail", f"HTTP {st} {dup_book}")

    # P6 payment
    st, pay = api("POST", "/api/care/pay", {
        "therapistID": ctx["therapist_id"],
        "appointmentID": ctx["appointment_id"],
        "amount": 40,
        "packageType": "single",
    }, token=ctx["patient_token"])
    rec("P6", "Demo payment", "Pass" if st == 200 else "Fail", f"HTTP {st} {pick(pay, 'message', default=pay)}")

    # P7 appointments list / join data
    st, mine = api("GET", "/api/appointments", token=ctx["patient_token"])
    appts = pick(mine, "data", default=[]) or []
    found = next((a for a in appts if pick(a, "appointmentID", "appointmentId") == ctx["appointment_id"]), None)
    rec("P7", "Join session", "Pass" if found and pick(found, "meetingRoom") else "Fail", f"HTTP {st} sessionType={pick(found or {}, 'sessionType')} room={pick(found or {}, 'meetingRoom')}")

    # P8 cancel second booking
    st, booked2 = api("POST", "/api/appointments", {"slotID": slot2_id, "sessionType": "chat"}, token=ctx["patient_token"])
    appt2 = pick(pick(booked2, "data", default={}) or {}, "appointmentID", "appointmentId")
    st_c, cancel = api("POST", f"/api/appointments/{appt2}/cancel", {}, token=ctx["patient_token"])
    st_slots, slots = api("GET", f"/api/appointments/slots/{ctx['therapist_id']}", token=ctx["patient_token"])
    free_ids = [pick(s, "slotID", "slotId") for s in (pick(slots, "data", default=[]) or [])]
    rec("P8", "Cancel appointment", "Pass" if st_c == 200 and slot2_id in free_ids else "Fail", f"book2={st} cancel={st_c} slotFree={slot2_id in free_ids}")

    # P9 review
    st, review = api("POST", "/api/care/reviews", {"therapistID": ctx["therapist_id"], "rating": 5, "comment": "Helpful academic test review"}, token=ctx["patient_token"])
    rec("P9", "Review a therapist", "Pass" if st == 200 else "Fail", f"HTTP {st} {review}")

    # P11 chat
    st, thread = api("POST", "/api/chat/thread", {"therapistID": ctx["therapist_id"]}, token=ctx["patient_token"])
    thread_id = pick(pick(thread, "data", default={}) or {}, "threadID", "threadId")
    st_m, msg = api("POST", f"/api/chat/thread/{thread_id}", {"text": "Hello from the full test patient."}, token=ctx["patient_token"])
    st_r, report = api("POST", "/api/chat/report", {
        "reportedUserID": ctx["therapist_id"],
        "contextType": "private",
        "contextID": thread_id,
        "reason": "Academic report test",
    }, token=ctx["patient_token"])
    rec("P11", "Private chat", "Pass" if st == 200 and st_m == 200 and st_r == 200 else "Fail", f"thread={st}/{thread_id} message={st_m} report={st_r}")

    # P12 community
    st, rooms = api("GET", "/api/chat/rooms", token=ctx["patient_token"])
    room_list = pick(rooms, "data", default=[]) or []
    room_id = pick(room_list[0], "roomID", "roomId") if room_list else None
    st_s, sent = api("POST", f"/api/chat/rooms/{room_id}", {"text": "Full test community message"}, token=ctx["patient_token"])
    st_msgs, msgs = api("GET", f"/api/chat/rooms/{room_id}", token=ctx["patient_token"])
    messages = pick(msgs, "data", default=[]) or []
    last = messages[-1] if messages else {}
    sender = pick(last, "senderID", "senderId")
    message_id = pick(last, "messageID", "messageId")
    st_rep, _ = api("POST", "/api/chat/report", {
        "reportedUserID": sender,
        "contextType": "community",
        "contextID": room_id,
        "reason": "Academic community report",
    }, token=ctx["patient_token"])
    st_group, group = api("POST", "/api/chat/rooms", {"name": "Patient Group", "topic": "test"}, token=ctx["patient_token"])
    rec("P12", "Community", "Pass" if st == 200 and len(room_list) >= 3 and st_s == 200 and st_rep == 200 and st_group in (401, 403) else "Fail", f"rooms={len(room_list)} send={st_s} report={st_rep} patientCreateGroup={st_group}")
    ctx["room_id"] = room_id
    ctx["community_message_id"] = message_id

    # P13 check-in
    st, started = api("POST", "/api/checkin/start", {}, token=ctx["patient_token"], timeout=180)
    reply = pick(pick(started, "data", default={}) or {}, "reply")
    st_msg, replied = api("POST", "/api/checkin/message", {"message": "I have been sleeping badly and feeling tense before exams."}, token=ctx["patient_token"], timeout=180)
    st_end, ended = api("POST", "/api/checkin/end", {}, token=ctx["patient_token"], timeout=180)
    rec("P13", "Sam check-in", "Pass" if st == 200 and st_msg == 200 and st_end == 200 else "Fail", f"start={st} message={st_msg} end={st_end} startReply={str(reply)[:80]}")

    # T4-T8 therapist workspace
    st, clients = api("GET", "/api/workspace/clients", token=ctx["therapist_token"])
    client_ids = [pick(c, "userID", "userId", "clientID", "id") for c in (pick(clients, "data", default=[]) or [])]
    st_p, progress = api("GET", f"/api/workspace/progress/{ctx['patient_id']}", token=ctx["therapist_token"])
    rec("T4", "Clients and progress", "Pass" if st == 200 and ctx["patient_id"] in client_ids and st_p == 200 else "Fail", f"clients={st} hasPatient={ctx['patient_id'] in client_ids} progress={st_p}")

    st, note = api("POST", "/api/workspace/notes", {"clientID": ctx["patient_id"], "body": "Private academic test note."}, token=ctx["therapist_token"])
    rec("T5", "Session note", "Pass" if st == 200 else "Fail", f"HTTP {st}")

    st, hw = api("POST", "/api/workspace/homework", {"clientID": ctx["patient_id"], "title": "Grounding practice", "instructions": "Practice box breathing for 5 minutes."}, token=ctx["therapist_token"])
    hw_id = pick(pick(hw, "data", default={}) or {}, "homeworkID", "homeworkId")
    rec("T6", "Assign homework", "Pass" if st == 200 and hw_id else "Fail", f"HTTP {st} homework={hw_id}")

    st_e, earnings = api("GET", "/api/workspace/earnings", token=ctx["therapist_token"])
    st_tm, tmsg = api("POST", f"/api/chat/thread/{thread_id}", {"text": "Therapist reply from full test."}, token=ctx["therapist_token"])
    rec("T7", "Earnings and chat", "Pass" if st_e == 200 and st_tm == 200 else "Fail", f"earnings={st_e} chat={st_tm}")

    st, brief = api("GET", f"/api/checkin/brief/{ctx['patient_id']}", token=ctx["therapist_token"])
    has_brief = pick(pick(brief, "data", default={}) or {}, "hasBrief")
    other_id = ctx.get("existing_patient_id") or 1
    st_other, brief_other = api("GET", f"/api/checkin/brief/{other_id}", token=ctx["therapist_token"])
    rec("T8", "Pre-exam brief", "Pass" if st == 200 and has_brief and st_other in (401, 403) else "Fail", f"linked={st} hasBrief={has_brief} unlinked={st_other}")

    # P10 homework complete
    st, hw_list = api("GET", "/api/care/homework", token=ctx["patient_token"])
    items = pick(hw_list, "data", default=[]) or []
    if not hw_id and items:
        hw_id = pick(items[0], "homeworkID", "homeworkId")
    st_c, done = api("POST", f"/api/care/homework/{hw_id}/complete", {}, token=ctx["patient_token"])
    rec("P10", "Homework", "Pass" if st == 200 and st_c == 200 else "Fail", f"list={st} complete={st_c} homework={hw_id}")

    # T9 support group and hide
    st, group = api("POST", "/api/chat/rooms", {"name": "Full Test Support", "topic": "stress"}, token=ctx["therapist_token"])
    hide_id = ctx.get("community_message_id")
    st_h, hidden = api("POST", f"/api/chat/rooms/hide/{hide_id}", {}, token=ctx["therapist_token"]) if hide_id else (0, {})
    rec("T9", "Support group and hide message", "Pass" if st == 200 and st_h == 200 else "Fail", f"create={st} hide={st_h}")

    # T10 therapist can list appointment
    st, tappts = api("GET", "/api/appointments", token=ctx["therapist_token"])
    tappt_ids = [pick(a, "appointmentID", "appointmentId") for a in (pick(tappts, "data", default=[]) or [])]
    rec("T10", "Join session", "Pass" if ctx["appointment_id"] in tappt_ids else "Fail", f"HTTP {st} hasAppointment={ctx['appointment_id'] in tappt_ids}")

    # C5 reports
    st, reports = api("GET", "/api/chat/reports", token=ctx["admin_token"])
    rec("C5", "Chat reports and hide", "Pass" if st == 200 and len(pick(reports, "data", default=[]) or []) >= 1 else "Fail", f"HTTP {st} count={len(pick(reports, 'data', default=[]) or [])}")

    # C6 breathing content
    st, created_b = api("POST", "/api/breathing/admin/techniques", {
        "name": f"Full Test Breath {STAMP}",
        "description": "Temporary test technique",
        "purpose": "Testing",
        "defaultSessionDuration": 3,
        "level": "Beginner",
        "cycleDuration": 8,
        "isActive": True,
        "phases": [{"phaseName": "Inhale", "duration": 4, "phaseOrder": 1}, {"phaseName": "Exhale", "duration": 4, "phaseOrder": 2}],
    }, token=ctx["admin_token"])
    bid = pick(pick(created_b, "data", default={}) or {}, "techniqueID", "techniqueId", "id")
    st_u, _ = api("PUT", f"/api/breathing/admin/techniques/{bid}", {
        "name": f"Full Test Breath {STAMP} edited",
        "description": "Edited",
        "purpose": "Testing",
        "defaultSessionDuration": 4,
        "level": "Beginner",
        "cycleDuration": 8,
        "isActive": True,
        "phases": [{"phaseName": "Inhale", "duration": 4, "phaseOrder": 1}, {"phaseName": "Exhale", "duration": 4, "phaseOrder": 2}],
    }, token=ctx["admin_token"]) if bid else (0, {})
    st_d, _ = api("DELETE", f"/api/breathing/admin/techniques/{bid}", token=ctx["admin_token"]) if bid else (0, {})
    st_pub, pub_b = api("GET", "/api/breathing/techniques")
    rec("C6", "Breathing content", "Pass" if st in (200, 201) and st_u == 200 and st_d == 200 and st_pub == 200 else "Fail", f"create={st} id={bid} edit={st_u} delete={st_d} public={st_pub}")

    # C7 yoga
    st, created_y = api("POST", "/api/yoga/admin/levels", {
        "name": f"Full Test Yoga {STAMP}",
        "description": "Temporary yoga level",
        "difficulty": "Beginner",
        "category": "Yoga",
        "duration": 12,
        "isActive": True,
    }, token=ctx["admin_token"])
    yid = pick(pick(created_y, "data", default={}) or {}, "levelId", "levelID", "id")
    st_u, _ = api("PUT", f"/api/yoga/admin/levels/{yid}", {
        "name": f"Full Test Yoga {STAMP} edited",
        "description": "Edited",
        "difficulty": "Beginner",
        "category": "Yoga",
        "duration": 14,
        "isActive": True,
    }, token=ctx["admin_token"]) if yid else (0, {})
    st_d, _ = api("DELETE", f"/api/yoga/admin/levels/{yid}", token=ctx["admin_token"]) if yid else (0, {})
    st_pub, pub_y = api("GET", "/api/yoga/levels")
    rec("C7", "Yoga content", "Pass" if st in (200, 201) and st_u == 200 and st_d == 200 and st_pub == 200 else "Fail", f"create={st} id={yid} edit={st_u} delete={st_d} public={st_pub}")

    # C4 ban/unban/delete/restore on a new spare approved therapist
    ban_email = f"ban.therapist.{STAMP}@mindbalance.local"
    st, ban_reg = register_therapist(ban_email, "Ban Therapist")
    ban_id = uid_of(ban_reg)
    api("POST", f"/api/therapists/{ban_id}/approve", {}, token=ctx["admin_token"])
    st_b, _ = api("POST", f"/api/therapists/{ban_id}/ban", {"reason": "Academic ban test"}, token=ctx["admin_token"])
    st_bl, ban_login = login(ban_email)
    st_u, _ = api("POST", f"/api/therapists/{ban_id}/unban", {}, token=ctx["admin_token"])
    st_ul, unban_login = login(ban_email)
    st_d, _ = api("DELETE", f"/api/therapists/{ban_id}", token=ctx["admin_token"])
    st_dl, del_login = login(ban_email)
    st_r, _ = api("POST", f"/api/therapists/{ban_id}/restore", {}, token=ctx["admin_token"])
    st_rl, restore_login = login(ban_email)
    rec(
        "C4",
        "Ban, unban, delete, restore",
        "Pass" if st_b == 200 and st_bl == 401 and st_u == 200 and st_ul == 200 and st_d == 200 and st_dl == 401 and st_r == 200 and st_rl == 200 else "Fail",
        f"ban={st_b}/{st_bl} unban={st_u}/{st_ul} delete={st_d}/{st_dl} restore={st_r}/{st_rl}",
    )

    # N1 no token
    st, no_token = api("POST", "/api/checkin/start", {})
    st2, no_mood = api("GET", "/api/care/mood")
    rec("N1", "No token", "Pass" if st in (401, 403) and st2 in (401, 403) else "Fail", f"checkin={st} mood={st2}")

    # A2 role tokens exist
    rec("A2", "Role home pages", "Pass" if ctx.get("patient_token") and ctx.get("therapist_token") and ctx.get("admin_token") else "Fail", "API logins succeeded for patient, approved therapist, and Content Helper. UI landing pages are checked in the browser section.")

    # Session table known defect
    code_sql, sessions = sql("SELECT COUNT(*) FROM dbo.UserSessions;")
    rec("DB-sessions", "UserSessions after login", "Known issue" if sessions.strip() in ("0", "") or sessions.strip().splitlines()[-1].strip() == "0" else "Pass", f"UserSessions count output: {sessions.strip()}")

    # Database checks
    code_sql, tables = sql("SELECT name FROM sys.tables ORDER BY name;")
    expected = [
        "Users", "UserSessions", "PasswordResetTokens", "BreathingTechniques", "BreathingTechniquePhases",
        "YogaLevels", "IntakeProfiles", "TherapistReviews", "AvailabilitySlots", "Appointments", "Payments",
        "MoodEntries", "JournalEntries", "HomeworkAssignments", "LibraryItems", "ChatThreads", "ChatMessages",
        "CommunityRooms", "CommunityMessages", "UserBlocks", "ChatReports", "SessionNotes", "Notifications",
        "AiCheckInReports",
    ]
    missing = [name for name in expected if name not in tables]
    rec("DB-tables", "Required tables", "Pass" if not missing else "Fail", "missing=" + (", ".join(missing) if missing else "none"))

    checks = {
        "users": "SELECT COUNT(*) FROM dbo.Users;",
        "intake": "SELECT COUNT(*) FROM dbo.IntakeProfiles;",
        "appointments": "SELECT COUNT(*) FROM dbo.Appointments;",
        "payments": "SELECT COUNT(*) FROM dbo.Payments;",
        "mood": "SELECT COUNT(*) FROM dbo.MoodEntries;",
        "journal": "SELECT COUNT(*) FROM dbo.JournalEntries;",
        "homework": "SELECT COUNT(*) FROM dbo.HomeworkAssignments;",
        "reports": "SELECT PatientID, SessionNumber, RiskLevel FROM dbo.AiCheckInReports;",
    }
    db_detail = []
    db_ok = True
    for name, query in checks.items():
        code_sql, out = sql(query)
        db_detail.append(f"{name}: {out.strip()}")
        if code_sql != 0:
            db_ok = False
    rec("DB-rows", "Rows after functional tests", "Pass" if db_ok else "Fail", " | ".join(db_detail))

    OUT.write_text(json.dumps({"stamp": STAMP, "context": ctx, "results": results}, indent=2), encoding="utf-8")
    print(f"Wrote {OUT}")


if __name__ == "__main__":
    main()
