# -*- coding: utf-8 -*-
"""UML-диаграмма классов плагина «Опора с пазом»: раскладка и рендер.

Двухколоночная раскладка с подписями, связями и кратностями в нотации UML.
Редактируемый SupportClassDiagram.drawio строится из той же раскладки и тех же
маршрутов связей (make_drawio.py).
"""

import os

from PIL import Image, ImageDraw, ImageFont

S = 2  # суперсэмплинг
OUT_DIR = os.path.dirname(os.path.abspath(__file__))
FONT_DIR = "/usr/share/fonts/truetype/dejavu"
FONT_REG = os.path.join(FONT_DIR, "DejaVuSans.ttf")
FONT_BOLD = os.path.join(FONT_DIR, "DejaVuSans-Bold.ttf")

WHITE = (255, 255, 255)
BORDER = (47, 79, 111)
HEADER = (220, 230, 242)
TEXT = (20, 20, 20)
MUTED = (70, 70, 70)
COMP = (31, 78, 121)
USE = (120, 80, 30)

SIZE_NAME = 24
SIZE_MEMBER = 19
SIZE_REL = 18
SIZE_MULT = 16

PAD_X = 16
LINE_H = 27
HEADER_H = 46
SEP_H = 16
PAD_BOTTOM = 22
GAP_X = 260
GAP_Y = 64
MARGIN = 155
MAX_TEXT_W = 540  # ширина строки в пикселях, до которой переносятся члены

CLASSES = [
    dict(id="mainForm", name="MainForm", col=0,
         fields=["- _parametersControl : SupportParametersControl",
                 "- _builder : SupportBuilder",
                 "- _statusLabel : Label"],
         methods=["+ MainForm()",
                  "- OnBuildModelClick(sender : object, e : EventArgs) : void",
                  "- ValidateParameters(parameters : SupportParameters) : IReadOnlyList<ValidationError>",
                  "- BuildModel(parameters : SupportParameters) : void",
                  "# OnFormClosed(e : FormClosedEventArgs) : void"]),
    dict(id="control", name="SupportParametersControl", col=0,
         fields=["- _fields : Dictionary<SupportParameter, NumericUpDown>",
                 "- _throughSlot : CheckBox"],
         methods=["+ SupportParametersControl()",
                  "+ GetParameters() : SupportParameters",
                  "+ SetParameters(parameters : SupportParameters) : void",
                  "+ SetDefault() : void"]),
    dict(id="parameters", name="SupportParameters", col=0,
         fields=["+ GrooveEndMargin : double = 10 {readOnly}",
                 "+ GrooveVerticalMargin : double = 20 {readOnly}",
                 "+ GrooveBackMargin : double = 10 {readOnly}"],
         properties=["+ SupportLength : double",
                 "+ SupportWidth : double",
                 "+ SupportHeight : double",
                 "+ GrooveLength : double",
                 "+ GrooveHeight : double",
                 "+ GrooveDepth : double",
                 "+ ThroughSlot : bool",
                 "+ SupportLengthRange : (double, double) {readOnly}",
                 "+ SupportWidthRange : (double, double) {readOnly}",
                 "+ SupportHeightRange : (double, double) {readOnly}",
                 "+ GrooveLengthRange : (double, double) {readOnly}",
                 "+ GrooveHeightRange : (double, double) {readOnly}",
                 "+ GrooveDepthRange : (double, double) {readOnly}"],
         methods=["+ Default() : SupportParameters",
                  "+ Validate() : IReadOnlyList<ValidationError>"]),
    dict(id="validation", name="ValidationError", col=0,
         fields=[],
         properties=["+ Parameter : SupportParameter {readOnly}",
                 "+ Message : string {readOnly}"],
         methods=["+ ValidationError(parameter : SupportParameter, message : string)"]),
    dict(id="parameterEnum", name="«enumeration» SupportParameter", col=0,
         fields=["SupportLength", "SupportWidth", "SupportHeight", "GrooveLength", "GrooveHeight", "GrooveDepth"],
         methods=[]),
    dict(id="session", name="SketchSession", col=1,
         fields=[],
         properties=["+ Sketch : ksEntity {readOnly}",
                     "+ Definition : ksSketchDefinition {readOnly}",
                     "+ Document2D : ksDocument2D {readOnly}"],
         methods=["+ SketchSession(sketch : ksEntity, definition : ksSketchDefinition, document2D : ksDocument2D)",
                  "+ Commit() : void"]),
    dict(id="builder", name="SupportBuilder", col=1,
         fields=["- _wrapper : Kompas3DWrapper"],
         methods=["+ SupportBuilder()",
                  "+ Build(parameters : SupportParameters, filePath : string) : void",
                  "- BuildBase(parameters : SupportParameters) : void",
                  "- BuildSlot(parameters : SupportParameters) : void",
                  "- SaveModel(filePath : string) : void",
                  "+ CloseModel() : void",
                  "+ Dispose() : void"]),
    dict(id="wrapper", name="Kompas3DWrapper", col=1,
         fields=["- _launcher : KompasLauncher",
                 "- _document3D : ksDocument3D",
                 "- _part : ksPart"],
         methods=["+ Kompas3DWrapper()",
                  "+ ConnectOrStart() : void",
                  "+ CreateNewPartDocument() : void",
                  "+ CreateSketch(planeType : int) : SketchSession",
                  "+ BaseExtrude(sketch : ksEntity, depth : double) : void",
                  "+ CutExtrude(sketch : ksEntity, depth : double) : void",
                  "+ SetIsoView() : void",
                  "+ SaveAs(path : string) : void",
                  "+ CloseDocument() : void",
                  "+ Dispose() : void"]),
    dict(id="disposable", name="«interface» IDisposable", col=1,
         fields=[], methods=["+ Dispose() : void"]),
    dict(id="launcher", name="KompasLauncher", col=1,
         fields=["- _kompas : KompasObject"],
         properties=["+ Kompas : KompasObject {readOnly}",
                 "+ IsConnected : bool {readOnly}"],
         methods=["+ ConnectOrStart() : void",
                  "+ Disconnect() : void",
                  "+ Dispose() : void"]),
]

