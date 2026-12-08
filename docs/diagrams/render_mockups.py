# -*- coding: utf-8 -*-
"""Генератор макетов пользовательского интерфейса для проекта системы.

Макеты рисуются в стиле WinForms и подписывают области, требуемые
методичкой: описание параметров и диапазонов, ввод параметров,
управление и состояние. Запуск: python render_mockups.py
"""

import os
from PIL import Image, ImageDraw, ImageFont

S = 2  # суперсэмплинг для сглаживания
OUT = os.path.dirname(os.path.abspath(__file__))

FONT_DIR = "/usr/share/fonts/truetype/dejavu"
FONT_REG = os.path.join(FONT_DIR, "DejaVuSans.ttf")
FONT_BOLD = os.path.join(FONT_DIR, "DejaVuSans-Bold.ttf")
FONT_SERIF = os.path.join(FONT_DIR, "DejaVuSerif.ttf")

CLIENT = (240, 240, 240)
BORDER = (173, 173, 173)
DARK = (0, 0, 0)
GRAY = (90, 90, 90)
BLUE = (0, 120, 215)
BLUE_DARK = (0, 90, 158)
AREA = (31, 78, 121)
RED = (200, 30, 30)
FIELD_ERROR = (253, 232, 232)


def font(path, size):
    return ImageFont.truetype(path, size * S)


def pt(v):
    return int(round(v * S))


class Drawer:
    """Обёртка над ImageDraw, позволяющая передавать линию четырьмя числами."""

    def __init__(self, draw):
        self._draw = draw

    def __getattr__(self, name):
        return getattr(self._draw, name)

    def line(self, xy, fill=None, width=1):
        if len(xy) == 4 and all(isinstance(v, (int, float)) for v in xy):
            xy = [(xy[0], xy[1]), (xy[2], xy[3])]
        return self._draw.line(xy, fill=fill, width=width)


def canvas(width, height):
    image = Image.new("RGB", (pt(width), pt(height)), (255, 255, 255))
    return image, Drawer(ImageDraw.Draw(image))


def text(draw, x, y, value, fnt, fill=DARK, anchor="la"):
    draw.text((pt(x), pt(y)), value, font=fnt, fill=fill, anchor=anchor)


def dashed_line(draw, x1, y1, x2, y2, fill, width=1, dash=5, gap=4):
    x1, y1, x2, y2 = pt(x1), pt(y1), pt(x2), pt(y2)
    length = ((x2 - x1) ** 2 + (y2 - y1) ** 2) ** 0.5
    if length == 0:
        return
    dx = (x2 - x1) / length
    dy = (y2 - y1) / length
    pos = 0
    while pos < length:
        end = min(pos + dash * S, length)
        draw.line((x1 + dx * pos, y1 + dy * pos, x1 + dx * end, y1 + dy * end),
                  fill=fill, width=pt(width))
        pos += (dash + gap) * S


def dashed_rect(draw, x, y, w, h, fill, width=1):
    dashed_line(draw, x, y, x + w, y, fill, width)
    dashed_line(draw, x + w, y, x + w, y + h, fill, width)
    dashed_line(draw, x + w, y + h, x, y + h, fill, width)
    dashed_line(draw, x, y + h, x, y, fill, width)


def window(draw, x, y, w, h, title, title_fnt):
    # Рамка и заголовок окна
    draw.rectangle((pt(x), pt(y), pt(x + w), pt(y + h)), fill=CLIENT, outline=(120, 120, 120), width=pt(1))
    draw.rectangle((pt(x + 1), pt(y + 1), pt(x + w - 1), pt(y + 36)), fill=(255, 255, 255))
    draw.line((pt(x + 1), pt(y + 36), pt(x + w - 1), pt(y + 36)), fill=BORDER, width=pt(1))
    text(draw, x + 12, y + 9, title, title_fnt, DARK)

    # Кнопки управления окном
    cx = x + w - 26
    draw.line((pt(cx), pt(y + 12), pt(cx + 10), pt(y + 22)), fill=DARK, width=pt(1))
    draw.line((pt(cx + 10), pt(y + 12), pt(cx), pt(y + 22)), fill=DARK, width=pt(1))
    draw.line((pt(cx - 24), pt(y + 21), pt(cx - 14), pt(y + 21)), fill=DARK, width=pt(1))
    draw.rectangle((pt(cx - 46), pt(y + 14), pt(cx - 38), pt(y + 22)), outline=DARK, width=pt(1))


