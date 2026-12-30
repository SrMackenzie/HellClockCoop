#!/usr/bin/env python3
"""
Gera, a partir de docs/roadmap.json e docs/changelog.json:
  - assets/progresso.svg     (painel de progresso do README.md)
  - assets/progresso.en.svg  (o mesmo painel em inglês, do README.en.md)
  - ROADMAP.md
  - CHANGELOG.md
  - docs/index.html       (site do projeto, a partir de docs/site-template.html)

Uso: python3 scripts/gerar-progresso.py
Pesos: feito = 1, testar = 0,75 (pronto, falta confirmar no jogo), fazendo = 0,5, planejado = 0.
"""
import json, math, os, re
from xml.sax.saxutils import escape

RAIZ = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PESO = {"feito": 1.0, "testar": 0.75, "fazendo": 0.5, "planejado": 0.0}
ICONE = {"feito": "✅", "testar": "🧪", "fazendo": "🔨", "planejado": "⬜"}
ROTULO = {"feito": "feito", "testar": "pronto, falta testar no jogo", "fazendo": "em andamento", "planejado": "planejado"}


# Textos do painel em inglês (README.en.md). Fase nova no roadmap.json: acrescentar o nome aqui.
FASE_EN = {"B": "Balance", "0": "Environment and mapping", "1": "Ghost ally", "2": "Shared run", "3": "Combat", "4": "Loot", "5": "Polish"}
TEXTO = {
    "pt": {"versao": "versão {} · atualizado em {}", "geral": "geral", "fase": "fase ", "trilha": "trilha permanente",
           "feito": "feito", "testar": "pronto, falta testar no jogo", "fazendo": "em andamento", "planejado": "planejado"},
    "en": {"versao": "version {} · updated on {}", "geral": "overall", "fase": "phase ", "trilha": "permanent track",
           "feito": "done", "testar": "built, needs in-game testing", "fazendo": "in progress", "planejado": "planned"},
}


def progresso(fase):
    itens = fase["itens"]
    return sum(PESO[s] for s, _ in itens) / len(itens) if itens else 0.0