# (источник, приёмник, подпись, вид связи)
EDGES = [
    ("mainForm", "control", "", "composition"),
    ("mainForm", "parameters", "«use»", "use"),
    ("mainForm", "builder", "", "composition"),
    ("control", "parameters", "«use»", "use"),
    ("parameters", "validation", "«use»", "use"),
    ("builder", "parameters", "«use»", "use"),
    ("builder", "wrapper", "", "composition"),
    ("wrapper", "launcher", "", "composition"),
    ("validation", "parameterEnum", "«use»", "use"),
    ("control", "parameterEnum", "«use»", "use"),
    ("mainForm", "validation", "«use»", "use"),
    ("parameters", "parameterEnum", "«use»", "use"),
    ("builder", "session", "«use»", "use"),
    ("wrapper", "session", "«use»", "use"),
    ("builder", "disposable", "", "realization"),
    ("wrapper", "disposable", "", "realization"),
    ("launcher", "disposable", "", "realization"),
]

MULTIPLICITIES = {
    ("mainForm", "control"): ("1", "1"),
    ("mainForm", "parameters"): ("1", "1"),
    ("mainForm", "builder"): ("1", "1"),
    ("control", "parameters"): ("1", "1"),
    ("parameters", "validation"): ("1", "0..*"),
    ("builder", "parameters"): ("1", "1"),
    ("builder", "wrapper"): ("0..1", "1"),
    ("wrapper", "launcher"): ("0..1", "1"),
}

COLUMN_ORDER = {0: ["mainForm", "control", "parameters", "parameterEnum", "validation"],
                1: ["builder", "wrapper", "launcher", "disposable", "session"]}


def pt(v):
    return int(round(v * S))


def font(path, size):
    return ImageFont.truetype(path, size * S)


def text_width(draw, value, fnt):
    return draw.textlength(value, font=fnt) / S


def wrap(draw, value, fnt, limit):
    """Переносит строку по словам, если она шире limit."""
    if text_width(draw, value, fnt) <= limit:
        return [value]
    words = value.split(" ")
    lines = []
    current = ""
    for word in words:
        candidate = word if not current else current + " " + word
        if text_width(draw, candidate, fnt) <= limit or not current:
            current = candidate
        else:
            lines.append(current)
            current = word
    if current:
        lines.append(current)
    return lines


