# -*- coding: utf-8 -*-
"""Создаёт editable-исходник UML-диаграммы для draw.io (diagrams.net).

Координаты классов берутся из той же раскладки, что рендерит PNG
(class_diagram.layout), поэтому исходник совпадает с рисунком в отчёте.
"""

import html
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

import class_diagram as diagram  # noqa: E402

OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)),
                   "SupportClassDiagram.drawio")


def class_value(name, fields, methods, properties=()):
    lines = ["<b>" + html.escape(name) + "</b>", "<hr>"]
    lines += ["<u>" + html.escape(x) + "</u>" if x.startswith("+ Groove") and "{readOnly}" in x else html.escape(x) for x in fields]
    if properties:
        lines += ["<hr>", "<i>«properties»</i>"]
        lines += ["<u>" + html.escape(x) + "</u>" if "Range :" in x else html.escape(x) for x in properties]
    if not name.startswith("«enumeration»"):
        lines += ["<hr>"]
        lines += ["<u>" + html.escape(x) + "</u>" if x.startswith("+ Default()") else html.escape(x) for x in methods]
    return "<br>".join(lines)


def main():
    boxes, width, height = diagram.layout()

    cells = []
    for spec in diagram.CLASSES:
        box = boxes[spec["id"]]
        cells.append(
            f'        <mxCell id="{spec["id"]}" '
            f'value="{html.escape(class_value(spec["name"], spec["fields"], spec["methods"], spec.get("properties", [])), quote=True)}" '
            f'style="rounded=0;whiteSpace=wrap;html=1;align=left;verticalAlign=top;'
            f'fontFamily=Helvetica;fontSize=13;fillColor=#DCE6F2;strokeColor=#2F4F6F;'
            f'strokeWidth=2;" vertex="1" parent="1">\n'
            f'          <mxGeometry x="{box["x"]:.0f}" y="{box["y"]:.0f}" '
            f'width="{box["w"]:.0f}" height="{box["h"]:.0f}" as="geometry"/>\n'
            f'        </mxCell>')

    paths = diagram.edge_paths(boxes)
    for i, (source, target, text, kind) in enumerate(diagram.EDGES):
        if kind == "composition":
            style = ("noEdgeStyle=1;rounded=0;html=1;"
                     "startArrow=diamondThin;startFill=1;endArrow=none;endFill=0;"
                     "strokeColor=#1F4E79;strokeWidth=2;fontColor=#505050;fontSize=13;")
        elif kind == "association":
            style = ("noEdgeStyle=1;rounded=0;html=1;"
                     "startArrow=none;endArrow=open;endFill=0;strokeColor=#1F4E79;strokeWidth=2;")
        elif kind == "realization":
            style = ("noEdgeStyle=1;rounded=0;html=1;dashed=1;"
                     "startArrow=none;endArrow=block;endFill=0;endSize=14;"
                     "strokeColor=#1F4E79;strokeWidth=2;")
        else:
            style = ("noEdgeStyle=1;rounded=0;html=1;dashed=1;"
                     "startArrow=none;endArrow=open;endFill=0;"
                     "strokeColor=#78501E;strokeWidth=2;fontColor=#505050;fontSize=13;"
                     "labelBackgroundColor=#FFFFFF;")
        points = paths[(source, target)]
        sb, tb = boxes[source], boxes[target]
        x1, y1 = points[0]
        x2, y2 = points[-1]
        style += (f'exitX={(x1-sb["x"])/sb["w"]:.5f};'
                  f'exitY={(y1-sb["y"])/sb["h"]:.5f};exitPerimeter=0;'
                  f'entryX={(x2-tb["x"])/tb["w"]:.5f};'
                  f'entryY={(y2-tb["y"])/tb["h"]:.5f};entryPerimeter=0;')
        intermediate = ''.join(f'<mxPoint x="{x:.2f}" y="{y:.2f}"/>' for x,y in points[1:-1])
        waypoint_xml = f'<Array as="points">{intermediate}</Array>' if intermediate else ''
        geometry = f'<mxGeometry x="0.8" relative="1" as="geometry">{waypoint_xml}</mxGeometry>'
        cells.append(
            f'        <mxCell id="edge{i}" value="{html.escape(text)}" style="{style}" '
            f'edge="1" parent="1" source="{source}" target="{target}">\n'
            f'          {geometry}\n'
            f'        </mxCell>')
        if kind in ("composition", "association"):
            m1, m2 = diagram.MULTIPLICITIES[(source, target)]
            for end, pos, value in (("source", -0.85, m1), ("target", 0.85, m2)):
                cells.append(
                    f'        <mxCell id="edge{i}-{end}" value="{html.escape(value)}" '
                    f'style="edgeLabel;html=1;align=center;verticalAlign=middle;" '
                    f'vertex="1" connectable="0" parent="edge{i}">'
                    f'<mxGeometry x="{pos}" relative="1" as="geometry"/></mxCell>')

    body = "\n".join(cells)
    xml = f'''<mxfile host="app.diagrams.net" agent="SupportClassDiagram generator" version="24.0.0">
  <diagram id="support-class-diagram" name="Support class diagram">
    <mxGraphModel dx="{width}" dy="{height}" grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="{width}" pageHeight="{height}" math="0" shadow="0">
      <root>
        <mxCell id="0"/>
        <mxCell id="1" parent="0"/>
{body}
      </root>
    </mxGraphModel>
  </diagram>
</mxfile>
'''
    with open(OUT, "w", encoding="utf-8") as f:
        f.write(xml)
    print("saved", OUT)


if __name__ == "__main__":
    main()
