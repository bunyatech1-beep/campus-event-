// Campus Events - web version
// all the data is saved in localStorage so it stays on the user's computer

var DATA_KEY = "campusEventsData";
var LOGIN_KEY = "campusEventsUser";

var data = null;

// ---------------- data ----------------

function loadData() {
    data = null;
    var text = localStorage.getItem(DATA_KEY);
    if (text) {
        try {
            data = JSON.parse(text);
        } catch (e) {
            data = null;
        }
    }
    if (!data || !data.users || !data.events || !data.registrations) {
        data = makeStartData();
        saveData();
    }
}

function saveData() {
    localStorage.setItem(DATA_KEY, JSON.stringify(data));
}

function newId() {
    data.lastId = data.lastId + 1;
    return data.lastId;
}

function makeStartData() {
    var d = { users: [], events: [], registrations: [], lastId: 0 };
    data = d;

    var admin = { id: newId(), name: "System Admin", email: "admin@campus.local", password: hashPassword("admin@campus.local", "Admin@123"), role: "Admin", blocked: false, wrongTries: 0, created: new Date().toISOString() };
    var org = { id: newId(), name: "Student Activities Office", email: "organizer@campus.local", password: hashPassword("organizer@campus.local", "Organizer@123"), role: "Organizer", blocked: false, wrongTries: 0, created: new Date().toISOString() };
    var student = { id: newId(), name: "Demo Student", email: "student@campus.local", password: hashPassword("student@campus.local", "Student@123"), role: "Student", blocked: false, wrongTries: 0, created: new Date().toISOString() };
    d.users.push(admin, org, student);

    var workshop = { id: newId(), title: "Workshop: Build Your First Website", description: "A hands-on workshop on HTML, CSS and JavaScript for beginners. Bring your laptop.", location: "Main Hall", category: "Workshop", start: dayFromNow(5, 11), end: dayFromNow(5, 13), capacity: 120, status: "Approved", organizerId: org.id, created: new Date().toISOString() };
    d.events.push(workshop);
    d.events.push({ id: newId(), title: "Career Fair 2027", description: "Meet companies hiring fresh graduates and interns.", location: "Sports Complex", category: "Career", start: dayFromNow(12, 9), end: dayFromNow(12, 16), capacity: 500, status: "Approved", organizerId: org.id, created: new Date().toISOString() });
    d.events.push({ id: newId(), title: "Football Tournament", description: "Inter-faculty football tournament. Form your team!", location: "Stadium", category: "Sports", start: dayFromNow(20, 15), end: dayFromNow(20, 19), capacity: 80, status: "Pending", organizerId: org.id, created: new Date().toISOString() });

    // the demo student is already registered in the workshop
    d.registrations.push({ id: newId(), eventId: workshop.id, studentId: student.id, ticketCode: newTicketCode(), date: new Date().toISOString() });
    return d;
}

// date as "yyyy-mm-ddThh:mm" (same format as the datetime-local input)
function dayFromNow(days, hour) {
    var t = new Date();
    t.setDate(t.getDate() + days);
    t.setHours(hour, 0, 0, 0);
    return toInputDate(t);
}

function toInputDate(t) {
    function two(n) { return n < 10 ? "0" + n : "" + n; }
    return t.getFullYear() + "-" + two(t.getMonth() + 1) + "-" + two(t.getDate()) + "T" + two(t.getHours()) + ":" + two(t.getMinutes());
}

function showDate(s) {
    var t = new Date(s);
    return t.toLocaleDateString("en-GB", { weekday: "short", day: "2-digit", month: "short", year: "numeric" }) + ", " +
        t.toLocaleTimeString("en-GB", { hour: "2-digit", minute: "2-digit" });
}

function isPast(s) {
    return new Date(s) <= new Date();
}

// ---------------- password hashing (sha-256) ----------------
// we never save the real password, only the hash

function hashPassword(email, password) {
    return sha256(email.toLowerCase() + ":" + password + ":campus-events");
}

function sha256(text) {
    function rotr(n, x) { return (x >>> n) | (x << (32 - n)); }
    var k = [
        0x428a2f98, 0x71374491, 0xb5c0fbcf, 0xe9b5dba5, 0x3956c25b, 0x59f111f1, 0x923f82a4, 0xab1c5ed5,
        0xd807aa98, 0x12835b01, 0x243185be, 0x550c7dc3, 0x72be5d74, 0x80deb1fe, 0x9bdc06a7, 0xc19bf174,
        0xe49b69c1, 0xefbe4786, 0x0fc19dc6, 0x240ca1cc, 0x2de92c6f, 0x4a7484aa, 0x5cb0a9dc, 0x76f988da,
        0x983e5152, 0xa831c66d, 0xb00327c8, 0xbf597fc7, 0xc6e00bf3, 0xd5a79147, 0x06ca6351, 0x14292967,
        0x27b70a85, 0x2e1b2138, 0x4d2c6dfc, 0x53380d13, 0x650a7354, 0x766a0abb, 0x81c2c92e, 0x92722c85,
        0xa2bfe8a1, 0xa81a664b, 0xc24b8b70, 0xc76c51a3, 0xd192e819, 0xd6990624, 0xf40e3585, 0x106aa070,
        0x19a4c116, 0x1e376c08, 0x2748774c, 0x34b0bcb5, 0x391c0cb3, 0x4ed8aa4a, 0x5b9cca4f, 0x682e6ff3,
        0x748f82ee, 0x78a5636f, 0x84c87814, 0x8cc70208, 0x90befffa, 0xa4506ceb, 0xbef9a3f7, 0xc67178f2];
    var h = [0x6a09e667, 0xbb67ae85, 0x3c6ef372, 0xa54ff53a, 0x510e527f, 0x9b05688c, 0x1f83d9ab, 0x5be0cd19];

    var bytes = new TextEncoder().encode(text);
    var len = bytes.length;
    var total = Math.ceil((len + 9) / 64) * 64;
    var msg = new Uint8Array(total);
    msg.set(bytes);
    msg[len] = 0x80;
    var bits = len * 8;
    msg[total - 4] = (bits >>> 24) & 255;
    msg[total - 3] = (bits >>> 16) & 255;
    msg[total - 2] = (bits >>> 8) & 255;
    msg[total - 1] = bits & 255;
    msg[total - 5] = Math.floor(bits / 4294967296) & 255;

    var w = new Array(64);
    for (var i = 0; i < total; i += 64) {
        for (var j = 0; j < 16; j++) {
            w[j] = (msg[i + j * 4] << 24) | (msg[i + j * 4 + 1] << 16) | (msg[i + j * 4 + 2] << 8) | msg[i + j * 4 + 3];
        }
        for (j = 16; j < 64; j++) {
            var s0 = rotr(7, w[j - 15]) ^ rotr(18, w[j - 15]) ^ (w[j - 15] >>> 3);
            var s1 = rotr(17, w[j - 2]) ^ rotr(19, w[j - 2]) ^ (w[j - 2] >>> 10);
            w[j] = (w[j - 16] + s0 + w[j - 7] + s1) | 0;
        }
        var a = h[0], b = h[1], c = h[2], d = h[3], e = h[4], f = h[5], g = h[6], hh = h[7];
        for (j = 0; j < 64; j++) {
            var S1 = rotr(6, e) ^ rotr(11, e) ^ rotr(25, e);
            var ch = (e & f) ^ (~e & g);
            var t1 = (hh + S1 + ch + k[j] + w[j]) | 0;
            var S0 = rotr(2, a) ^ rotr(13, a) ^ rotr(22, a);
            var maj = (a & b) ^ (a & c) ^ (b & c);
            var t2 = (S0 + maj) | 0;
            hh = g; g = f; f = e; e = (d + t1) | 0;
            d = c; c = b; b = a; a = (t1 + t2) | 0;
        }
        h[0] = (h[0] + a) | 0; h[1] = (h[1] + b) | 0; h[2] = (h[2] + c) | 0; h[3] = (h[3] + d) | 0;
        h[4] = (h[4] + e) | 0; h[5] = (h[5] + f) | 0; h[6] = (h[6] + g) | 0; h[7] = (h[7] + hh) | 0;
    }
    var out = "";
    for (i = 0; i < 8; i++) {
        out += ("00000000" + (h[i] >>> 0).toString(16)).slice(-8);
    }
    return out;
}