def measure(draw, spec, name_fnt, member_fnt):
    fields = []
    for line in spec["fields"]:
        fields.extend(wrap(draw, line, member_fnt, MAX_TEXT_W))
    properties = []
    if spec.get("properties"):
        properties.append("«properties»")
        for line in spec["properties"]:
            properties.extend(wrap(draw, line, member_fnt, MAX_TEXT_W))
    methods = []
    for line in spec["methods"]:
        methods.extend(wrap(draw, line, member_fnt, MAX_TEXT_W))
    width = max([text_width(draw, spec["name"], name_fnt)] +
                [text_width(draw, line, member_fnt) for line in fields + properties + methods])
    is_enum = spec["id"] == "parameterEnum"
    height = (HEADER_H + len(fields) * LINE_H + (0 if is_enum else SEP_H) +
              len(properties) * LINE_H + (SEP_H if properties else 0) +
              len(methods) * LINE_H + PAD_BOTTOM)
    return dict(fields=fields, properties=properties, methods=methods,
                is_enum=is_enum, w=width + 2 * PAD_X, h=height)


def layout():
    """Считает координаты классов и размеры холста (в логических пикселях)."""
    probe = ImageDraw.Draw(Image.new("RGB", (10, 10)))
    name_fnt = font(FONT_BOLD, SIZE_NAME)
    member_fnt = font(FONT_REG, SIZE_MEMBER)

    boxes = {}
    for spec in CLASSES:
        boxes[spec["id"]] = measure(probe, spec, name_fnt, member_fnt)

    col_width = {0: 0, 1: 0}
    for spec in CLASSES:
        col_width[spec["col"]] = max(col_width[spec["col"]],
                                     boxes[spec["id"]]["w"])

    x0 = MARGIN
    x1 = MARGIN + col_width[0] + GAP_X
    for spec in CLASSES:
        box = boxes[spec["id"]]
        box["name"] = spec["name"]
        box["x"] = x0 if spec["col"] == 0 else x1
        box["w"] = col_width[spec["col"]]  # общая ширина колонки
        box["y"] = 0

    for col, ids in COLUMN_ORDER.items():
        cursor = MARGIN
        for cid in ids:
            boxes[cid]["y"] = cursor
            cursor += boxes[cid]["h"] + GAP_Y

    width = MARGIN + col_width[0] + GAP_X + col_width[1] + 155
    height = max(boxes["validation"]["y"] + boxes["validation"]["h"],
                 boxes["session"]["y"] + boxes["session"]["h"]) + 70
    return boxes, width, height


class Canvas:
    """ImageDraw с логическими координатами (умножаются на S)."""

    def __init__(self, draw, image):
        self._draw = draw
        self._image = image

    def __getattr__(self, name):
        return getattr(self._draw, name)


def class_box(draw, box, name_fnt, member_fnt):
    x, y, w, h = box["x"], box["y"], box["w"], box["h"]
    draw.rectangle((pt(x), pt(y), pt(x + w), pt(y + h)), fill=WHITE,
                   outline=BORDER, width=pt(2))
    draw.rectangle((pt(x + 1), pt(y + 1), pt(x + w - 1), pt(y + HEADER_H)),
                   fill=HEADER)
    draw.line([(pt(x), pt(y + HEADER_H)), (pt(x + w), pt(y + HEADER_H))],
              fill=BORDER, width=pt(2))
    draw.text((pt(x + w / 2), pt(y + 12)), box["name"], font=name_fnt,
              fill=TEXT, anchor="ma")

    ty = y + HEADER_H + 8
    for line in box["fields"]:
        draw.text((pt(x + PAD_X), pt(ty)), line, font=member_fnt, fill=TEXT)
        if line.startswith("+ Groove") and "{readOnly}" in line:
            width = text_width(draw, line, member_fnt)
            draw.line([(pt(x + PAD_X), pt(ty + 23)), (pt(x + PAD_X + width), pt(ty + 23))], fill=TEXT, width=pt(1))
        ty += LINE_H

    if box["is_enum"]:
        return
    ty += SEP_H
    draw.line([(pt(x), pt(ty - SEP_H / 2)), (pt(x + w), pt(ty - SEP_H / 2))],
              fill=(180, 190, 200), width=pt(1))
    if box["properties"]:
        for line in box["properties"]:
            draw.text((pt(x + PAD_X), pt(ty)), line, font=member_fnt, fill=TEXT)
            if "Range :" in line:
                width = text_width(draw, line, member_fnt)
                draw.line([(pt(x + PAD_X), pt(ty + 23)), (pt(x + PAD_X + width), pt(ty + 23))], fill=TEXT, width=pt(1))
            ty += LINE_H
        ty += SEP_H
        draw.line([(pt(x), pt(ty - SEP_H / 2)), (pt(x + w), pt(ty - SEP_H / 2))],
                  fill=(180, 190, 200), width=pt(1))
    for line in box["methods"]:
        draw.text((pt(x + PAD_X), pt(ty)), line, font=member_fnt, fill=TEXT)
        if line.startswith("+ Default()"):
            width = text_width(draw, line, member_fnt)
            draw.line([(pt(x + PAD_X), pt(ty + 23)), (pt(x + PAD_X + width), pt(ty + 23))], fill=TEXT, width=pt(1))
        ty += LINE_H


