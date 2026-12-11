"""Tocador local de sons para escolher áudio rápido.

Uso (na raiz do projeto):
    python -I tools/audio/ouvir_sons.py                 # abre ArtSource/audio
    python -I tools/audio/ouvir_sons.py <pasta>         # outra pasta
    python -I tools/audio/ouvir_sons.py --port 8766     # outra porta

Sobe um servidor só em 127.0.0.1 (nada sai da máquina) e abre o navegador.
A página decodifica o som com Web Audio e toca em loop sem emenda; os vizinhos
da lista já ficam decodificados, então ↑/↓ troca na hora. Só biblioteca padrão.
Ctrl+C no terminal encerra.
"""

import argparse
import http.server
import json
import mimetypes
import os
import sys
import urllib.parse
import webbrowser
from pathlib import Path

EXTENSOES = {".ogg", ".wav", ".mp3", ".flac", ".m4a", ".opus"}
mimetypes.add_type("audio/ogg", ".ogg")
mimetypes.add_type("audio/ogg", ".opus")
mimetypes.add_type("audio/wav", ".wav")
mimetypes.add_type("audio/flac", ".flac")

PAGINA = r"""<!DOCTYPE html>
<html lang="pt-BR"><head><meta charset="utf-8"><title>Ouvir sons</title>
<style>
  :root { color-scheme: dark; --bg:#16130f; --painel:#211c16; --linha:#2e271f; --sel:#6b4a1f; --txt:#eadfcc; --fraco:#9a8b74; --acento:#f0a63a; }
  * { box-sizing: border-box; }
  body { margin:0; font:14px/1.35 system-ui, sans-serif; background:var(--bg); color:var(--txt); display:flex; flex-direction:column; height:100vh; }
  header { padding:10px 14px; background:var(--painel); border-bottom:1px solid var(--linha); display:flex; gap:12px; align-items:center; flex-wrap:wrap; }
  header input[type=search] { flex:1; min-width:220px; padding:7px 10px; background:var(--bg); color:var(--txt); border:1px solid var(--linha); border-radius:6px; font-size:14px; }
  header label { color:var(--fraco); display:flex; gap:6px; align-items:center; white-space:nowrap; }
  #agora { padding:8px 14px; background:var(--painel); border-bottom:1px solid var(--linha); }
  #nome { font-weight:600; }
  #info { color:var(--fraco); font-size:12px; }
  #barra { height:4px; background:var(--linha); margin-top:6px; border-radius:2px; overflow:hidden; }
  #progresso { height:100%; width:0; background:var(--acento); }
  #lista { flex:1; overflow:auto; outline:none; }
  .pasta { padding:10px 14px 4px; color:var(--acento); font-size:12px; text-transform:uppercase; letter-spacing:.04em; position:sticky; top:0; background:var(--bg); }
  .item { padding:4px 14px 4px 24px; cursor:pointer; display:flex; justify-content:space-between; gap:10px; }
  .item:hover { background:var(--linha); }
  .item.sel { background:var(--sel); }
  .item .dur { color:var(--fraco); font-variant-numeric:tabular-nums; }
  .item.fav .n::before { content:"★ "; color:var(--acento); }
  footer { padding:6px 14px; background:var(--painel); border-top:1px solid var(--linha); color:var(--fraco); font-size:12px; }
  kbd { background:var(--linha); border-radius:3px; padding:0 4px; color:var(--txt); }
  button { background:var(--linha); color:var(--txt); border:1px solid #3d3428; border-radius:5px; padding:5px 10px; cursor:pointer; }
</style></head>
<body>
<header>
  <button id="pausa" title="Espaço">⏸ pausar</button>
  <button id="parar" title="Esc">⏹ parar</button>
  <input id="busca" type="search" placeholder="Filtrar (nome ou pasta)…   tecla /">
  <label><input id="loop" type="checkbox" checked> loop</label>
  <label title="Tira o silêncio do começo e do fim do arquivo no loop"><input id="corta" type="checkbox" checked> cortar silêncio</label>
  <label title="Silêncio depois que o som acaba, antes de tocar de novo (teclas - e +)">pausa entre toques
    <input id="pausaLoop" type="range" min="0" max="5000" step="50" value="1000"> <span id="pausaTxt"></span></label>
  <label>volume <input id="vol" type="range" min="0" max="1" step="0.01" value="0.7"></label>
  <label><input id="soFav" type="checkbox"> só ★</label>
  <button id="copiar" title="Copia os caminhos dos favoritos">copiar ★</button>
</header>
<div id="agora"><div id="nome">Clique na lista ou use ↑/↓</div><div id="info"></div><div id="barra"><div id="progresso"></div></div></div>
<div id="lista" tabindex="0"></div>
<footer>
  <kbd>↑</kbd>/<kbd>↓</kbd> troca e toca · <kbd>PgUp</kbd>/<kbd>PgDn</kbd> pula 10 ·
  <kbd>←</kbd>/<kbd>→</kbd> pasta anterior/próxima · <kbd>Espaço</kbd> pausa · <kbd>Esc</kbd> para · <kbd>Enter</kbd> recomeça ·
  <kbd>L</kbd> loop · <kbd>-</kbd>/<kbd>+</kbd> menos/mais pausa entre toques · <kbd>F</kbd> favorito · <kbd>/</kbd> filtrar (<kbd>Esc</kbd> sai do filtro) · clicar no som tocando pausa
</footer>
<script>
const ctx = new AudioContext();
const ganho = ctx.createGain(); ganho.connect(ctx.destination);
const $ = id => document.getElementById(id);
const cache = new Map();      // caminho -> Promise<AudioBuffer>
const ordemCache = [];        // para limitar memória
let todos = [], visiveis = [], atual = -1, fonte = null, inicio = 0, pausadoEm = null;
let bufAtual = null;          // som original decodificado
let bufTocando = null;        // o que está tocando (no loop: recortado + intervalo)
const montados = new WeakMap();
let pedido = 0;               // cada seleção/parada invalida o carregamento anterior
let favs = new Set(JSON.parse(localStorage.getItem("favs") || "[]"));
$("pausaLoop").value = localStorage.getItem("pausaLoop") ?? 1000;
$("corta").checked = localStorage.getItem("corta") !== "0";

// trecho com som de verdade: ignora o que estiver abaixo de ~-54 dB nas pontas
function recorte(buf) {
  const lim = 0.002, n = buf.length; let ini = n, fim = 0;
  for (let c = 0; c < buf.numberOfChannels; c++) {
    const d = buf.getChannelData(c);
    let i = 0; while (i < n && Math.abs(d[i]) < lim) i++;
    let j = n - 1; while (j > i && Math.abs(d[j]) < lim) j--;
    if (i < ini) ini = i; if (j + 1 > fim) fim = j + 1;
  }
  return fim > ini ? [ini, fim] : [0, n];
}

// No loop monta um buffer "som + pausa" e deixa o Web Audio repetir sem emenda.
function montar(buf) {
  if (!$("loop").checked) return buf;
  const [ini, fim] = $("corta").checked ? recorte(buf) : [0, buf.length];
  const pausa = Math.round(+$("pausaLoop").value / 1000 * buf.sampleRate);
  const chave = ini + "|" + fim + "|" + pausa, m = montados.get(buf);
  if (m && m.chave === chave) return m.buf;
  const out = ctx.createBuffer(buf.numberOfChannels, fim - ini + pausa, buf.sampleRate);
  for (let c = 0; c < buf.numberOfChannels; c++) out.getChannelData(c).set(buf.getChannelData(c).subarray(ini, fim));
  montados.set(buf, { chave, buf: out });
  return out;
}
function mostrarPausa() { $("pausaTxt").textContent = (+$("pausaLoop").value / 1000).toFixed(2) + " s"; }
function remontar() {   // mudou loop/corte/pausa: aplica já no som que está tocando
  localStorage.setItem("pausaLoop", $("pausaLoop").value);
  localStorage.setItem("corta", $("corta").checked ? "1" : "0");
  mostrarPausa(); if (fonte && bufAtual) tocar(bufAtual);
}
function mudarPausa(ms) { $("pausaLoop").value = Math.max(0, Math.min(5000, ms)); remontar(); }

function carregar(c) {
  if (cache.has(c)) return cache.get(c);
  const p = fetch("/arquivo?c=" + encodeURIComponent(c))
    .then(r => { if (!r.ok) throw new Error(r.status); return r.arrayBuffer(); })
    .then(b => ctx.decodeAudioData(b));
  p.catch(() => cache.delete(c));
  cache.set(c, p); ordemCache.push(c);
  while (ordemCache.length > 80) cache.delete(ordemCache.shift());
  return p;
}

function parar() { if (fonte) { fonte.onended = null; try { fonte.stop(); } catch {} fonte.disconnect(); fonte = null; } estado(); }
function estado() { $("pausa").textContent = fonte ? "⏸ pausar" : "▶ tocar"; }
function pararTudo() { pedido++; parar(); pausadoEm = 0; $("progresso").style.width = "0"; }

function tocar(buf, offset = 0) {
  parar();
  if (ctx.state === "suspended") ctx.resume();
  const t = montar(buf);
  if (offset >= t.duration) offset = 0;
  fonte = ctx.createBufferSource();
  fonte.buffer = t; fonte.loop = $("loop").checked;
  fonte.connect(ganho);
  fonte.start(0, offset);
  inicio = ctx.currentTime - offset; pausadoEm = null; bufAtual = buf; bufTocando = t;
  const esta = fonte;
  fonte.onended = () => { if (fonte === esta) { fonte = null; estado(); } };
  estado();
}

async function selecionar(i, focar = true) {
  if (!visiveis.length) return;
  atual = Math.max(0, Math.min(visiveis.length - 1, i));
  document.querySelectorAll(".item.sel").forEach(e => e.classList.remove("sel"));
  const el = document.querySelector(`.item[data-i="${atual}"]`);
  if (el) { el.classList.add("sel"); if (focar) el.scrollIntoView({ block: "nearest" }); }
  const s = visiveis[atual], meu = ++pedido;
  $("nome").textContent = s.nome; $("info").textContent = s.pasta + " · carregando…";
  for (let d = 1; d <= 3; d++) {           // já decodifica os vizinhos
    if (visiveis[atual + d]) carregar(visiveis[atual + d].c);
    if (visiveis[atual - d]) carregar(visiveis[atual - d].c);
  }
  try {
    const buf = await carregar(s.c);
    if (meu !== pedido) return;            // usuário já trocou ou parou
    tocar(buf);
    $("info").textContent = `${s.pasta} · ${buf.duration.toFixed(2)} s · ${buf.sampleRate} Hz · ${buf.numberOfChannels === 1 ? "mono" : "estéreo"} · ${(s.tam/1024).toFixed(0)} KB`;
    if (el) el.querySelector(".dur").textContent = buf.duration.toFixed(2) + " s";
  } catch (e) {
    parar(); $("info").textContent = s.pasta + " · não deu para decodificar este arquivo (" + e.message + ")";
  }
}

function desenhar() {
  const f = $("busca").value.toLowerCase().split(/\s+/).filter(Boolean);
  const soFav = $("soFav").checked;
  const atualC = visiveis[atual]?.c;
  visiveis = todos.filter(s => (!soFav || favs.has(s.c)) && f.every(t => s.c.toLowerCase().includes(t)));
  const html = []; let pasta = null;
  visiveis.forEach((s, i) => {
    if (s.pasta !== pasta) { pasta = s.pasta; html.push(`<div class="pasta">${esc(pasta || "(raiz)")}</div>`); }
    html.push(`<div class="item${favs.has(s.c) ? " fav" : ""}" data-i="${i}"><span class="n">${esc(s.nome)}</span><span class="dur"></span></div>`);
  });
  $("lista").innerHTML = html.join("") || `<div class="pasta">nada encontrado</div>`;
  atual = visiveis.findIndex(s => s.c === atualC);
  if (atual >= 0) document.querySelector(`.item[data-i="${atual}"]`)?.classList.add("sel");
}
const esc = t => t.replace(/[&<>"]/g, c => ({ "&":"&amp;", "<":"&lt;", ">":"&gt;", '"':"&quot;" }[c]));

function pularPasta(dir) {
  if (!visiveis.length) return;
  const p = visiveis[Math.max(atual, 0)].pasta;
  let i = Math.max(atual, 0);
  if (dir > 0) { while (i < visiveis.length && visiveis[i].pasta === p) i++; if (i >= visiveis.length) return; }
  else {
    while (i > 0 && visiveis[i - 1].pasta === p) i--;        // começo da pasta atual
    if (i === 0) return; const q = visiveis[i - 1].pasta;
    i--; while (i > 0 && visiveis[i - 1].pasta === q) i--;   // começo da anterior
  }
  selecionar(i);
}

function pausarOuSeguir() {
  if (!bufAtual) return;
  if (fonte) { pausadoEm = (ctx.currentTime - inicio) % bufTocando.duration; parar(); }
  else tocar(bufAtual, pausadoEm ?? 0);
}

$("lista").addEventListener("click", e => {
  const it = e.target.closest(".item"); if (!it) return;
  if (+it.dataset.i === atual && bufAtual) pausarOuSeguir(); else selecionar(+it.dataset.i, false);
  $("lista").focus();
});
$("pausa").addEventListener("click", () => { pausarOuSeguir(); $("lista").focus(); });
$("parar").addEventListener("click", () => { pararTudo(); $("lista").focus(); });
["loop", "corta", "pausaLoop", "vol", "soFav"].forEach(id => $(id).addEventListener("change", () => $("lista").focus()));
$("busca").addEventListener("input", desenhar);
$("soFav").addEventListener("change", desenhar);
$("vol").addEventListener("input", e => ganho.gain.value = +e.target.value);
$("loop").addEventListener("change", remontar);
$("corta").addEventListener("change", remontar);
$("pausaLoop").addEventListener("input", mostrarPausa);
$("pausaLoop").addEventListener("change", remontar);
$("copiar").addEventListener("click", () => {
  const t = [...favs].sort().join("\n");
  navigator.clipboard.writeText(t).then(() => $("info").textContent = `${favs.size} caminho(s) copiado(s)`);
});

// o navegador só libera o som depois de um gesto na página
["keydown", "pointerdown"].forEach(t => document.addEventListener(t, () => { if (ctx.state !== "running") ctx.resume(); }, true));

document.addEventListener("keydown", e => {
  const naBusca = document.activeElement === $("busca");
  if (naBusca) {
    if (e.key === "Escape" || e.key === "Enter" || e.key === "ArrowDown") {
      e.preventDefault(); $("lista").focus();
      if (e.key !== "Escape" && atual < 0) selecionar(0);
    }
    return;
  }
  const k = e.key;
  if (k === "Escape") { e.preventDefault(); pararTudo(); }
  else if (k === "ArrowDown") { e.preventDefault(); selecionar(atual + 1); }
  else if (k === "ArrowUp") { e.preventDefault(); selecionar(atual - 1); }
  else if (k === "PageDown") { e.preventDefault(); selecionar(atual + 10); }
  else if (k === "PageUp") { e.preventDefault(); selecionar(atual - 10); }
  else if (k === "Home") { e.preventDefault(); selecionar(0); }
  else if (k === "End") { e.preventDefault(); selecionar(visiveis.length - 1); }
  else if (k === "ArrowRight") { e.preventDefault(); pularPasta(1); }
  else if (k === "ArrowLeft") { e.preventDefault(); pularPasta(-1); }
  else if (k === " ") { e.preventDefault(); pausarOuSeguir(); }
  else if (k === "Enter") { e.preventDefault(); if (bufAtual) tocar(bufAtual); }
  else if (k === "l" || k === "L") { $("loop").checked = !$("loop").checked; remontar(); }
  else if (k === "-" || k === "+" || k === "=") { mudarPausa(+$("pausaLoop").value + (k === "-" ? -250 : 250)); }
  else if (k === "f" || k === "F") {
    const s = visiveis[atual]; if (!s) return;
    favs.has(s.c) ? favs.delete(s.c) : favs.add(s.c);
    localStorage.setItem("favs", JSON.stringify([...favs]));
    document.querySelector(`.item[data-i="${atual}"]`)?.classList.toggle("fav", favs.has(s.c));
  }
  else if (k === "/") { e.preventDefault(); $("busca").focus(); $("busca").select(); }
});

(function anima() {
  if (fonte && bufTocando) {
    const t = (ctx.currentTime - inicio), d = bufTocando.duration;
    const p = fonte.loop ? (t % d) : Math.min(t, d);
    $("progresso").style.width = (100 * p / d) + "%";
  }
  requestAnimationFrame(anima);
})();

fetch("/lista").then(r => r.json()).then(d => {
  todos = d.arquivos; document.title = "Ouvir sons — " + d.raiz;
  ganho.gain.value = +$("vol").value; mostrarPausa();
  desenhar(); $("lista").focus();
  $("info").textContent = `${todos.length} sons em ${d.raiz}`;
});
</script>
</body></html>
"""