def area_label(draw, x, y, value, small_fnt):
    text(draw, x, y, value, small_fnt, AREA)
    draw.line((pt(x), pt(y + 17), pt(x + 210), pt(y + 17)), fill=(31, 78, 121), width=pt(1))


def group_box(draw, x, y, w, h, title, label_fnt):
    draw.rectangle((pt(x), pt(y), pt(x + w), pt(y + h)), outline=BORDER, width=pt(1))
    tw = draw.textlength(title, font=label_fnt)
    draw.rectangle((pt(x + 9), pt(y - 8), pt(x + 9) + tw + pt(8), pt(y + 8)), fill=CLIENT)
    text(draw, x + 12, y - 8, title, label_fnt, (31, 78, 121))


def numeric(draw, x, y, w, h, value, value_fnt, error=False):
    fill = FIELD_ERROR if error else (255, 255, 255)
    draw.rectangle((pt(x), pt(y), pt(x + w), pt(y + h)), fill=fill, outline=RED if error else (122, 122, 122), width=pt(1))
    text(draw, x + 6, y + h / 2, value, value_fnt, DARK, anchor="lm")

    bw = 16
    draw.rectangle((pt(x + w - bw), pt(y + 1), pt(x + w - 1), pt(y + h / 2)), fill=(235, 235, 235), outline=(122, 122, 122), width=pt(1))
    draw.rectangle((pt(x + w - bw), pt(y + h / 2), pt(x + w - 1), pt(y + h - 1)), fill=(235, 235, 235), outline=(122, 122, 122), width=pt(1))
    # стрелки
    ax = x + w - bw / 2
    draw.polygon([(pt(ax - 4), pt(y + h / 2 - 2)), (pt(ax + 4), pt(y + h / 2 - 2)), (pt(ax), pt(y + 5))], fill=(60, 60, 60))
    draw.polygon([(pt(ax - 4), pt(y + h / 2 + 2)), (pt(ax + 4), pt(y + h / 2 + 2)), (pt(ax), pt(y + h - 5))], fill=(60, 60, 60))


def checkbox(draw, x, y, label, label_fnt, checked=False, enabled=True):
    color = DARK if enabled else (160, 160, 160)
    draw.rectangle((pt(x), pt(y), pt(x + 14), pt(y + 14)), fill=(255, 255, 255), outline=color, width=pt(1))
    if checked:
        draw.line((pt(x + 3), pt(y + 7), pt(x + 6), pt(y + 11)), fill=color, width=pt(2))
        draw.line((pt(x + 6), pt(y + 11), pt(x + 12), pt(y + 3)), fill=color, width=pt(2))
    text(draw, x + 21, y - 1, label, label_fnt, color)


def button(draw, x, y, w, h, label, btn_fnt, primary=False):
    fill = BLUE if primary else (225, 225, 225)
    outline = BLUE_DARK if primary else (160, 160, 160)
    fg = (255, 255, 255) if primary else DARK
    draw.rectangle((pt(x), pt(y), pt(x + w), pt(y + h)), fill=fill, outline=outline, width=pt(1))
    text(draw, x + w / 2, y + h / 2, label, btn_fnt, fg, anchor="mm")


def tooltip(draw, x, y, w, value, small_fnt):
    h = 54
    draw.rounded_rectangle((pt(x), pt(y), pt(x + w), pt(y + h)), radius=pt(6), fill=(255, 249, 196), outline=(184, 166, 0), width=pt(1))
    # указатель
    draw.polygon([(pt(x + 20), pt(y)), (pt(x + 32), pt(y)), (pt(x + 26), pt(y - 9))], fill=(255, 249, 196), outline=(184, 166, 0))
    draw.line([(pt(x + 22), pt(y)), (pt(x + 30), pt(y))], fill=(255, 249, 196), width=pt(2))
    text(draw, x + 10, y + 8, value, small_fnt, DARK)


