# -*- coding: utf-8 -*-
"""Generate diagram PNGs, 16:9 infographic, and branded DOCX pack."""
from __future__ import annotations

import re
from pathlib import Path

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Pt, RGBColor
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent
DIAG = ROOT / "assets" / "diagrams"
INFO = ROOT / "infographic"
DOCX = ROOT / "docx"
BRAND = ROOT / "assets" / "brand"

TEAL = (15, 118, 110)
TEAL_H = (13, 148, 136)
INK = (11, 31, 51)
SOFT = (230, 244, 242)
MUTED = (233, 238, 243)
WHITE = (255, 255, 255)
ORANGE = (234, 88, 12)


def font(size: int, bold: bool = False):
    candidates = [
        r"C:\Windows\Fonts\segoeuib.ttf" if bold else r"C:\Windows\Fonts\segoeui.ttf",
        r"C:\Windows\Fonts\arialbd.ttf" if bold else r"C:\Windows\Fonts\arial.ttf",
    ]
    for c in candidates:
        if Path(c).exists():
            return ImageFont.truetype(c, size)
    return ImageFont.load_default()


def rounded_rect(draw, xy, radius, fill, outline=None, width=2):
    draw.rounded_rectangle(xy, radius=radius, fill=fill, outline=outline, width=width)


def save_logo_png():
    img = Image.new("RGBA", (640, 160), (*WHITE, 255))
    d = ImageDraw.Draw(img)
    rounded_rect(d, (20, 30, 130, 140), 24, TEAL)
    d.text((48, 58), "DP", font=font(42, True), fill=WHITE)
    d.text((150, 48), "DevPilot AI", font=font(40, True), fill=INK)
    d.text((150, 100), "DEPI · Full Stack .NET", font=font(18), fill=TEAL)
    out = BRAND / "logo.png"
    img.save(out)
    return out


def draw_architecture():
    img = Image.new("RGB", (1600, 900), WHITE)
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, 1600, 70), fill=INK)
    d.text((40, 18), "DevPilot AI — Clean Architecture", font=font(28, True), fill=WHITE)
    boxes = [
        (500, 120, 1100, 220, "Frontend (HTML/CSS/JS) + Telegram"),
        (500, 260, 1100, 360, "DevPilotAI.API"),
        (200, 420, 700, 560, "Application\nUse cases · DTOs · Interfaces"),
        (900, 420, 1400, 560, "Infrastructure\nEF · AI Gateway · Email · JWT"),
        (500, 620, 1100, 760, "Domain\nEntities · Enums · Soft Delete"),
        (200, 800, 700, 880, "SQL Server"),
        (900, 800, 1400, 880, "Gemini · Groq · NVIDIA · OpenRouter"),
    ]
    for x1, y1, x2, y2, label in boxes:
        rounded_rect(d, (x1, y1, x2, y2), 18, SOFT, TEAL, 3)
        d.multiline_text((x1 + 24, y1 + 28), label, font=font(22, True), fill=INK, spacing=8)
    for y in (220, 360, 560, 760):
        d.line((800, y, 800, y + 40), fill=TEAL, width=4)
    img.save(DIAG / "architecture.png")


def draw_debug_flow():
    img = Image.new("RGB", (1600, 500), WHITE)
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, 1600, 64), fill=TEAL)
    d.text((40, 16), "Debug Learning Loop", font=font(26, True), fill=WHITE)
    steps = ["Submit", "AI Debug", "Explain", "Feedback", "Article", "Challenge"]
    x = 40
    for i, s in enumerate(steps):
        rounded_rect(d, (x, 160, x + 200, 280), 16, SOFT, TEAL, 3)
        d.text((x + 40, 200), s, font=font(22, True), fill=INK)
        if i < len(steps) - 1:
            d.line((x + 200, 220, x + 240, 220), fill=TEAL_H, width=4)
            d.polygon([(x + 240, 220), (x + 228, 212), (x + 228, 228)], fill=TEAL_H)
        x += 250
    img.save(DIAG / "debug-loop.png")