def dashed(draw, points, fill, width=2, dash=7, gap=5):
    for (x1, y1), (x2, y2) in zip(points, points[1:]):
        x1, y1, x2, y2 = pt(x1), pt(y1), pt(x2), pt(y2)
        length = ((x2 - x1) ** 2 + (y2 - y1) ** 2) ** 0.5
        if length == 0:
            continue
        dx, dy = (x2 - x1) / length, (y2 - y1) / length
        pos = 0
        while pos < length:
            end = min(pos + dash * S, length)
            draw.line([(x1 + dx * pos, y1 + dy * pos),
                       (x1 + dx * end, y1 + dy * end)], fill=fill, width=pt(width))
            pos += (dash + gap) * S


def diamond(draw, x, y, direction, fill=COMP, size=11):
    x, y, size = pt(x), pt(y), pt(size)
    pts = {
        "left": [(x - size, y), (x, y - size), (x + size, y), (x, y + size)],
        "right": [(x + size, y), (x, y - size), (x - size, y), (x, y + size)],
        "up": [(x, y - size), (x - size, y), (x, y + size), (x + size, y)],
        "down": [(x, y + size), (x - size, y), (x, y - size), (x + size, y)],
    }[direction]
    draw.polygon(pts, fill=fill)


def open_arrow(draw, x, y, direction, fill=USE, size=9):
    x, y, size = pt(x), pt(y), pt(size)
    if direction == "down":
        pts = [(x - size, y - size * 1.4), (x, y), (x + size, y - size * 1.4)]
    elif direction == "up":
        pts = [(x - size, y + size * 1.4), (x, y), (x + size, y + size * 1.4)]
    elif direction == "left":
        pts = [(x + size * 1.4, y - size), (x, y), (x + size * 1.4, y + size)]
    else:
        pts = [(x - size * 1.4, y - size), (x, y), (x - size * 1.4, y + size)]
    draw.line(pts, fill=fill, width=pt(2))


def label(draw, x, y, value, fnt, fill=MUTED, anchor="lm"):
    """Подпись на белой подложке, чтобы линия не проходила по тексту."""
    w = draw.textlength(value, font=fnt)
    h = fnt.size
    cx, cy = pt(x), pt(y)
    if anchor == "lm":
        box = (cx - 4 * S, cy - h / 2 - 2 * S, cx + w + 4 * S, cy + h / 2 + 2 * S)
    elif anchor == "rm":
        box = (cx - w - 4 * S, cy - h / 2 - 2 * S, cx + 4 * S, cy + h / 2 + 2 * S)
    else:  # mm
        box = (cx - w / 2 - 4 * S, cy - h / 2 - 2 * S,
               cx + w / 2 + 4 * S, cy + h / 2 + 2 * S)
    draw.rectangle(box, fill=WHITE)
    draw.text((cx, cy), value, font=fnt, fill=fill, anchor=anchor)