def error_dialog(draw, x, y, w, h, title, lines, title_fnt, body_fnt, btn_fnt):
    draw.rectangle((pt(x), pt(y), pt(x + w), pt(y + h)), fill=(255, 255, 255), outline=(120, 120, 120), width=pt(1))
    draw.rectangle((pt(x + 1), pt(y + 1), pt(x + w - 1), pt(y + 34)), fill=(255, 255, 255))
    draw.line((pt(x + 1), pt(y + 34), pt(x + w - 1), pt(y + 34)), fill=BORDER, width=pt(1))
    text(draw, x + 10, y + 8, title, title_fnt, DARK)
    # крестик
    cx, cy, r = x + w - 18, y + 16, 7
    draw.line((pt(cx - r), pt(cy - r), pt(cx + r), pt(cy + r)), fill=DARK, width=pt(1))
    draw.line((pt(cx + r), pt(cy - r), pt(cx - r), pt(cy + r)), fill=DARK, width=pt(1))

    # красный значок ошибки
    ix, iy, ir = x + 42, y + 74, 20
    draw.ellipse((pt(ix - ir), pt(iy - ir), pt(ix + ir), pt(iy + ir)), fill=(214, 39, 40))
    draw.line((pt(ix - 10), pt(iy - 10), pt(ix + 10), pt(iy + 10)), fill=(255, 255, 255), width=pt(4))
    draw.line((pt(ix + 10), pt(iy - 10), pt(ix - 10), pt(iy + 10)), fill=(255, 255, 255), width=pt(4))

    ty = y + 58
    for line in lines:
        text(draw, x + 82, ty, line, body_fnt, DARK)
        ty += 22

    button(draw, x + w - 106, y + h - 46, 90, 30, "OK", btn_fnt)


def main_window(draw, x, y, w, h, title, title_fnt, label_fnt, small_fnt, value_fnt, btn_fnt,
                values=("80,0", "60,0", "120,0", "40,0", "50,0", "30,0"),
                status_lines=()):
    # Геометрия формы и элементов соответствует MainForm и SupportParametersControl.
    window(draw, x, y, w, h, title, title_fnt)
    group_box(draw, x + 16, y + 48, 358, 255, "Параметры опоры", label_fnt)
    labels = ["Длина опоры L, мм (60–150)", "Ширина опоры W, мм (50–100)",
              "Высота опоры H, мм (100–300)", "Длина паза d, мм (20–100)",
              "Высота паза h, мм (20–80)", "Глубина паза p, мм (20–80)"]
    for i, (label, value) in enumerate(zip(labels, values)):
        row_y = y + 70 + i * 34
        text(draw, x + 28, row_y, label, label_fnt)
        numeric(draw, x + 276, row_y - 3, 80, 25, value, value_fnt)
    checkbox(draw, x + 28, y + 265, "Сквозной паз (вырез на всю ширину W)", label_fnt)
    button(draw, x + 16, y + 313, 78, 32, "Сбросить", btn_fnt)
    button(draw, x + 100, y + 313, 123, 32, "Показать эскиз", btn_fnt)
    button(draw, x + 229, y + 313, 145, 32, "Построить модель", btn_fnt, primary=True)
    for i, line in enumerate(status_lines):
        text(draw, x + 16, y + 356 + i * 18, line, label_fnt, (153, 105, 0))
    # Обозначения областей вынесены за пределы окна и не имитируют элементы программы.
    text(draw, x, y - 25, "1 — описание и диапазоны     2 — ввод параметров", small_fnt, AREA)
    text(draw, x, y + h + 7, "3 — управление                       4 — состояние", small_fnt, AREA)
    for number, xx, yy in [("1", x + 8, y + 82), ("2", x + 360, y + 82),
                           ("3", x + 4, y + 320), ("4", x + 4, y + 360)]:
        text(draw, xx, yy, number, small_fnt, AREA)