def listar(raiz: Path):
    arquivos = []
    for dirpath, dirnames, filenames in os.walk(raiz):
        dirnames.sort(key=str.lower)
        for nome in sorted(filenames, key=chave_natural):
            p = Path(dirpath) / nome
            if p.suffix.lower() not in EXTENSOES:
                continue
            rel = p.relative_to(raiz).as_posix()
            pasta = Path(rel).parent.as_posix()
            arquivos.append({
                "c": rel,
                "nome": nome,
                "pasta": "" if pasta == "." else pasta,
                "tam": p.stat().st_size,
            })
    return arquivos


def chave_natural(texto: str):
    """'som2' antes de 'som10'."""
    import re
    return [int(t) if t.isdigit() else t.lower() for t in re.split(r"(\d+)", texto)]


def criar_handler(raiz: Path):
    raiz = raiz.resolve()

    class Handler(http.server.BaseHTTPRequestHandler):
        def log_message(self, *args):
            pass

        def _enviar(self, codigo, tipo, corpo: bytes):
            self.send_response(codigo)
            self.send_header("Content-Type", tipo)
            self.send_header("Content-Length", str(len(corpo)))
            self.send_header("Cache-Control", "no-store")
            self.end_headers()
            self.wfile.write(corpo)

        def do_GET(self):
            url = urllib.parse.urlsplit(self.path)
            if url.path == "/":
                self._enviar(200, "text/html; charset=utf-8", PAGINA.encode("utf-8"))
            elif url.path == "/lista":
                dados = {"raiz": str(raiz), "arquivos": listar(raiz)}
                self._enviar(200, "application/json; charset=utf-8",
                             json.dumps(dados, ensure_ascii=False).encode("utf-8"))
            elif url.path == "/arquivo":
                c = urllib.parse.parse_qs(url.query).get("c", [""])[0]
                alvo = (raiz / c).resolve()
                # só arquivos de áudio dentro da pasta escolhida
                if (raiz not in alvo.parents or not alvo.is_file()
                        or alvo.suffix.lower() not in EXTENSOES):
                    self._enviar(404, "text/plain", b"nao encontrado")
                    return
                tipo = mimetypes.guess_type(alvo.name)[0] or "application/octet-stream"
                self._enviar(200, tipo, alvo.read_bytes())
            else:
                self._enviar(404, "text/plain", b"nao encontrado")

    return Handler


def main():
    projeto = Path(__file__).resolve().parents[2]
    ap = argparse.ArgumentParser(description="Tocador local de sons (↑/↓ troca e toca em loop).")
    ap.add_argument("pasta", nargs="?", default=str(projeto / "ArtSource" / "audio"))
    ap.add_argument("--port", type=int, default=8765)
    ap.add_argument("--no-browser", action="store_true", help="não abre o navegador sozinho")
    args = ap.parse_args()

    raiz = Path(args.pasta)
    if not raiz.is_dir():
        sys.exit(f"Pasta não encontrada: {raiz}")

    servidor = http.server.ThreadingHTTPServer(("127.0.0.1", args.port), criar_handler(raiz))
    url = f"http://127.0.0.1:{args.port}/"
    print(f"Ouvindo {raiz.resolve()}\nAbra {url}  (Ctrl+C encerra)")
    if not args.no_browser:
        webbrowser.open(url)
    try:
        servidor.serve_forever()
    except KeyboardInterrupt:
        print("\nEncerrado.")


if __name__ == "__main__":
    main()