def label_vertical(draw, x, y, value, fnt, fill=MUTED):
    """Подпись, повёрнутая на 90° (для вертикальных участков связи)."""
    temp = Image.new("RGBA", (400, 60), (255, 255, 255, 0))
    ImageDraw.Draw(temp).text((10, 30), value, font=fnt, fill=fill, anchor="lm")
    temp = temp.rotate(90, expand=True)
    draw._image.paste(temp, (pt(x) - temp.width // 2, pt(y) - temp.height // 2),
                      temp)


def vertical_edge(draw, src, dst, kind, text, m1, m2, x, rel_fnt, mult_fnt):
    """Вертикальная связь между классами одной колонки."""
    y1 = src["y"] + src["h"]
    y2 = dst["y"]
    if kind in ("composition", "association"):
        draw.line([(pt(x), pt(y1)), (pt(x), pt(y2))], fill=COMP, width=pt(2))
        if kind == "composition":
            diamond(draw, x, y1, "down")
        else:
            open_arrow(draw, x, y2, "down", fill=COMP, size=7)
    else:
        dashed(draw, [(x, y1), (x, y2)], USE, 2)
        open_arrow(draw, x, y2, "down")
    if kind == "use":
        label(draw, x + 15, (y1 + y2) / 2, "«use»", rel_fnt)
    if kind in ("composition", "association"):
        label(draw, x - 16, y1 + 18, m1, mult_fnt, anchor="rm")
        label(draw, x - 16, y2 - 18, m2, mult_fnt, anchor="rm")


def edge_paths(boxes):
    """Общие ортогональные маршруты для PNG и редактируемого draw.io."""
    mf, ctl = boxes["mainForm"], boxes["control"]
    prm, ve, en = boxes["parameters"], boxes["validation"], boxes["parameterEnum"]
    bld, wrp, lnch = boxes["builder"], boxes["wrapper"], boxes["launcher"]
    ses, itf = boxes["session"], boxes["disposable"]
    right = lambda b: b["x"] + b["w"]
    bottom = lambda b: b["y"] + b["h"]
    routes = {}
    def route(src, dst, points):
        routes[(src, dst)] = points
    route("mainForm", "control", [(mf["x"]+80,bottom(mf)),(ctl["x"]+80,ctl["y"])])
    y1, y2, x = bottom(mf)-46, prm["y"]+62, right(mf)+75
    route("mainForm", "parameters", [(right(mf),y1),(x,y1),(x,y2),(right(prm),y2)])
    y = mf["y"]+60
    route("mainForm", "builder", [(right(mf),y),(bld["x"],y)])
    route("control", "parameters", [(ctl["x"]+80,bottom(ctl)),(prm["x"]+80,prm["y"])])
    y1, y2, x = bottom(prm)-50, ve["y"]+48, right(prm)+25
    route("parameters", "validation", [(right(prm),y1),(x,y1),(x,y2),(right(ve),y2)])
    y1, y2, x = bottom(bld)-46, prm["y"]+140, bld["x"]-65
    route("builder", "parameters", [(bld["x"],y1),(x,y1),(x,y2),(right(prm),y2)])
    route("builder", "wrapper", [(bld["x"]+80,bottom(bld)),(wrp["x"]+80,wrp["y"])])
    route("wrapper", "launcher", [(wrp["x"]+80,bottom(wrp)),(lnch["x"]+80,lnch["y"])])
    route("validation", "parameterEnum", [(ve["x"]+185,ve["y"]),(en["x"]+185,bottom(en))])
    y1,y2,x = bottom(ctl)-48,en["y"]+70,ctl["x"]-38
    route("control", "parameterEnum", [(ctl["x"],y1),(x,y1),(x,y2),(en["x"],y2)])
    y1,y2,x = bottom(mf)-45,ve["y"]+100,mf["x"]-105
    route("mainForm", "validation", [(mf["x"],y1),(x,y1),(x,y2),(ve["x"],y2)])
    route("parameters", "parameterEnum", [(prm["x"]+80,bottom(prm)),(en["x"]+80,en["y"])])
    # Два отдельных маршрута до SketchSession в межколонном зазоре.
    y1,y2,x = bld["y"]+150,ses["y"]+115,bld["x"]-38
    route("builder", "session", [(bld["x"],y1),(x,y1),(x,y2),(ses["x"],y2)])
    y1,y2,x = wrp["y"]+130,ses["y"]+62,wrp["x"]-18
    route("wrapper", "session", [(wrp["x"],y1),(x,y1),(x,y2),(ses["x"],y2)])
    # Реализации расположены в отдельных дорожках и подходят к интерфейсу справа.
    for src, box, distance, target_offset in [("builder",bld,110,105),
                                               ("wrapper",wrp,75,75),
                                               ("launcher",lnch,40,45)]:
        y1, y2, x = box["y"]+box["h"]/2, itf["y"]+target_offset, right(box)+distance
        route(src, "disposable", [(right(box),y1),(x,y1),(x,y2),(right(itf),y2)])
    return routes


def direction(p1, p2):
    if p2[0] > p1[0]: return "right"
    if p2[0] < p1[0]: return "left"
    if p2[1] > p1[1]: return "down"
    return "up"


def triangle(draw, x, y, direct, size=13):
    # Пустой треугольник реализации интерфейса, вершина на границе интерфейса.
    vectors = {"left": (1, 0), "right": (-1, 0), "down": (0, -1), "up": (0, 1)}
    dx, dy = vectors[direct]
    pts = [(x, y), (x + dx*size - dy*size*.62, y + dy*size + dx*size*.62),
           (x + dx*size + dy*size*.62, y + dy*size - dx*size*.62)]
    draw.polygon([(pt(a), pt(b)) for a,b in pts], fill=WHITE, outline=COMP, width=pt(2))


def draw_edges(draw, boxes, gap_center):
    rel_fnt = font(FONT_REG, SIZE_REL)
    mult_fnt = font(FONT_REG, SIZE_MULT)
    paths = edge_paths(boxes)
    for source, target, text, kind in EDGES:
        points = paths[(source, target)]
        if kind in ("use", "realization"):
            dashed(draw, points, USE if kind == "use" else COMP, 2)
        else:
            draw.line([(pt(x), pt(y)) for x,y in points], fill=COMP, width=pt(2))
        if kind == "composition":
            diamond(draw, *points[0], direction(points[0], points[1]))
        if kind == "association":
            open_arrow(draw, *points[-1], direction(points[-2], points[-1]), fill=COMP, size=7)
        if kind == "use":
            open_arrow(draw, *points[-1], direction(points[-2], points[-1]))
            # Подпись на последнем участке около наконечника.
            x,y = points[-1]
            if direction(points[-2],points[-1]) in ("up","down"):
                label(draw, x+16, (y+points[-2][1])/2, "«use»", rel_fnt)
            else:
                label(draw, x-18 if direction(points[-2],points[-1]) == "right" else x+18,
                      y-14, "«use»", rel_fnt,
                      anchor="rm" if direction(points[-2],points[-1]) == "right" else "lm")
        if kind == "realization":
            triangle(draw, *points[-1], direction(points[-2], points[-1]))
        if kind in ("composition", "association"):
            m1,m2 = MULTIPLICITIES[(source,target)]
            x1,y1=points[0];x2,y2=points[-1]
            if abs(x2-x1)<1:
                label(draw,x1-16,y1+18,m1,mult_fnt,anchor="rm")
                label(draw,x2-16,y2-18,m2,mult_fnt,anchor="rm")
            else:
                label(draw,x1+16,y1+18,m1,mult_fnt)
                label(draw,x2-16,y2+18,m2,mult_fnt,anchor="rm")


def render(path=None):
    boxes, width, height = layout()
    image = Image.new("RGB", (pt(width), pt(height)), WHITE)
    draw = Canvas(ImageDraw.Draw(image), image)
    name_fnt = font(FONT_BOLD, SIZE_NAME)
    member_fnt = font(FONT_REG, SIZE_MEMBER)

    for name, box in boxes.items():
        class_box(draw, box, name_fnt, member_fnt)

    gap_center = boxes["mainForm"]["x"] + boxes["mainForm"]["w"] + GAP_X / 2
    draw_edges(draw, boxes, gap_center)

    image = image.resize((image.width // S, image.height // S), Image.LANCZOS)
    path = path or os.path.join(OUT_DIR, "SupportClassDiagram.png")
    image.save(path)
    print("saved", path, image.size)
    return boxes, width, height


if __name__ == "__main__":
    render()
