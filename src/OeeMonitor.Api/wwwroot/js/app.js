// tablero del OEE Monitor: todo sale de la misma API, sin frameworks
const PLANT_TZ = "America/Monterrey";
const REFRESH_MS = 15000;
const DEMO_MINUTES = 10;
const LIVE_MAX_MINUTES = 15;

const $ = (id) => document.getElementById(id);

const state = {
  view: "day",
  token: sessionStorage.getItem("oee-token"),
  user: null,
  reasons: [],
  demoEndsAt: null,
  refreshTimer: null,
  countdownTimer: null,
};

// ---------- utilidades ----------

const plantToday = () =>
  new Intl.DateTimeFormat("en-CA", { timeZone: PLANT_TZ }).format(new Date());

const timeFmt = new Intl.DateTimeFormat("es-MX", { timeZone: PLANT_TZ, hour: "2-digit", minute: "2-digit" });
const pct = (v) => (v == null ? "—" : (v * 100).toLocaleString("es-MX", { maximumFractionDigits: 1 }));
const num = (v) => v.toLocaleString("es-MX");

function minutesLabel(min) {
  if (min < 60) return `${min.toLocaleString("es-MX", { maximumFractionDigits: 1 })} min`;
  const h = Math.floor(min / 60);
  return `${h} h ${Math.round(min - h * 60)} min`;
}

function esc(text) {
  const d = document.createElement("div");
  d.textContent = text ?? "";
  return d.innerHTML;
}

async function api(path, options = {}) {
  const headers = { ...(options.headers || {}) };
  if (options.body) headers["Content-Type"] = "application/json";
  if (state.token) headers.Authorization = `Bearer ${state.token}`;

  const res = await fetch(path, { ...options, headers });
  const isJson = (res.headers.get("content-type") || "").includes("json");
  const data = isJson ? await res.json() : null;
  return { ok: res.ok, status: res.status, data };
}

// los errores de la API vienen como ProblemDetails: detail trae el mensaje útil
const problemText = (r) => r.data?.detail || r.data?.title || `Error ${r.status}`;

// ---------- datos ----------

// en "Ahora" la ventana arranca con la demo, para no mezclar minutos en que la planta estaba detenida
function liveMinutes() {
  if (!state.demoEndsAt) return LIVE_MAX_MINUTES;
  const demoStart = state.demoEndsAt - DEMO_MINUTES * 60000;
  const elapsed = Math.ceil((Date.now() - demoStart) / 60000);
  return Math.min(Math.max(elapsed, 1), LIVE_MAX_MINUTES);
}

function reportUrl(date) {
  if (state.view === "live") return `/api/reports/oee/live?minutes=${liveMinutes()}`;
  return `/api/reports/oee/${state.view === "day" ? "daily" : "shifts"}?date=${date}`;
}

async function refresh() {
  const date = $("date").value;

  const [report, pareto, downtimes] = await Promise.all([
    api(reportUrl(date)),
    api(`/api/reports/downtimes/pareto?from=${date}&to=${date}`),
    api(`/api/downtimes?date=${date}`),
  ]);

  const items = downtimes.ok ? downtimes.data : [];
  renderBoard(report.ok ? report.data : [], items);
  renderPareto(pareto.ok ? pareto.data : []);
  renderDowntimes(items);

  const at = timeFmt.format(new Date());
  $("updated").textContent = state.view === "live"
    ? `OEE de los últimos ${liveMinutes()} min, actualizado a las ${at}`
    : `Actualizado a las ${at}`;
}

// ---------- tablero ----------

function machineState(code, downtimes) {
  if (downtimes.some((d) => d.machineCode === code && d.endedAt == null)) return ["stopped", "Parada"];
  if (state.demoEndsAt) return ["running", "Produciendo"];
  return ["idle", "Sin señal"];
}

function factorRow(label, value) {
  const width = value == null ? 0 : Math.min(value, 1) * 100;
  return `<div class="factor"><dt>${label}</dt><div class="bar"><i style="width:${width}%"></i></div><dd>${pct(value)}</dd></div>`;
}

function renderBoard(rows, downtimes) {
  const board = $("board");
  const table = $("shift-table");

  if (state.view === "shift") {
    board.hidden = true;
    table.hidden = false;
    renderShiftTable(rows);
    return;
  }

  board.hidden = false;
  table.hidden = true;

  if (rows.length === 0) {
    board.innerHTML = state.view === "live"
      ? `<p class="empty">Sin datos todavía.</p>`
      : `<p class="empty">No hay datos para esta fecha. Si es hoy, arranca la demo y espera un minuto.</p>`;
    return;
  }

  board.innerHTML = rows.map((r) => {
    const [st, label] = machineState(r.machineCode, downtimes);
    return `
      <article class="machine" data-state="${st}">
        <div class="machine-head">
          <span class="machine-code">${esc(r.machineCode)}</span>
          <span class="machine-state">${label}</span>
        </div>
        <p class="oee" aria-label="OEE ${pct(r.oee)} por ciento">${pct(r.oee)}<small>%</small></p>
        <dl class="factors">
          ${factorRow("Disponibilidad", r.availability)}
          ${factorRow("Rendimiento", r.performance)}
          ${factorRow("Calidad", r.quality)}
        </dl>
        <div class="machine-foot">
          <span>${num(r.totalCount)} piezas, ${num(r.badCount)} ${r.badCount === 1 ? "mala" : "malas"}</span>
          <span>${minutesLabel(r.downtimeMinutes)} en paro</span>
        </div>
        ${r.isSuspicious ? `<p class="warn">Rendimiento imposible: revisa el ciclo ideal de esta prensa.</p>` : ""}
      </article>`;
  }).join("");
}