def svg(dados, idioma="pt"):
    """Mostrador de relógio com o total e, ao lado, uma linha por fase com um bloco por item do roadmap."""
    tx = TEXTO[idioma]
    data = dados["atualizado"] if idioma == "pt" else "-".join(reversed(dados["atualizado"].split("/")))
    # Fases em ordem e a trilha permanente (balanceamento) por último.
    fases = sorted(dados["fases"], key=lambda f: (not f["id"].isdigit(), f["id"]))
    n_itens = sum(len(f["itens"]) for f in fases)
    total = sum(progresso(f) * len(f["itens"]) for f in fases) / n_itens
    conta = {k: sum(1 for f in fases for s, _ in f["itens"] if s == k) for k in PESO}
    largura, topo, linha = 880, 40, 50
    altura = topo + linha * len(fases) + 74
    cor = {"feito": "#e0763a", "testar": "#f2b04a", "fazendo": "#7a4a2a", "planejado": "#2c1a14"}
    p = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{largura}" height="{altura}" viewBox="0 0 {largura} {altura}" '
         'font-family="Georgia, \'Times New Roman\', serif">',
         '<defs><linearGradient id="fundo" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#1c0f0b"/><stop offset="1" stop-color="#0e0706"/></linearGradient>'
         '<radialGradient id="brilho"><stop offset="0" stop-color="#e0763a" stop-opacity=".22"/><stop offset="1" stop-color="#e0763a" stop-opacity="0"/></radialGradient></defs>',
         f'<rect x=".5" y=".5" width="{largura-1}" height="{altura-1}" rx="14" fill="url(#fundo)" stroke="#3a231a"/>']

    # Mostrador: 60 traços, acesos até o total.
    cx, cy, raio = 150, topo + linha * len(fases) / 2 - 8, 96
    p.append(f'<circle cx="{cx}" cy="{cy}" r="{raio+34}" fill="url(#brilho)"/>')
    acesos = round(total * 60)
    for i in range(60):
        ang = math.radians(i * 6 - 90)
        dentro = raio - (15 if i % 5 == 0 else 9)
        x1, y1, x2, y2 = (cx + dentro * math.cos(ang), cy + dentro * math.sin(ang), cx + raio * math.cos(ang), cy + raio * math.sin(ang))
        p.append(f'<line x1="{x1:.1f}" y1="{y1:.1f}" x2="{x2:.1f}" y2="{y2:.1f}" stroke="{"#f2b04a" if i < acesos else "#3a231a"}" '
                 f'stroke-width="{3.4 if i % 5 == 0 else 2.2}" stroke-linecap="round"/>')
    p.append(f'<text x="{cx}" y="{cy+14}" fill="#ffd27a" font-size="46" font-weight="700" text-anchor="middle">{round(total*100)}%</text>')
    p.append(f'<text x="{cx}" y="{cy+36}" fill="#a8927c" font-size="14" text-anchor="middle">{tx["geral"]}</text>')
    p.append(f'<text x="{cx}" y="{cy+raio+34}" fill="#a8927c" font-size="13" text-anchor="middle">{escape(tx["versao"].format(dados["versao"], data))}</text>')

    # Uma linha por fase; cada bloco é um item, na ordem feito, testar, fazendo, planejado.
    x0, larg = 312, 470
    for i, f in enumerate(fases):
        y = topo + i * linha
        if not f["id"].isdigit():
            p.append(f'<line x1="{x0}" y1="{y-9}" x2="{largura-34}" y2="{y-9}" stroke="#3a231a"/>')
        nome = f["nome"] if idioma == "pt" else FASE_EN.get(f["id"], f["nome"])
        rotulo = (tx["fase"] + f["id"]) if f["id"].isdigit() else tx["trilha"]
        prog = progresso(f)
        p.append(f'<text x="{x0}" y="{y+13}" fill="#eadbc8" font-size="16" font-weight="700">{escape(nome)}'
                 f'<tspan dx="10" fill="#8d7565" font-size="12.5" font-weight="400">{escape(rotulo)}</tspan></text>')
        ordem = [k for k in ("feito", "testar", "fazendo", "planejado") for s, _ in f["itens"] if s == k]
        vao = 3 if len(ordem) > 20 else 4
        w = (larg - vao * (len(ordem) - 1)) / len(ordem)
        for j, k in enumerate(ordem):
            p.append(f'<rect x="{x0 + j*(w+vao):.1f}" y="{y+21}" width="{w:.1f}" height="10" rx="2.5" fill="{cor[k]}"/>')
        p.append(f'<text x="{largura-34}" y="{y+31}" fill="{"#ffd27a" if prog >= 0.999 else "#eadbc8"}" font-size="17" font-weight="700" text-anchor="end">{round(prog*100)}%</text>')

    # Legenda com a contagem de itens.
    yl = altura - 26
    p.append(f'<line x1="34" y1="{yl-26}" x2="{largura-34}" y2="{yl-26}" stroke="#3a231a"/>')
    coluna = (largura - 68) / 4
    for i, k in enumerate(("feito", "testar", "fazendo", "planejado")):
        x = 34 + [0, 0.62, 2.02, 3.1][i] * coluna
        borda = ' stroke="#5a3a2a"' if k == "planejado" else ""
        p.append(f'<rect x="{x:.0f}" y="{yl-10}" width="12" height="12" rx="2.5" fill="{cor[k]}"{borda}/>'
                 f'<text x="{x+19:.0f}" y="{yl+1}" fill="#cbb49c" font-size="13.5"><tspan font-weight="700" fill="#eadbc8">{conta[k]}</tspan> {tx[k]}</text>')
    p.append('</svg>')
    return "\n".join(p)