def draw_deployment():
    img = Image.new("RGB", (1600, 700), WHITE)
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, 1600, 64), fill=INK)
    d.text((40, 16), "Deployment View — MonsterASP", font=font(26, True), fill=WHITE)
    nodes = [
        (80, 140, 420, 280, "Browser / Users"),
        (560, 140, 1040, 280, "ASP.NET Core API\n+ Static Frontend"),
        (1180, 140, 1520, 280, "Telegram Bot"),
        (200, 400, 600, 560, "SQL Server"),
        (700, 400, 1100, 560, "LLM HTTPS APIs"),
        (1200, 400, 1520, 560, "Brevo / GitHub\nPaymob / Turnstile"),
    ]
    for x1, y1, x2, y2, label in nodes:
        rounded_rect(d, (x1, y1, x2, y2), 18, MUTED, TEAL, 3)
        d.multiline_text((x1 + 20, y1 + 40), label, font=font(20, True), fill=INK, spacing=6)
    d.line((420, 210, 560, 210), fill=TEAL, width=3)
    d.line((1040, 210, 1180, 210), fill=TEAL, width=3)
    d.line((800, 280, 800, 400), fill=TEAL, width=3)
    img.save(DIAG / "deployment.png")


def draw_usecase():
    img = Image.new("RGB", (1600, 900), WHITE)
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, 1600, 64), fill=TEAL)
    d.text((40, 16), "Use Cases — Actors & System", font=font(26, True), fill=WHITE)
    rounded_rect(d, (80, 200, 320, 360), 80, SOFT, TEAL, 3)
    d.text((140, 260), "Developer", font=font(22, True), fill=INK)
    rounded_rect(d, (80, 520, 320, 680), 80, SOFT, TEAL, 3)
    d.text((150, 580), "Admin", font=font(22, True), fill=INK)
    rounded_rect(d, (480, 160, 1400, 780), 24, WHITE, TEAL, 4)
    d.text((700, 180), "DevPilot AI System", font=font(24, True), fill=TEAL)
    cases = [
        (520, 240, "Register / Verify / Login"),
        (520, 320, "Debug Problem + Feedback"),
        (520, 400, "Articles / Challenges / GitHub"),
        (520, 480, "Support Tickets"),
        (520, 560, "Admin: Users · AI · Tickets"),
        (520, 640, "AI Gateway Failover"),
    ]
    for x, y, label in cases:
        rounded_rect(d, (x, y, x + 780, y + 55), 14, SOFT, TEAL, 2)
        d.text((x + 24, y + 14), label, font=font(20, True), fill=INK)
    d.line((320, 280, 520, 280), fill=INK, width=2)
    d.line((320, 600, 520, 600), fill=INK, width=2)
    img.save(DIAG / "use-cases.png")