function renderShiftTable(rows) {
  const table = $("shift-table");
  if (rows.length === 0) {
    table.innerHTML = `<p class="empty">No hay datos por turno para esta fecha.</p>`;
    return;
  }

  table.innerHTML = `
    <table>
      <thead><tr><th>Turno</th><th>Prensa</th><th>OEE</th><th>Disponibilidad</th><th>Rendimiento</th><th>Calidad</th><th>Piezas</th><th>Planificado</th></tr></thead>
      <tbody>
        ${rows.map((r) => `
          <tr>
            <td>${esc(r.shiftCode)}</td>
            <td>${esc(r.machineCode)}</td>
            <td class="num">${pct(r.oee)}%</td>
            <td>${pct(r.availability)}%</td>
            <td>${pct(r.performance)}%</td>
            <td>${pct(r.quality)}%</td>
            <td>${num(r.totalCount)}</td>
            <td>${minutesLabel(r.plannedMinutes)}</td>
          </tr>`).join("")}
      </tbody>
    </table>`;
}

// ---------- pareto ----------

function renderPareto(items) {
  const el = $("pareto");
  if (items.length === 0) {
    el.innerHTML = `<p class="empty">Sin paros registrados este día.</p>`;
    return;
  }

  const max = Math.max(...items.map((i) => i.minutes));
  el.innerHTML = items.map((i) => `
    <div class="pareto-row ${i.reason === "Sin clasificar" ? "unclassified" : ""}">
      <span>${esc(i.reason)} <span class="hint">(${i.count})</span></span>
      <div class="pareto-bar"><i style="width:${max > 0 ? (i.minutes / max) * 100 : 0}%"></i></div>
      <span>${minutesLabel(i.minutes)}</span>
    </div>`).join("");
}

// ---------- paros ----------

function reasonSelect(id) {
  const options = state.reasons
    .map((r) => `<option value="${esc(r.code)}">${esc(r.name)}${r.isPlanned ? " (planeado)" : ""}</option>`)
    .join("");
  return `
    <div class="row-actions">
      <select aria-label="Causa del paro ${id}" data-select="${id}">
        <option value="">Elige una causa</option>${options}
      </select>
      <button type="button" class="btn" data-classify="${id}">Guardar</button>
    </div>`;
}

function reasonCell(d) {
  if (d.reasonCode) {
    // solo el supervisor puede cambiar una causa que ya está puesta
    const change = state.user?.role === "Supervisor"
      ? ` <button type="button" class="link" data-change="${d.id}">Cambiar</button>`
      : "";
    return `${esc(d.reasonName)}${change}`;
  }
  if (state.user) return reasonSelect(d.id);
  return `<span class="hint">Sin clasificar</span> <button type="button" class="link" data-login>Entra para clasificar</button>`;
}

function renderDowntimes(items) {
  const body = $("downtimes");
  if (items.length === 0) {
    body.innerHTML = `<tr><td colspan="4" class="empty">Ningún paro de 2 minutos o más este día.</td></tr>`;
    return;
  }

  const now = Date.now();
  body.innerHTML = items.map((d) => {
    const start = new Date(d.startedAt);
    const end = d.endedAt ? new Date(d.endedAt).getTime() : now;
    const duration = minutesLabel((end - start.getTime()) / 60000);
    return `
      <tr data-row="${d.id}">
        <td>${esc(d.machineCode)}</td>
        <td>${timeFmt.format(start)}</td>
        <td>${d.endedAt ? duration : `<span class="open">${duration}, sigue parada</span>`}</td>
        <td>${reasonCell(d)}</td>
      </tr>`;
  }).join("");
}

function setStatus(text, kind) {
  const el = $("classify-status");
  el.textContent = text;
  el.className = `status ${kind || ""}`;
}

async function classify(id) {
  const select = document.querySelector(`[data-select="${id}"]`);
  if (!select.value) {
    setStatus("Elige una causa antes de guardar.", "error");
    select.focus();
    return;
  }

  const r = await api(`/api/downtimes/${id}/reason`, {
    method: "PATCH",
    body: JSON.stringify({ reasonCode: select.value }),
  });

  if (r.status === 401) {
    logout();
    setStatus("Tu sesión expiró. Vuelve a entrar para clasificar.", "error");
    return;
  }
  if (!r.ok) {
    setStatus(problemText(r), "error");
    return;
  }

  const name = select.options[select.selectedIndex].text;
  setStatus(`Paro clasificado como ${name}.`, "ok");
  await refresh();
}