def roadmap_md(dados):
    l = ["# Roadmap — Hell Clock Coop", "",
         f"> Atualizado em {dados['atualizado']} · versão {dados['versao']}. Gerado a partir de [`docs/roadmap.json`](docs/roadmap.json) "
         "por `scripts/gerar-progresso.py`: edite o JSON, não este arquivo.", "",
         "<p align=\"center\"><img src=\"assets/progresso.svg\" alt=\"Progresso por fase\" width=\"880\"></p>", "",
         "**Legenda:** " + " · ".join(f"{ICONE[k]} {ROTULO[k]}" for k in ("feito", "testar", "fazendo", "planejado")), "",
         "Regra do projeto: uma fase só é dada como concluída depois de confirmada **rodando no jogo**.", ""]
    for f in dados["fases"]:
        prog = round(progresso(f) * 100)
        titulo = f"Fase {f['id']}" if f['id'].isdigit() else "Trilha permanente"
        l.append(f"## {titulo} — {f['nome']} · {prog}%")
        l.append("")
        l.append(f"_{f['resumo']}_")
        l.append("")
        l.append("| | Item |")
        l.append("|:-:|---|")
        for s, texto in f["itens"]:
            l.append(f"| {ICONE[s]} | {texto} |")
        l.append("")
    return "\n".join(l)


def changelog_md(cl):
    l = ["# Novidades — Hell Clock Coop", "",
         "> Gerado a partir de [`docs/changelog.json`](docs/changelog.json) por `scripts/gerar-progresso.py`.", "",
         "Legenda: ✅ testada no jogo · 🧪 aguardando teste no jogo.", ""]
    for v in cl["versoes"]:
        l.append(f"## {v['v']} — {v['titulo']} {'✅' if v['testado'] else '🧪'}")
        l.append(f"_{v['data']}_")
        l.append("")
        for i in v["itens"]:
            l.append(f"- {i}")
        l.append("")
    return "\n".join(l)


def site(dados, cl):
    with open(os.path.join(RAIZ, "docs", "site-template.html"), encoding="utf-8") as f:
        modelo = f.read()
    alvos = open(os.path.join(RAIZ, "src", "HellClockCoop", "PatchTargets.cs"), encoding="utf-8").read()
    proto = open(os.path.join(RAIZ, "src", "HellClockCoop", "Net", "Protocolo.cs"), encoding="utf-8").read()
    pacote = {
        "roadmap": dados,
        "changelog": cl["versoes"],
        "patches": len(re.findall(r"new Alvo\(", alvos)),
        "mensagens": len(re.findall(r"public const byte Tipo\w+ = ", proto)),
        "versoes": len(cl["versoes"]),
    }
    js = json.dumps(pacote, ensure_ascii=False).replace("</", "<\\/")
    return (modelo.replace("{{DADOS}}", js).replace("{{VERSAO}}", dados["versao"]).replace("{{ATUALIZADO}}", dados["atualizado"]))


def main():
    with open(os.path.join(RAIZ, "docs", "roadmap.json"), encoding="utf-8") as f:
        dados = json.load(f)
    os.makedirs(os.path.join(RAIZ, "assets"), exist_ok=True)
    with open(os.path.join(RAIZ, "assets", "progresso.svg"), "w", encoding="utf-8") as f:
        f.write(svg(dados))
    with open(os.path.join(RAIZ, "assets", "progresso.en.svg"), "w", encoding="utf-8") as f:
        f.write(svg(dados, "en"))
    with open(os.path.join(RAIZ, "ROADMAP.md"), "w", encoding="utf-8") as f:
        f.write(roadmap_md(dados))
    with open(os.path.join(RAIZ, "docs", "changelog.json"), encoding="utf-8") as f:
        cl = json.load(f)
    with open(os.path.join(RAIZ, "CHANGELOG.md"), "w", encoding="utf-8") as f:
        f.write(changelog_md(cl))
    with open(os.path.join(RAIZ, "docs", "index.html"), "w", encoding="utf-8") as f:
        f.write(site(dados, cl))
    total = sum(progresso(x) * len(x["itens"]) for x in dados["fases"]) / sum(len(x["itens"]) for x in dados["fases"])
    print(f"OK: assets/progresso.svg, assets/progresso.en.svg, ROADMAP.md, CHANGELOG.md e docs/index.html ({round(total*100)}% geral)")


if __name__ == "__main__":
    main()