def draw_infographic():
    W, H = 1920, 1080
    img = Image.new("RGB", (W, H), WHITE)
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, W, 90), fill=INK)
    d.text((40, 18), "DEPI", font=font(28, True), fill=WHITE)
    d.text((40, 52), "Digital Egypt Pioneers Initiative", font=font(16), fill=(180, 200, 210))
    d.text((700, 28), "Track: Full Stack .NET", font=font(24, True), fill=(120, 220, 200))
    d.text((1450, 28), "DevPilot AI", font=font(26, True), fill=WHITE)
    d.text((40, 115), "AI Debugging → Knowledge → Practice Platform", font=font(22), fill=TEAL)

    sections = [
        ("Overview", ["Web platform", "Developers", "Explainable AI"]),
        ("Problem", ["Chat-only fixes", "No reuse", "Weak learning"]),
        ("Solution", ["Debug loop", "Articles", "Challenges"]),
        ("Features", ["Auth/JWT", "Admin", "Telegram"]),
        ("Architecture", ["Clean .NET 9", "API + Domain", "EF Core"]),
        ("AI Gateway", ["Failover", "Usage logs", "Task routing"]),
        ("Stack", [".NET / SQL", "JS Frontend", "SignalR"]),
        ("Timeline", ["Oct–Dec 26", "Plan→Build", "Test→Demo"]),
        ("Deploy", ["MonsterASP", "Env secrets", "SQL host"]),
        ("Outcomes", ["Working app", "Docs pack", "Infographic"]),
    ]
    card_w, card_h, gap = 170, 220, 14
    total_w = len(sections) * card_w + (len(sections) - 1) * gap
    x0 = (W - total_w) // 2
    y0 = 180
    for i, (title, bullets) in enumerate(sections):
        x = x0 + i * (card_w + gap)
        rounded_rect(d, (x, y0, x + card_w, y0 + card_h), 16, SOFT, TEAL, 2)
        d.ellipse((x + 68, y0 + 14, x + 102, y0 + 48), fill=TEAL)
        d.text((x + 78, y0 + 18), str(i + 1), font=font(16, True), fill=WHITE)
        d.text((x + 12, y0 + 60), title, font=font(16, True), fill=INK)
        by = y0 + 95
        for b in bullets:
            d.text((x + 12, by), "• " + b, font=font(13), fill=(40, 60, 80))
            by += 28
        if i < len(sections) - 1:
            d.line((x + card_w + 2, y0 + card_h // 2, x + card_w + gap - 2, y0 + card_h // 2), fill=TEAL_H, width=3)

    d.text((40, 440), "Runtime architecture", font=font(20, True), fill=INK)
    layers = [
        (40, 480, 300, 620, "User / Admin UI"),
        (340, 480, 620, 620, "ASP.NET API"),
        (660, 480, 980, 620, "Application Services"),
        (1020, 480, 1360, 620, "AI Gateway"),
        (1400, 480, 1880, 620, "SQL + External APIs"),
    ]
    for box in layers:
        rounded_rect(d, box[:4], 14, MUTED, TEAL, 2)
        d.text((box[0] + 20, box[1] + 55), box[4], font=font(18, True), fill=INK)
        if box[0] > 40:
            d.polygon([(box[0] - 12, 550), (box[0] - 28, 540), (box[0] - 28, 560)], fill=ORANGE)

    d.text((40, 660), "Technology badges", font=font(20, True), fill=INK)
    badges = [
        ".NET 9", "EF Core", "SQL Server", "JWT", "SignalR", "Gemini", "Groq",
        "NVIDIA", "OpenRouter", "Telegram", "Brevo", "Turnstile", "GitHub", "MonsterASP",
    ]
    bx, by = 40, 710
    for b in badges:
        tw = 18 * len(b) + 28
        if bx + tw > W - 40:
            bx = 40
            by += 58
        rounded_rect(d, (bx, by, bx + tw, by + 44), 22, TEAL)
        d.text((bx + 14, by + 10), b, font=font(16, True), fill=WHITE)
        bx += tw + 12

    d.rectangle((0, 980, W, H), fill=SOFT)
    d.text(
        (40, 1010),
        "Project Outcomes: Working System · REST API · AI Gateway · Docs (MD+DOCX) · Admin Ops · Support",
        font=font(18, True),
        fill=INK,
    )
    out = INFO / "DevPilot_AI_DEPI_Infographic.png"
    img.save(out, quality=95)
    return out


def add_page_header(doc: Document, title: str):
    header = doc.sections[0].header.paragraphs[0]
    run = header.add_run("DevPilot AI — DEPI Documentation  |  " + title)
    run.font.size = Pt(9)
    run.font.color.rgb = RGBColor(*TEAL)


def shade_header_row(row):
    for cell in row.cells:
        shading = OxmlElement("w:shd")
        shading.set(qn("w:fill"), "0F766E")
        shading.set(qn("w:val"), "clear")
        cell._tc.get_or_add_tcPr().append(shading)
        for p in cell.paragraphs:
            for run in p.runs:
                run.bold = True
                run.font.color.rgb = RGBColor(*WHITE)


def clean_inline(s: str) -> str:
    s = re.sub(r"!\[.*?\]\(.*?\)", "", s)
    s = re.sub(r"\[([^\]]+)\]\([^)]+\)", r"\1", s)
    return s.replace("**", "").replace("`", "")


def add_table(doc: Document, rows: list[list[str]]):
    if not rows:
        return
    cols = max(len(r) for r in rows)
    table = doc.add_table(rows=len(rows), cols=cols)
    table.style = "Table Grid"
    for i, row in enumerate(rows):
        for j in range(cols):
            val = row[j] if j < len(row) else ""
            table.cell(i, j).text = clean_inline(val)
    shade_header_row(table.rows[0])
    doc.add_paragraph("")


def diagram_for(md_path: Path) -> Path | None:
    name = md_path.name.lower()
    mapping = {
        "architecture": DIAG / "architecture.png",
        "deployment": DIAG / "deployment.png",
        "use-case": DIAG / "use-cases.png",
        "project-proposal": DIAG / "debug-loop.png",
        "project-plan": DIAG / "debug-loop.png",
        "data-flow": DIAG / "debug-loop.png",
        "technical": DIAG / "architecture.png",
        "infographic": INFO / "DevPilot_AI_DEPI_Infographic.png",
    }
    for key, path in mapping.items():
        if key in name and path.exists():
            return path
    return None


def md_to_docx(md_path: Path, docx_path: Path, logo_png: Path):
    lines = md_path.read_text(encoding="utf-8").splitlines()
    doc = Document()
    style = doc.styles["Normal"]
    style.font.name = "Calibri"
    style.font.size = Pt(11)
    style.font.color.rgb = RGBColor(*INK)
    add_page_header(doc, md_path.stem.replace("-", " "))

    if logo_png.exists():
        doc.add_picture(str(logo_png), width=Inches(2.3))

    title = doc.add_paragraph()
    r = title.add_run(md_path.stem.replace("-", " "))
    r.bold = True
    r.font.size = Pt(18)
    r.font.color.rgb = RGBColor(*TEAL)

    diag = diagram_for(md_path)
    if diag and diag.exists():
        doc.add_picture(str(diag), width=Inches(6.2))

    i = 0
    in_code = False
    while i < len(lines):
        line = lines[i]
        if line.startswith("```"):
            in_code = not in_code
            if in_code:
                p = doc.add_paragraph()
                run = p.add_run("[Diagram / code block available in Markdown — Mermaid renders on GitHub]")
                run.italic = True
                run.font.size = Pt(9)
            i += 1
            continue
        if in_code:
            i += 1
            continue

        if line.startswith("|"):
            rows = []
            while i < len(lines) and lines[i].startswith("|"):
                if not re.match(r"^\|\s*-+", lines[i]):
                    rows.append([c.strip() for c in lines[i].strip().strip("|").split("|")])
                i += 1
            add_table(doc, rows)
            continue

        if line.startswith("# "):
            h = doc.add_heading(clean_inline(line[2:]), level=1)
            for run in h.runs:
                run.font.color.rgb = RGBColor(*INK)
        elif line.startswith("## "):
            h = doc.add_heading(clean_inline(line[3:]), level=2)
            for run in h.runs:
                run.font.color.rgb = RGBColor(*TEAL)
        elif line.startswith("### "):
            doc.add_heading(clean_inline(line[4:]), level=3)
        elif line.startswith("![") and "](" in line:
            pass
        elif line.strip() == "---":
            doc.add_paragraph("────────────────────────────────")
        elif line.startswith("> "):
            p = doc.add_paragraph(clean_inline(line[2:]))
            if p.runs:
                p.runs[0].italic = True
        elif line.startswith("- ") or line.startswith("* "):
            doc.add_paragraph(clean_inline(line[2:]), style="List Bullet")
        elif re.match(r"^\d+\.\s", line):
            doc.add_paragraph(clean_inline(re.sub(r"^\d+\.\s+", "", line)), style="List Number")
        elif line.strip():
            doc.add_paragraph(clean_inline(line))
        i += 1

    docx_path.parent.mkdir(parents=True, exist_ok=True)
    doc.save(str(docx_path))


def build_all_docx(logo_png: Path):
    count = 0
    for md in sorted(ROOT.rglob("*.md")):
        if md.name.startswith("_"):
            continue
        rel = md.relative_to(ROOT)
        out_name = str(rel.with_suffix(".docx")).replace("\\", "__").replace("/", "__")
        out = DOCX / out_name
        md_to_docx(md, out, logo_png)
        count += 1
        print("docx", out.name)

    pack = Document()
    add_page_header(pack, "Full Pack")
    if logo_png.exists():
        pack.add_picture(str(logo_png), width=Inches(2.6))
    t = pack.add_paragraph()
    r = t.add_run("DevPilot AI — DEPI Documentation Pack")
    r.bold = True
    r.font.size = Pt(22)
    r.font.color.rgb = RGBColor(*TEAL)
    pack.add_paragraph("Track: Full Stack .NET")
    pack.add_paragraph("Team placeholders: [Member Name] — fill before submission.")
    pack.add_paragraph("This pack includes key visuals. Section DOCX files mirror every Markdown document.")
    for label, pth in [
        ("Architecture", DIAG / "architecture.png"),
        ("Debug Loop", DIAG / "debug-loop.png"),
        ("Use Cases", DIAG / "use-cases.png"),
        ("Deployment", DIAG / "deployment.png"),
        ("Infographic 16:9", INFO / "DevPilot_AI_DEPI_Infographic.png"),
    ]:
        if pth.exists():
            pack.add_heading(label, level=2)
            pack.add_picture(str(pth), width=Inches(6.4))
    pack.add_heading("Document index", level=2)
    for md in sorted(ROOT.rglob("*.md")):
        if md.name.startswith("_"):
            continue
        pack.add_paragraph(str(md.relative_to(ROOT)), style="List Bullet")
    pack.save(str(DOCX / "DevPilot_AI_DEPI_Documentation_Pack.docx"))
    print("pack +", count, "docx files")


def main():
    DIAG.mkdir(parents=True, exist_ok=True)
    INFO.mkdir(parents=True, exist_ok=True)
    DOCX.mkdir(parents=True, exist_ok=True)
    logo = save_logo_png()
    draw_architecture()
    draw_debug_flow()
    draw_deployment()
    draw_usecase()
    draw_infographic()
    build_all_docx(logo)
    print("complete")


if __name__ == "__main__":
    main()