// ---------------- helpers ----------------

// escape text before putting it in the html (stops html/script injection)
function esc(value) {
    return String(value == null ? "" : value)
        .replace(/&/g, "&amp;")
        .replace(/</g, "&lt;")
        .replace(/>/g, "&gt;")
        .replace(/"/g, "&quot;")
        .replace(/'/g, "&#39;");
}

function findUser(id) {
    for (var i = 0; i < data.users.length; i++) {
        if (data.users[i].id == id) return data.users[i];
    }
    return null;
}

function findEvent(id) {
    for (var i = 0; i < data.events.length; i++) {
        if (data.events[i].id == id) return data.events[i];
    }
    return null;
}

function eventRegistrations(eventId) {
    return data.registrations.filter(function (r) { return r.eventId == eventId; });
}

function studentRegistration(eventId, studentId) {
    for (var i = 0; i < data.registrations.length; i++) {
        var r = data.registrations[i];
        if (r.eventId == eventId && r.studentId == studentId) return r;
    }
    return null;
}

function newTicketCode() {
    var code;
    do {
        var nums = new Uint8Array(4);
        crypto.getRandomValues(nums);
        code = "CE-";
        for (var i = 0; i < nums.length; i++) {
            code += ("0" + nums[i].toString(16)).slice(-2).toUpperCase();
        }
    } while (data.registrations.some(function (r) { return r.ticketCode == code; }));
    return code;
}

function statusBadge(status) {
    var css = "bg-warning text-dark";
    if (status == "Approved") css = "bg-success";
    if (status == "Rejected") css = "bg-danger";
    return '<span class="badge ' + css + '">' + esc(status) + "</span>";
}

function emailIsValid(email) {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);
}

// read the values of a form into an object
function formValues(form) {
    var values = {};
    var fd = new FormData(form);
    fd.forEach(function (v, k) { values[k] = typeof v == "string" ? v.trim() : v; });
    return values;
}

// ---------------- login ----------------

function currentUser() {
    var id = localStorage.getItem(LOGIN_KEY);
    if (!id) return null;
    var user = findUser(id);
    if (!user || user.blocked || user.waiting) {
        localStorage.removeItem(LOGIN_KEY);
        return null;
    }
    return user;
}

function homeFor(user) {
    if (!user) return "#/";
    if (user.role == "Admin") return "#/admin";
    if (user.role == "Organizer") return "#/organizer";
    return "#/events";
}

// ---------------- messages ----------------

function setMessage(text, type) {
    sessionStorage.setItem("campusEventsMessage", JSON.stringify({ text: text, type: type || "success" }));
}

function showMessage() {
    var box = document.getElementById("flash");
    var saved = sessionStorage.getItem("campusEventsMessage");
    sessionStorage.removeItem("campusEventsMessage");
    if (!saved) {
        box.innerHTML = "";
        return;
    }
    var m = JSON.parse(saved);
    box.innerHTML = '<div class="alert alert-' + (m.type == "error" ? "danger" : "success") + ' alert-dismissible fade show">' +
        esc(m.text) + '<button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button></div>';
}

function go(hash) {
    if (location.hash == hash) showPage();
    else location.hash = hash;
}

// ---------------- navbar ----------------

function drawNavbar(user) {
    var links = "";
    if (user && user.role == "Student") {
        links += navLink("#/events", "Available events") + navLink("#/my-events", "My events");
    }
    if (user && user.role == "Organizer") {
        links += navLink("#/organizer", "My events") + navLink("#/organizer/new", "New event");
    }
    if (user && user.role == "Admin") {
        links += navLink("#/admin", "Dashboard") + navLink("#/admin/users", "Users") + navLink("#/admin/events", "Events");
    }
    document.getElementById("navLinks").innerHTML = links;

    var right = "";
    if (user) {
        right += '<li class="nav-item"><span class="navbar-text">' + esc(user.name) + ' <span class="badge bg-light text-primary ms-1">' + esc(user.role) + "</span></span></li>";
        right += '<li class="nav-item"><button class="btn btn-sm btn-outline-light" data-action="logout">Log out</button></li>';
    } else {
        right += navLink("#/login", "Log in");
        right += '<li class="nav-item"><a class="btn btn-light btn-sm" href="#/register">Sign up</a></li>';
    }
    document.getElementById("navUser").innerHTML = right;
}

function navLink(href, text) {
    var active = location.hash.split("?")[0] == href ? " active" : "";
    return '<li class="nav-item"><a class="nav-link' + active + '" href="' + href + '">' + text + "</a></li>";
}

// ---------------- pages ----------------

function showPage(keepMessage) {
    var user = currentUser();
    var hash = location.hash || "#/";
    var parts = hash.split("?");
    var path = parts[0];
    var query = new URLSearchParams(parts[1] || "");
    var p = path.split("/"); // ["#", "events", "5"]

    var page = "";
    var title = "Campus Events";

    // pages for visitors
    if (path == "#/" || path == "#") {
        if (user) { go(homeFor(user)); return; }
        page = homePage();
    } else if (path == "#/login") {
        if (user) { go(homeFor(user)); return; }
        page = loginPage(); title = "Log in";
    } else if (path == "#/register") {
        if (user) { go(homeFor(user)); return; }
        page = registerPage(); title = "Sign up";
    }
    // student pages
    else if (p[1] == "events" || p[1] == "my-events" || p[1] == "ticket") {
        if (!user) { setMessage("Please log in first.", "error"); go("#/login"); return; }
        if (user.role != "Student") page = deniedPage();
        else if (path == "#/events") { page = eventsPage(user, query); title = "Available events"; }
        else if (p[1] == "events" && p[2]) { page = eventDetailsPage(user, p[2]); title = "Event details"; }
        else if (path == "#/my-events") { page = myEventsPage(user); title = "My events"; }
        else if (p[1] == "ticket" && p[2]) { page = ticketPage(user, p[2]); title = "Ticket"; }
        else page = notFoundPage();
    }
    // organizer pages
    else if (p[1] == "organizer") {
        if (!user) { setMessage("Please log in first.", "error"); go("#/login"); return; }
        if (user.role != "Organizer") page = deniedPage();
        else if (path == "#/organizer") { page = organizerPage(user); title = "My events"; }
        else if (p[2] == "new") { page = eventFormPage(null); title = "New event"; }
        else if (p[2] == "edit" && p[3]) { page = editEventPage(user, p[3]); title = "Edit event"; }
        else if (p[2] == "attendees" && p[3]) { page = attendeesPage(user, p[3]); title = "Attendees"; }
        else page = notFoundPage();
    }
    // admin pages
    else if (p[1] == "admin") {
        if (!user) { setMessage("Please log in first.", "error"); go("#/login"); return; }
        if (user.role != "Admin") page = deniedPage();
        else if (path == "#/admin") { page = adminDashboardPage(); title = "Admin dashboard"; }
        else if (path == "#/admin/users") { page = adminUsersPage(user, query.get("role")); title = "Users"; }
        else if (path == "#/admin/events") { page = adminEventsPage(query.get("status")); title = "All events"; }
        else page = notFoundPage();
    } else {
        page = notFoundPage();
    }

    drawNavbar(user);
    if (keepMessage !== true) showMessage();
    document.getElementById("app").innerHTML = page;
    document.title = title + " - Campus Events";
    window.scrollTo(0, 0);

    var menu = document.getElementById("mainNav");
    if (menu.classList.contains("show")) menu.classList.remove("show");
}

function homePage() {
    return '<div class="hero p-5 mb-4">' +
        '<h1 class="display-5 fw-bold">Campus Events</h1>' +
        '<p class="lead">All university events in one place. Organizers add events, the admin approves them, and students register.</p>' +
        '<a class="btn btn-light btn-lg me-2" href="#/register">Create an account</a>' +
        '<a class="btn btn-outline-light btn-lg" href="#/login">Log in</a></div>' +
        '<div class="row g-4">' +
        '<div class="col-md-4"><div class="card h-100 p-4"><h4>Student</h4><p class="mb-0">Browse available events, register or cancel, and keep your tickets in one place.</p></div></div>' +
        '<div class="col-md-4"><div class="card h-100 p-4"><h4>Organizer</h4><p class="mb-0">Create events with title, place, date and capacity, and follow who registered.</p></div></div>' +
        '<div class="col-md-4"><div class="card h-100 p-4"><h4>Admin</h4><p class="mb-0">Manage all users, review and approve events, and control the whole system.</p></div></div>' +
        "</div>";
}

function loginPage() {
    return '<div class="row justify-content-center"><div class="col-md-6 col-lg-4"><div class="card p-4">' +
        '<h2 class="mb-3">Log in</h2>' +
        '<form data-form="login" novalidate>' +
        '<div class="text-danger mb-2" id="formError"></div>' +
        '<div class="mb-3"><label class="form-label" for="email">Email</label><input class="form-control" id="email" name="email" type="email" autocomplete="username" autofocus></div>' +
        '<div class="mb-3"><label class="form-label" for="password">Password</label><input class="form-control" id="password" name="password" type="password" autocomplete="current-password"></div>' +
        '<button type="submit" class="btn btn-primary w-100">Log in</button>' +
        "</form>" +
        '<p class="mt-3 mb-0 text-center">New here? <a href="#/register">Create an account</a></p>' +
        "</div></div></div>";
}

function registerPage() {
    return '<div class="row justify-content-center"><div class="col-md-6 col-lg-5"><div class="card p-4">' +
        '<h2 class="mb-3">Create account</h2>' +
        '<form data-form="register" novalidate>' +
        '<div class="text-danger mb-2" id="formError"></div>' +
        '<div class="mb-3"><label class="form-label d-block">I am a</label>' +
        '<div class="btn-group w-100" role="group">' +
        '<input type="radio" class="btn-check" name="role" value="Student" id="roleStudent" checked>' +
        '<label class="btn btn-outline-primary" for="roleStudent">Student</label>' +
        '<input type="radio" class="btn-check" name="role" value="Organizer" id="roleOrganizer">' +
        '<label class="btn btn-outline-primary" for="roleOrganizer">Organizer</label>' +
        "</div><div class=\"form-text\">Organizer accounts can log in after the admin approves them.</div></div>" +
        '<div class="mb-3"><label class="form-label" for="name">Full name</label><input class="form-control" id="name" name="name" maxlength="100"></div>' +
        '<div class="mb-3"><label class="form-label" for="email">Email</label><input class="form-control" id="email" name="email" type="email" autocomplete="username"></div>' +
        '<div class="mb-3"><label class="form-label" for="password">Password</label><input class="form-control" id="password" name="password" type="password" autocomplete="new-password"><div class="form-text">At least 6 characters.</div></div>' +
        '<div class="mb-3"><label class="form-label" for="confirm">Confirm password</label><input class="form-control" id="confirm" name="confirm" type="password" autocomplete="new-password"></div>' +
        '<button type="submit" class="btn btn-primary w-100">Sign up</button>' +
        "</form>" +
        '<p class="mt-3 mb-0 text-center">Already have an account? <a href="#/login">Log in</a></p>' +
        "</div></div></div>";
}

function eventsPage(user, query) {
    var search = (query.get("q") || "").trim();
    var category = query.get("category") || "";

    var events = data.events.filter(function (e) {
        if (e.status != "Approved" || isPast(e.end)) return false;
        if (search) {
            var s = search.toLowerCase();
            if (e.title.toLowerCase().indexOf(s) == -1 && e.location.toLowerCase().indexOf(s) == -1) return false;
        }
        if (category && e.category != category) return false;
        return true;
    });
    events.sort(function (a, b) { return new Date(a.start) - new Date(b.start); });

    var categories = [];
    data.events.forEach(function (e) {
        if (e.status == "Approved" && !isPast(e.end) && e.category && categories.indexOf(e.category) == -1) categories.push(e.category);
    });
    categories.sort();

    var html = '<div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2">' +
        '<h2 class="mb-0">Available events</h2>' +
        '<form data-form="search" class="d-flex gap-2">' +
        '<input name="q" value="' + esc(search) + '" class="form-control" placeholder="Search title or place" aria-label="Search">' +
        '<select name="category" class="form-select" aria-label="Category"><option value="">All categories</option>';
    categories.forEach(function (c) {
        html += '<option value="' + esc(c) + '"' + (c == category ? " selected" : "") + ">" + esc(c) + "</option>";
    });
    html += '</select><button class="btn btn-primary">Filter</button></form></div>';

    if (events.length == 0) {
        html += '<div class="alert alert-info">No events found. Check again later.</div>';
        return html;
    }

    html += '<div class="row g-4">';
    events.forEach(function (e) {
        var count = eventRegistrations(e.id).length;
        var left = Math.max(0, e.capacity - count);
        var registered = studentRegistration(e.id, user.id) != null;
        var desc = e.description.length > 110 ? e.description.substring(0, 110) + "..." : e.description;
        html += '<div class="col-md-6 col-lg-4"><div class="card event-card h-100"><div class="card-body">' +
            (e.category ? '<span class="badge bg-info text-dark mb-2">' + esc(e.category) + "</span>" : "") +
            '<h5 class="card-title">' + esc(e.title) + "</h5>" +
            '<p class="text-muted small mb-2">' + showDate(e.start) + "<br>" + esc(e.location) + "</p>" +
            '<p class="card-text">' + esc(desc) + "</p></div>" +
            '<div class="card-footer bg-white d-flex justify-content-between align-items-center">' +
            '<span class="small ' + (left == 0 ? "text-danger" : "text-success") + '">' + (left == 0 ? "Full" : left + " seats left") + "</span>" +
            (registered ? '<span class="badge bg-success">Registered</span>' : "") +
            '<a href="#/events/' + e.id + '" class="btn btn-sm btn-outline-primary">Details</a>' +
            "</div></div></div>";
    });
    html += "</div>";
    return html;
}

function eventDetailsPage(user, id) {
    var e = findEvent(id);
    if (!e || e.status != "Approved") return notFoundPage();
    var count = eventRegistrations(e.id).length;
    var left = Math.max(0, e.capacity - count);
    var reg = studentRegistration(e.id, user.id);
    var organizer = findUser(e.organizerId);

    var button;
    if (reg) {
        button = '<span class="badge bg-success me-2 p-2">You are registered</span>' +
            '<a class="btn btn-outline-primary me-2" href="#/ticket/' + reg.id + '">View ticket</a>' +
            (isPast(e.start) ? "" : '<button class="btn btn-outline-danger" data-action="cancel" data-id="' + e.id + '" data-confirm="Cancel your registration?">Cancel registration</button>');
    } else if (isPast(e.start)) {
        button = '<button class="btn btn-secondary" disabled>Registration closed</button>';
    } else if (left == 0) {
        button = '<button class="btn btn-secondary" disabled>Event is full</button>';
    } else {
        button = '<button class="btn btn-primary btn-lg" data-action="join" data-id="' + e.id + '">Register now</button>';
    }

    return '<a href="#/events" class="btn btn-link px-0 mb-2">&larr; Back to events</a>' +
        '<div class="card p-4">' +
        (e.category ? '<div><span class="badge bg-info text-dark mb-2">' + esc(e.category) + "</span></div>" : "") +
        "<h2>" + esc(e.title) + "</h2>" +
        '<div class="row my-3"><div class="col-md-6">' +
        '<p class="mb-1"><strong>Starts:</strong> ' + showDate(e.start) + "</p>" +
        '<p class="mb-1"><strong>Ends:</strong> ' + showDate(e.end) + "</p>" +
        '<p class="mb-1"><strong>Location:</strong> ' + esc(e.location) + "</p></div>" +
        '<div class="col-md-6">' +
        '<p class="mb-1"><strong>Organizer:</strong> ' + esc(organizer ? organizer.name : "-") + "</p>" +
        '<p class="mb-1"><strong>Seats:</strong> ' + count + " / " + e.capacity + " registered (" + left + " left)</p></div></div>" +
        '<p class="pre-line">' + esc(e.description) + "</p>" +
        "<div>" + button + "</div></div>";
}

function myEventsPage(user) {
    var regs = data.registrations.filter(function (r) { return r.studentId == user.id && findEvent(r.eventId); });
    regs.sort(function (a, b) { return new Date(findEvent(a.eventId).start) - new Date(findEvent(b.eventId).start); });

    var html = '<h2 class="mb-3">My events</h2>';
    if (regs.length == 0) {
        return html + '<div class="alert alert-info">You haven\'t registered in any event yet. <a href="#/events">Browse events</a></div>';
    }
    html += '<div class="card"><div class="table-responsive"><table class="table table-hover align-middle mb-0">' +
        "<thead><tr><th>Event</th><th>Date</th><th>Location</th><th>Ticket</th><th></th></tr></thead><tbody>";
    regs.forEach(function (r) {
        var e = findEvent(r.eventId);
        var started = isPast(e.start);
        html += '<tr class="' + (started ? "text-muted" : "") + '">' +
            "<td>" + esc(e.title) + (e.status != "Approved" ? " " + statusBadge(e.status) : "") + "</td>" +
            "<td>" + showDate(e.start) + "</td>" +
            "<td>" + esc(e.location) + "</td>" +
            '<td><a href="#/ticket/' + r.id + '" class="font-monospace">' + esc(r.ticketCode) + "</a></td>" +
            '<td class="text-end">' +
            (started ? '<span class="badge bg-secondary">Done</span>' :
                '<button class="btn btn-sm btn-outline-danger" data-action="cancel" data-id="' + e.id + '" data-confirm="Cancel your registration in ' + esc(e.title) + '?">Cancel</button>') +
            "</td></tr>";
    });
    html += "</tbody></table></div></div>";
    return html;
}

function ticketPage(user, id) {
    var r = null;
    for (var i = 0; i < data.registrations.length; i++) {
        if (data.registrations[i].id == id && data.registrations[i].studentId == user.id) r = data.registrations[i];
    }
    if (!r) return notFoundPage();
    var e = findEvent(r.eventId);
    if (!e) return notFoundPage();

    return '<div class="card ticket mx-auto p-4 text-center">' +
        '<p class="text-uppercase text-muted small mb-1">Campus Events - Entry ticket</p>' +
        "<h3>" + esc(e.title) + "</h3>" +
        '<p class="mb-1">' + showDate(e.start) + "</p>" +
        "<p>" + esc(e.location) + "</p><hr>" +
        '<p class="mb-1">' + esc(user.name) + "</p>" +
        '<div class="ticket-code my-2">' + esc(r.ticketCode) + "</div>" +
        '<p class="small text-muted mb-0">Registered on ' + showDate(r.date) + "</p></div>" +
        '<div class="text-center mt-3 no-print">' +
        '<button class="btn btn-outline-primary me-2" data-action="print">Print</button>' +
        '<a class="btn btn-primary" href="#/my-events">My events</a></div>';
}

function organizerPage(user) {
    var events = data.events.filter(function (e) { return e.organizerId == user.id; });
    events.sort(function (a, b) { return new Date(b.start) - new Date(a.start); });

    var html = '<div class="d-flex justify-content-between align-items-center mb-3">' +
        '<h2 class="mb-0">My events</h2><a href="#/organizer/new" class="btn btn-primary">+ New event</a></div>';
    if (events.length == 0) {
        return html + '<div class="alert alert-info">You haven\'t created any events yet.</div>';
    }
    html += '<div class="card"><div class="table-responsive"><table class="table table-hover align-middle mb-0">' +
        "<thead><tr><th>Title</th><th>Date</th><th>Location</th><th>Registered</th><th>Status</th><th></th></tr></thead><tbody>";
    events.forEach(function (e) {
        html += "<tr><td>" + esc(e.title) + "</td><td>" + showDate(e.start) + "</td><td>" + esc(e.location) + "</td>" +
            "<td>" + eventRegistrations(e.id).length + " / " + e.capacity + "</td>" +
            "<td>" + statusBadge(e.status) + "</td>" +
            '<td class="text-end text-nowrap">' +
            '<a href="#/organizer/attendees/' + e.id + '" class="btn btn-sm btn-outline-secondary me-1">Attendees</a>' +
            '<a href="#/organizer/edit/' + e.id + '" class="btn btn-sm btn-outline-primary me-1">Edit</a>' +
            '<button class="btn btn-sm btn-outline-danger" data-action="delete-event" data-id="' + e.id + '" data-confirm="Delete \'' + esc(e.title) + '\'? All registrations will be removed.">Delete</button>' +
            "</td></tr>";
    });
    html += "</tbody></table></div></div>";
    return html;
}

function editEventPage(user, id) {
    var e = findEvent(id);
    if (!e || e.organizerId != user.id) return notFoundPage();
    return eventFormPage(e);
}

function eventFormPage(e) {
    var isNew = e == null;
    if (isNew) {
        e = { id: "", title: "", description: "", location: "", category: "", start: dayFromNow(7, 10), end: dayFromNow(7, 12), capacity: 50 };
    }
    return '<div class="row justify-content-center"><div class="col-lg-8"><div class="card p-4">' +
        '<h2 class="mb-3">' + (isNew ? "New event" : "Edit event") + "</h2>" +
        '<form data-form="event" data-id="' + e.id + '" novalidate>' +
        '<div class="text-danger mb-2" id="formError"></div>' +
        '<div class="mb-3"><label class="form-label" for="title">Title</label><input class="form-control" id="title" name="title" maxlength="150" value="' + esc(e.title) + '"></div>' +
        '<div class="mb-3"><label class="form-label" for="description">Description</label><textarea class="form-control" id="description" name="description" rows="4" maxlength="2000">' + esc(e.description) + "</textarea></div>" +
        '<div class="row"><div class="col-md-6 mb-3"><label class="form-label" for="location">Location</label><input class="form-control" id="location" name="location" maxlength="200" value="' + esc(e.location) + '"></div>' +
        '<div class="col-md-6 mb-3"><label class="form-label" for="category">Category</label><input class="form-control" id="category" name="category" list="categories" maxlength="50" placeholder="e.g. Technology" value="' + esc(e.category) + '">' +
        '<datalist id="categories"><option>Technology</option><option>Career</option><option>Sports</option><option>Culture</option><option>Workshop</option></datalist></div></div>' +
        '<div class="row"><div class="col-md-4 mb-3"><label class="form-label" for="start">Start date</label><input class="form-control" id="start" name="start" type="datetime-local" value="' + esc(e.start) + '"></div>' +
        '<div class="col-md-4 mb-3"><label class="form-label" for="end">End date</label><input class="form-control" id="end" name="end" type="datetime-local" value="' + esc(e.end) + '"></div>' +
        '<div class="col-md-4 mb-3"><label class="form-label" for="capacity">Capacity (max attendees)</label><input class="form-control" id="capacity" name="capacity" type="number" min="1" max="100000" value="' + esc(e.capacity) + '"></div></div>' +
        (isNew ? '<p class="small text-muted">New events are reviewed by the admin before students can see them.</p>' : "") +
        '<button type="submit" class="btn btn-primary">Save</button> ' +
        '<a href="#/organizer" class="btn btn-link">Cancel</a>' +
        "</form></div></div></div>";
}

function attendeesPage(user, id) {
    var e = findEvent(id);
    if (!e || e.organizerId != user.id) return notFoundPage();
    var regs = eventRegistrations(e.id);
    regs.sort(function (a, b) { return new Date(a.date) - new Date(b.date); });

    var html = '<a href="#/organizer" class="btn btn-link px-0 mb-2">&larr; Back</a>' +
        "<h2>" + esc(e.title) + ' <small class="text-muted fs-6">(' + regs.length + " / " + e.capacity + " registered)</small></h2>";
    if (regs.length == 0) {
        return html + '<div class="alert alert-info mt-3">No students registered yet.</div>';
    }
    html += '<div class="card mt-3"><div class="table-responsive"><table class="table mb-0">' +
        "<thead><tr><th>#</th><th>Student</th><th>Email</th><th>Ticket</th><th>Registered on</th></tr></thead><tbody>";
    regs.forEach(function (r, i) {
        var s = findUser(r.studentId);
        html += "<tr><td>" + (i + 1) + "</td><td>" + esc(s ? s.name : "-") + "</td><td>" + esc(s ? s.email : "-") + "</td>" +
            '<td class="font-monospace">' + esc(r.ticketCode) + "</td><td>" + showDate(r.date) + "</td></tr>";
    });
    html += "</tbody></table></div></div>";
    return html;
}

function adminDashboardPage() {
    var students = data.users.filter(function (u) { return u.role == "Student"; }).length;
    var organizers = data.users.filter(function (u) { return u.role == "Organizer"; }).length;
    var pending = data.events.filter(function (e) { return e.status == "Pending"; });
    pending.sort(function (a, b) { return new Date(a.created) - new Date(b.created); });

    var waiting = data.users.filter(function (u) { return u.waiting; });

    var html = '<h2 class="mb-3">Admin dashboard</h2><div class="row g-3 mb-4">' +
        statBox("Students", students, "") +
        statBox("Organizers", organizers, "") +
        statBox("Events", data.events.length, "") +
        statBox("Pending review", pending.length, "text-warning") +
        statBox("Registrations", data.registrations.length, "") +
        "</div>";
    if (waiting.length > 0) {
        html += '<div class="card p-3 mb-4"><div class="d-flex justify-content-between"><h5>New organizers waiting for approval</h5><a href="#/admin/users?role=Organizer">See all</a></div>' +
            '<table class="table align-middle mb-0"><tbody>';
        waiting.forEach(function (u) {
            html += "<tr><td><strong>" + esc(u.name) + '</strong><br><span class="small text-muted">' + esc(u.email) + "</span></td>" +
                '<td class="text-end text-nowrap">' +
                '<button class="btn btn-sm btn-success me-1" data-action="approve-user" data-id="' + u.id + '">Approve</button>' +
                '<button class="btn btn-sm btn-outline-danger" data-action="delete-user" data-id="' + u.id + '" data-confirm="Delete the account of ' + esc(u.name) + '?">Reject</button>' +
                "</td></tr>";
        });
        html += "</tbody></table></div>";
    }
    html += '<div class="card p-3"><div class="d-flex justify-content-between"><h5>Waiting for review</h5><a href="#/admin/events?status=Pending">See all</a></div>';
    if (pending.length == 0) {
        html += '<p class="text-muted mb-0">Nothing to review.</p>';
    } else {
        html += '<table class="table align-middle mb-0"><tbody>';
        pending.slice(0, 5).forEach(function (e) {
            var o = findUser(e.organizerId);
            html += "<tr><td><strong>" + esc(e.title) + '</strong><br><span class="small text-muted">by ' + esc(o ? o.name : "-") + ", " + showDate(e.start) + "</span></td>" +
                '<td class="text-end text-nowrap">' +
                '<button class="btn btn-sm btn-success me-1" data-action="status" data-id="' + e.id + '" data-status="Approved">Approve</button>' +
                '<button class="btn btn-sm btn-outline-danger" data-action="status" data-id="' + e.id + '" data-status="Rejected">Reject</button>' +
                "</td></tr>";
        });
        html += "</tbody></table>";
    }
    html += "</div>";
    return html;
}

function statBox(label, number, css) {
    return '<div class="col-6 col-lg"><div class="card stat-card p-3"><div class="text-muted">' + label + '</div><div class="display-6 ' + css + '">' + number + "</div></div></div>";
}

function adminUsersPage(me, role) {
    var users = data.users.filter(function (u) { return !role || u.role == role; });
    users.sort(function (a, b) { return a.name.localeCompare(b.name); });

    var html = '<div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2"><h2 class="mb-0">Users</h2><div class="btn-group">' +
        '<a href="#/admin/users" class="btn btn-sm ' + (!role ? "btn-primary" : "btn-outline-primary") + '">All</a>';
    ["Admin", "Organizer", "Student"].forEach(function (r) {
        html += '<a href="#/admin/users?role=' + r + '" class="btn btn-sm ' + (role == r ? "btn-primary" : "btn-outline-primary") + '">' + r + "s</a>";
    });
    html += "</div></div>";

    if (users.length == 0) {
        return html + '<div class="alert alert-info">No users found.</div>';
    }
    html += '<div class="card"><div class="table-responsive"><table class="table table-hover align-middle mb-0">' +
        "<thead><tr><th>Name</th><th>Email</th><th>Role</th><th>Joined</th><th>State</th><th></th></tr></thead><tbody>";
    users.forEach(function (u) {
        html += "<tr><td>" + esc(u.name) + "</td><td>" + esc(u.email) + "</td>" +
            '<td><span class="badge bg-secondary">' + esc(u.role) + "</span></td>" +
            "<td>" + new Date(u.created).toLocaleDateString("en-GB", { day: "2-digit", month: "short", year: "numeric" }) + "</td>" +
            "<td>" + (u.waiting ? '<span class="badge bg-warning text-dark">Waiting approval</span>' : u.blocked ? '<span class="badge bg-danger">Blocked</span>' : '<span class="badge bg-success">Active</span>') + "</td>" +
            '<td class="text-end text-nowrap">';
        if (u.role != "Admin") {
            if (u.waiting) html += '<button class="btn btn-sm btn-success me-1" data-action="approve-user" data-id="' + u.id + '">Approve</button>';
            html += '<button class="btn btn-sm btn-outline-warning me-1" data-action="block" data-id="' + u.id + '">' + (u.blocked ? "Unblock" : "Block") + "</button>" +
                '<button class="btn btn-sm btn-outline-danger" data-action="delete-user" data-id="' + u.id + '" data-confirm="Delete ' + esc(u.name) + ' and all their data?">Delete</button>';
        }
        html += "</td></tr>";
    });
    html += "</tbody></table></div></div>";
    return html;
}

function adminEventsPage(status) {
    if (status != "Pending" && status != "Approved" && status != "Rejected") status = "";
    var events = data.events.filter(function (e) { return !status || e.status == status; });
    events.sort(function (a, b) { return new Date(b.created) - new Date(a.created); });

    var html = '<div class="d-flex flex-wrap justify-content-between align-items-center mb-3 gap-2"><h2 class="mb-0">All events</h2><div class="btn-group">' +
        '<a href="#/admin/events" class="btn btn-sm ' + (!status ? "btn-primary" : "btn-outline-primary") + '">All</a>';
    ["Pending", "Approved", "Rejected"].forEach(function (s) {
        html += '<a href="#/admin/events?status=' + s + '" class="btn btn-sm ' + (status == s ? "btn-primary" : "btn-outline-primary") + '">' + s + "</a>";
    });
    html += "</div></div>";

    if (events.length == 0) {
        return html + '<div class="alert alert-info">No events found.</div>';
    }
    html += '<div class="card"><div class="table-responsive"><table class="table table-hover align-middle mb-0">' +
        "<thead><tr><th>Title</th><th>Organizer</th><th>Date</th><th>Registered</th><th>Status</th><th></th></tr></thead><tbody>";
    events.forEach(function (e) {
        var o = findUser(e.organizerId);
        html += "<tr><td><strong>" + esc(e.title) + '</strong><br><span class="small text-muted">' + esc(e.location) + "</span></td>" +
            "<td>" + esc(o ? o.name : "-") + "</td><td>" + showDate(e.start) + "</td>" +
            "<td>" + eventRegistrations(e.id).length + " / " + e.capacity + "</td>" +
            "<td>" + statusBadge(e.status) + "</td>" +
            '<td class="text-end text-nowrap">' +
            (e.status != "Approved" ? '<button class="btn btn-sm btn-success me-1" data-action="status" data-id="' + e.id + '" data-status="Approved">Approve</button>' : "") +
            (e.status != "Rejected" ? '<button class="btn btn-sm btn-outline-warning me-1" data-action="status" data-id="' + e.id + '" data-status="Rejected">Reject</button>' : "") +
            '<button class="btn btn-sm btn-outline-danger" data-action="admin-delete-event" data-id="' + e.id + '" data-confirm="Delete \'' + esc(e.title) + '\'?">Delete</button>' +
            "</td></tr>";
    });
    html += "</tbody></table></div></div>";
    return html;
}

function deniedPage() {
    return '<div class="text-center py-5"><h1 class="display-6">Access denied</h1>' +
        "<p>You don't have permission to open this page.</p>" +
        '<a class="btn btn-primary" href="#/">Back to home</a></div>';
}

function notFoundPage() {
    return '<div class="text-center py-5"><h1 class="display-6">Page not found</h1>' +
        "<p>The page you are looking for doesn't exist or was removed.</p>" +
        '<a class="btn btn-primary" href="#/">Back to home</a></div>';
}

function formError(text) {
    var box = document.getElementById("formError");
    if (box) box.textContent = text;
}

// ---------------- forms ----------------

function onLogin(v) {
    var email = (v.email || "").toLowerCase();
    if (!email || !v.password) return formError("Please enter your email and password.");

    var user = null;
    data.users.forEach(function (u) { if (u.email == email) user = u; });

    if (user && user.lockedUntil && new Date(user.lockedUntil) > new Date()) {
        return formError("Too many wrong tries. This account is locked for 15 minutes.");
    }
    if (!user || user.password != hashPassword(email, v.password)) {
        if (user) {
            user.wrongTries = (user.wrongTries || 0) + 1;
            if (user.wrongTries >= 5) {
                var t = new Date();
                t.setMinutes(t.getMinutes() + 15);
                user.lockedUntil = t.toISOString();
                user.wrongTries = 0;
            }
            saveData();
        }
        return formError("Invalid email or password.");
    }
    if (user.blocked) {
        return formError("This account is blocked. Contact the administrator.");
    }
    if (user.waiting) {
        return formError("Your organizer account is waiting for the admin's approval.");
    }

    user.wrongTries = 0;
    user.lockedUntil = null;
    saveData();
    localStorage.setItem(LOGIN_KEY, user.id);
    setMessage("Welcome back, " + user.name + "!");
    go(homeFor(user));
}

function onRegister(v) {
    var email = (v.email || "").toLowerCase();
    if (v.role != "Student" && v.role != "Organizer") return formError("Choose Student or Organizer.");
    if (!v.name) return formError("Please enter your full name.");
    if (!emailIsValid(email)) return formError("Please enter a valid email.");
    if (!v.password || v.password.length < 6) return formError("Password must be at least 6 characters.");
    if (v.password != v.confirm) return formError("Passwords do not match.");
    if (data.users.some(function (u) { return u.email == email; })) return formError("This email is already registered.");

    var user = { id: newId(), name: v.name, email: email, password: hashPassword(email, v.password), role: v.role, blocked: false, wrongTries: 0, created: new Date().toISOString() };
    // organizers wait for the admin before they can log in
    if (v.role == "Organizer") user.waiting = true;
    data.users.push(user);
    saveData();
    if (user.waiting) {
        setMessage("Your organizer account was sent to the admin. You can log in after it is approved.");
        return go("#/login");
    }
    localStorage.setItem(LOGIN_KEY, user.id);
    setMessage("Welcome, " + user.name + "! Your account was created.");
    go(homeFor(user));
}

function onSaveEvent(form, v) {
    var user = currentUser();
    if (!user || user.role != "Organizer") return go("#/");

    var id = form.getAttribute("data-id");
    var old = id ? findEvent(id) : null;
    if (id && (!old || old.organizerId != user.id)) return go("#/organizer");

    var capacity = Number(v.capacity);
    if (!v.title) return formError("Title is required.");
    if (!v.description) return formError("Description is required.");
    if (!v.location) return formError("Location is required.");
    if (!v.start || isNaN(new Date(v.start))) return formError("Please choose a start date.");
    if (!v.end || isNaN(new Date(v.end))) return formError("Please choose an end date.");
    if (new Date(v.end) <= new Date(v.start)) return formError("End date must be after start date.");
    if (!old && isPast(v.start)) return formError("Start date must be in the future.");
    if (!Number.isInteger(capacity) || capacity < 1 || capacity > 100000) return formError("Capacity must be a whole number between 1 and 100000.");
    if (old) {
        var count = eventRegistrations(old.id).length;
        if (capacity < count) return formError(count + " students are already registered, capacity can't be less than that.");
    }

    var e = old || { id: newId(), status: "Pending", organizerId: user.id, created: new Date().toISOString() };
    e.title = v.title;
    e.description = v.description;
    e.location = v.location;
    e.category = v.category;
    e.start = v.start;
    e.end = v.end;
    e.capacity = capacity;

    if (old) {
        if (old.status == "Rejected") old.status = "Pending"; // goes back to the admin
        setMessage("Event updated.");
    } else {
        data.events.push(e);
        setMessage("Event created. Students will see it after the admin approves it.");
    }
    saveData();
    go("#/organizer");
}

// ---------------- buttons ----------------

function onAction(action, id, button) {
    var user = currentUser();

    if (action == "logout") {
        localStorage.removeItem(LOGIN_KEY);
        setMessage("You have logged out.");
        go("#/");
        return;
    }
    if (action == "print") {
        window.print();
        return;
    }
    if (!user) return go("#/login");

    // student
    if (action == "join" && user.role == "Student") {
        var e = findEvent(id);
        if (!e || e.status != "Approved") return go("#/events");
        if (isPast(e.start)) setMessage("Registration is closed for this event.", "error");
        else if (studentRegistration(e.id, user.id)) setMessage("You are already registered in this event.", "error");
        else if (eventRegistrations(e.id).length >= e.capacity) setMessage("Sorry, this event is full.", "error");
        else {
            var reg = { id: newId(), eventId: e.id, studentId: user.id, ticketCode: newTicketCode(), date: new Date().toISOString() };
            data.registrations.push(reg);
            saveData();
            setMessage("Registered successfully! Here is your ticket.");
            return go("#/ticket/" + reg.id);
        }
        return go("#/events/" + e.id);
    }
    if (action == "cancel" && user.role == "Student") {
        var r = studentRegistration(id, user.id);
        var ev = findEvent(id);
        if (!r || !ev) return go("#/my-events");
        if (isPast(ev.start)) {
            setMessage("You can't cancel after the event has started.", "error");
        } else {
            data.registrations = data.registrations.filter(function (x) { return x.id != r.id; });
            saveData();
            setMessage("Your registration was cancelled.");
        }
        return go("#/my-events");
    }

    // organizer
    if (action == "delete-event" && user.role == "Organizer") {
        var mine = findEvent(id);
        if (mine && mine.organizerId == user.id) {
            deleteEvent(mine.id);
            setMessage("Event deleted.");
        }
        return go("#/organizer");
    }

    // admin
    if (user.role == "Admin") {
        if (action == "status") {
            var ae = findEvent(id);
            var newStatus = button.getAttribute("data-status");
            if (ae && (newStatus == "Approved" || newStatus == "Rejected")) {
                ae.status = newStatus;
                saveData();
                setMessage('"' + ae.title + '" is now ' + newStatus + ".");
            }
            return showPage();
        }
        if (action == "admin-delete-event") {
            if (findEvent(id)) {
                deleteEvent(id);
                setMessage("Event deleted.");
            }
            return showPage();
        }
        if (action == "approve-user") {
            var au = findUser(id);
            if (au && au.waiting) {
                au.waiting = false;
                saveData();
                setMessage(au.name + " can log in now.");
            }
            return showPage();
        }
        if (action == "block") {
            var bu = findUser(id);
            if (bu && bu.role != "Admin") {
                bu.blocked = !bu.blocked;
                saveData();
                setMessage(bu.name + (bu.blocked ? " was blocked." : " was unblocked."));
            }
            return showPage();
        }
        if (action == "delete-user") {
            var du = findUser(id);
            if (du && du.role != "Admin") {
                data.events.filter(function (x) { return x.organizerId == du.id; }).forEach(function (x) { deleteEvent(x.id); });
                data.registrations = data.registrations.filter(function (x) { return x.studentId != du.id; });
                data.users = data.users.filter(function (x) { return x.id != du.id; });
                saveData();
                setMessage("User deleted.");
            }
            return showPage();
        }
    }
}

function deleteEvent(id) {
    data.registrations = data.registrations.filter(function (r) { return r.eventId != id; });
    data.events = data.events.filter(function (e) { return e.id != id; });
    saveData();
}

// ---------------- start ----------------

document.addEventListener("submit", function (ev) {
    var form = ev.target;
    var name = form.getAttribute("data-form");
    if (!name) return;
    ev.preventDefault();
    loadData(); // in case another tab changed the data
    var v = formValues(form);
    if (name == "login") onLogin(v);
    if (name == "register") onRegister(v);
    if (name == "event") onSaveEvent(form, v);
    if (name == "search") {
        var q = new URLSearchParams();
        if (v.q) q.set("q", v.q);
        if (v.category) q.set("category", v.category);
        var s = q.toString();
        go("#/events" + (s ? "?" + s : ""));
    }
});

document.addEventListener("click", function (ev) {
    var button = ev.target.closest("[data-action]");
    if (!button) return;
    var question = button.getAttribute("data-confirm");
    if (question && !confirm(question)) return;
    loadData();
    onAction(button.getAttribute("data-action"), button.getAttribute("data-id"), button);
});

document.getElementById("resetData").addEventListener("click", function () {
    if (!confirm("This deletes every account, event and registration saved on this device. Continue?")) return;
    localStorage.removeItem(DATA_KEY);
    localStorage.removeItem(LOGIN_KEY);
    loadData();
    setMessage("All data was reset.");
    go("#/");
});

// another tab saved something: reload the data and redraw
window.addEventListener("storage", function () {
    loadData();
    showPage(true);
});

window.addEventListener("hashchange", function () { showPage(); });

document.getElementById("year").textContent = new Date().getFullYear();
loadData();
showPage();