def save(image, name):
    image = image.resize((image.width // S, image.height // S), Image.LANCZOS)
    path = os.path.join(OUT, name)
    image.save(path)
    print("saved", path, image.size)


def main():
    label_fnt = font(FONT_REG, 12)
    small_fnt = font(FONT_REG, 9)
    value_fnt = font(FONT_REG, 12)
    btn_fnt = font(FONT_REG, 12)
    title_fnt = font(FONT_REG, 13)

    # Макеты соответствуют текущей компоновке формы; сообщения без диалогов.
    # SupportMainWindow.png — размеченный реальный снимок, предоставленный пользователем.
    # Не перезаписываем его схематичным рендером.
    img, d = canvas(430, 500)
    main_window(d, 20, 35, 390, 436, "Опора с пазом — КОМПАС-3D", title_fnt,
                label_fnt, small_fnt, value_fnt, btn_fnt,
                values=("40,0", "60,0", "120,0", "40,0", "50,0", "30,0"),
                status_lines=("Проверьте параметры:",
                              "Значение длины опоры L = 40 мм выходит",
                              "за допустимый диапазон [60; 150] мм."))
    save(img, "SupportValidationError.png")

    img, d = canvas(430, 500)
    main_window(d, 20, 35, 390, 436, "Опора с пазом — КОМПАС-3D", title_fnt,
                label_fnt, small_fnt, value_fnt, btn_fnt,
                status_lines=("Ошибка: Не удалось запустить КОМПАС-3D.",))
    save(img, "SupportBuildError.png")

    # 4. Два вида детали и размерные линии, как в SketchForm.
    img, d = canvas(680, 420)
    text(d, 20, 5, "ОБЛАСТЬ ЭСКИЗА С РАЗМЕРАМИ", small_fnt, AREA)
    window(d, 20, 30, 640, 361, "Эскиз с размерами опоры", title_fnt)
    d.rectangle((pt(21), pt(67), pt(659), pt(390)), fill=(255, 255, 255))
    text(d, 40, 80, "Вид спереди", label_fnt, DARK)
    text(d, 360, 80, "Вид сверху", label_fnt, DARK)

    def line(x1,y1,x2,y2):
        d.line((pt(x1),pt(y1),pt(x2),pt(y2)),fill=GRAY,width=pt(1))
    def arrow(x,y,dx,dy):
        d.polygon([(pt(x),pt(y)), (pt(x+dx*7-dy*3),pt(y+dy*7+dx*3)),
                   (pt(x+dx*7+dy*3),pt(y+dy*7-dx*3))],fill=GRAY)
    def horizontal(x1,x2,edge,y,value):
        line(x1,edge,x1,y);line(x2,edge,x2,y);line(x1,y,x2,y)
        arrow(x1,y,1,0);arrow(x2,y,-1,0)
        text(d,(x1+x2)/2,y-17,value,label_fnt,DARK,anchor="ma")
    def vertical(y1,y2,edge,x,value):
        line(edge,y1,x,y1);line(edge,y2,x,y2);line(x,y1,x,y2)
        arrow(x,y1,0,1);arrow(x,y2,0,-1)
        # Белая подложка и подпись по центру, как у реальной формы.
        width=d.textlength(value,font=label_fnt)/S
        d.rectangle((pt(x-width/2),pt((y1+y2)/2-8),pt(x+width/2),pt((y1+y2)/2+9)),fill=(255,255,255))
        text(d,x,(y1+y2)/2,value,label_fnt,DARK,anchor="mm")
    # Геометрия по умолчанию: L=80, H=120, W=60, d=40, h=50, p=30.
    fx,fy,fw,fh=123,121,130,195
    sx,sy,sw,sh=fx+32.5,fy+56.875,65,81.25
    d.rectangle((pt(fx),pt(fy),pt(fx+fw),pt(fy+fh)),outline=DARK,width=pt(2))
    d.rectangle((pt(sx),pt(sy),pt(sx+sw),pt(sy+sh)),outline=DARK,width=pt(2))
    horizontal(fx,fx+fw,fy+fh,fy+fh+30,"L = 80")
    vertical(fy,fy+fh,fx,fx-30,"H = 120")
    horizontal(sx,sx+sw,sy,sy-20,"d = 40")
    vertical(sy,sy+sh,sx+sw,sx+sw+20,"h = 50")
    tx,ty,tw,th=398,136,220,165
    tslotx=tx+55
    d.rectangle((pt(tx),pt(ty),pt(tx+tw),pt(ty+th)),outline=DARK,width=pt(2))
    d.rectangle((pt(tslotx),pt(ty),pt(tslotx+110),pt(ty+82.5)),outline=DARK,width=pt(2))
    horizontal(tx,tx+tw,ty+th,ty+th+30,"L = 80")
    vertical(ty,ty+th,tx,tx-30,"W = 60")
    vertical(ty,ty+82.5,tslotx+110,tslotx+130,"p = 30")
    text(d,40,363,"Размеры в мм. Схематическое изображение.",small_fnt,GRAY)
    save(img, "SupportSketchWindow.png")


if __name__ == "__main__":
    main()