$("downtimes").addEventListener("click", (e) => {
  const t = e.target;
  if (t.dataset.classify) classify(t.dataset.classify);
  if (t.dataset.login !== undefined) openLogin();
  if (t.dataset.change) {
    t.closest("td").innerHTML = reasonSelect(t.dataset.change);
    document.querySelector(`[data-select="${t.dataset.change}"]`).focus();
  }
});

// ---------- sesión ----------

function renderSession() {
  const el = $("session");
  if (!state.user) {
    el.innerHTML = `<button type="button" class="link" id="login-open">Entrar</button>`;
    $("login-open").addEventListener("click", openLogin);
    return;
  }
  el.innerHTML = `<span class="who">Sesión de ${esc(state.user.username)}</span><button type="button" class="link" id="logout">Salir</button>`;
  $("logout").addEventListener("click", () => { logout(); refresh(); });
}

async function loadUser() {
  if (!state.token) return;
  const r = await api("/api/auth/me");
  if (r.ok) state.user = r.data;
  else logout();
}

function logout() {
  state.token = null;
  state.user = null;
  sessionStorage.removeItem("oee-token");
  renderSession();
}

function openLogin() {
  $("login-error").textContent = "";
  $("login").showModal();
}

$("login-cancel").addEventListener("click", () => $("login").close());

$("login-form").addEventListener("submit", async (e) => {
  e.preventDefault();
  const form = new FormData(e.target);
  const r = await api("/api/auth/login", {
    method: "POST",
    body: JSON.stringify({ username: form.get("username"), password: form.get("password") }),
  });

  if (!r.ok) {
    $("login-error").textContent = problemText(r);
    return;
  }

  state.token = r.data.token;
  sessionStorage.setItem("oee-token", state.token);
  await loadUser();
  e.target.reset();
  $("login").close();
  renderSession();
  setStatus("", "");
  await refresh();
});

// ---------- demo ----------

function renderDemo() {
  const section = $("demo");
  const button = $("demo-start");

  if (!state.demoEndsAt) {
    section.dataset.state = "off";
    button.disabled = false;
    button.textContent = "Arrancar demo";
    $("demo-text").textContent =
      "La planta está detenida. Arranca 10 minutos de producción simulada en las 5 prensas para ver el tablero moverse.";
    return;
  }

  const left = Math.max(0, state.demoEndsAt - Date.now());
  const m = Math.floor(left / 60000);
  const s = String(Math.floor((left % 60000) / 1000)).padStart(2, "0");
  section.dataset.state = "on";
  button.disabled = true;
  button.textContent = "Demo en curso";
  $("demo-text").textContent =
    `Produciendo. Quedan ${m}:${s} de demo; el tablero se actualiza cada 15 segundos.`;
}

function startDemoTimers() {
  clearInterval(state.refreshTimer);
  clearInterval(state.countdownTimer);

  state.refreshTimer = setInterval(refresh, REFRESH_MS);
  state.countdownTimer = setInterval(() => {
    if (Date.now() >= state.demoEndsAt) {
      state.demoEndsAt = null;
      clearInterval(state.refreshTimer);
      clearInterval(state.countdownTimer);
      // el worker de la API agrega cada 30 s: una última actualización un poco después
      setTimeout(refresh, 35000);
    }
    renderDemo();
  }, 1000);
}

async function loadDemo() {
  const r = await api("/api/demo");
  state.demoEndsAt = r.ok && r.data.isRunning ? new Date(r.data.endsAt).getTime() : null;
  renderDemo();
  if (state.demoEndsAt) startDemoTimers();
}

$("demo-start").addEventListener("click", async () => {
  $("demo-start").disabled = true;
  const r = await api("/api/demo/start", { method: "POST" });

  if (r.status === 202) {
    state.demoEndsAt = new Date(r.data.endsAt).getTime();
    $("date").value = plantToday();
    setView("live");
    renderDemo();
    startDemoTimers();
    await refresh();
  } else {
    // 409: alguien más ya la arrancó, nos pegamos a esa
    await loadDemo();
  }
});

// ---------- arranque ----------

function setView(view) {
  state.view = view;
  $("date").disabled = view === "live";  // "Ahora" no depende de la fecha
  document.querySelectorAll(".segmented button").forEach((b) =>
    b.setAttribute("aria-pressed", String(b.dataset.view === view)));
}

document.querySelectorAll(".segmented button").forEach((b) =>
  b.addEventListener("click", () => { setView(b.dataset.view); refresh(); }));

$("date").addEventListener("change", refresh);

(async function init() {
  $("date").value = plantToday();
  renderSession();

  const [reasons] = await Promise.all([api("/api/downtimes/reasons"), loadUser(), loadDemo()]);
  state.reasons = reasons.ok ? reasons.data : [];
  // con demo corriendo lo interesante es el momento; sin demo, el día
  setView(state.demoEndsAt ? "live" : "day");
  renderSession();
  await refresh();
})();
