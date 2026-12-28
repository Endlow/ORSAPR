using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SupportApp
{
    /// <summary>Два схематических вида опоры с размерными линиями.</summary>
    public partial class SketchForm : Form
    {
        /// <summary>Параметры детали, отображаемые в окне эскиза.</summary>
        private readonly SupportParameters _parameters;

        // Позволяет открыть форму в конструкторе Visual Studio.
        /// <summary>Создаёт окно со схематичными видами опоры.</summary>
        public SketchForm() : this(SupportParameters.Default())
        {
        }

        /// <summary>Создаёт окно со схематичными видами опоры.</summary>
        /// <param name="parameters">Параметры опоры.</param>
        /// <exception cref="ArgumentNullException">Переданные параметры не заданы.</exception>
        public SketchForm(SupportParameters parameters)
        {
            _parameters = parameters ??
                throw new ArgumentNullException(nameof(parameters));
            InitializeComponent();
            sketchPlaceholder.Visible = false;
        }

        /// <summary>Рисует виды опоры и размерные линии.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void OnPaint(object sender, PaintEventArgs e)
        {
            //TODO: RSDN
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            using (var body = new Pen(Color.Black, 1.5f))
            using (var dimension = new Pen(Color.DimGray, 1f))
            using (var font = new Font("Segoe UI", 9f))
            using (var title = new Font("Segoe UI", 10f, FontStyle.Bold))
            {
                // Виды масштабируются независимо и центрируются.
                float panelWidth = sketchPanel.ClientSize.Width / 2f;
                g.DrawString("Вид спереди", title, Brushes.Black, 20, 15);
                g.DrawString("Вид сверху", title, Brushes.Black,
                    panelWidth + 20, 15);
                float l = (float)_parameters.SupportLength;
                float h = (float)_parameters.SupportHeight;
                float w = (float)_parameters.SupportWidth;
                float d = (float)_parameters.GrooveLength;
                float gh = (float)_parameters.GrooveHeight;
                float p = _parameters.ThroughSlot ? w :
                    (float)_parameters.GrooveDepth;

                float drawingHeight = sketchPanel.ClientSize.Height - 130f;
                float scaleFront = Math.Min((panelWidth - 100f) / l,
                    drawingHeight / h);
                float fw = l * scaleFront;
                float fh = h * scaleFront;
                float fx = (panelWidth - fw) / 2f + 8f;
                float fy = 55f + (drawingHeight - fh) / 2f;
                g.DrawRectangle(body, fx, fy, fw, fh);
                float slotX = fx + (l - d) * scaleFront / 2f;
                float slotY = fy + (h - gh) * scaleFront / 2f;
                g.DrawRectangle(body, slotX, slotY, d * scaleFront,
                    gh * scaleFront);
                Horizontal(g, dimension, font, fx, fx + fw, fy + fh,
                    fy + fh + 30, "L = " + l.ToString("0.#"));
                Vertical(g, dimension, font, fy, fy + fh, fx, fx - 30,
                    "H = " + h.ToString("0.#"));
                Horizontal(g, dimension, font, slotX, slotX + d * scaleFront,
                    slotY, slotY - 20, "d = " + d.ToString("0.#"));
                Vertical(g, dimension, font, slotY, slotY + gh * scaleFront,
                    slotX + d * scaleFront, slotX + d * scaleFront + 20,
                        "h = " + gh.ToString("0.#"));

                float scaleTop = Math.Min((panelWidth - 100f) / l,
                    drawingHeight / w);
                float tw = l * scaleTop;
                float th = w * scaleTop;
                float tx = panelWidth + (panelWidth - tw) / 2f + 8f;
                float ty = 55f + (drawingHeight - th) / 2f;
                g.DrawRectangle(body, tx, ty, tw, th);
                float topSlotX = tx + (l - d) * scaleTop / 2f;
                g.DrawRectangle(body, topSlotX, ty, d * scaleTop,
                    p * scaleTop);
                Horizontal(g, dimension, font, tx, tx + tw, ty + th,
                    ty + th + 30, "L = " + l.ToString("0.#"));
                Vertical(g, dimension, font, ty, ty + th, tx, tx - 30,
                    "W = " + w.ToString("0.#"));
                Vertical(g, dimension, font, ty, ty + p * scaleTop,
                    topSlotX + d * scaleTop,
                    topSlotX + d * scaleTop + 20,
                        _parameters.ThroughSlot ? "p = W" : "p = " +
                            p.ToString("0.#"));
                g.DrawString("Размеры в мм. Схематическое изображение.", font,
                    Brushes.DimGray, 20, sketchPanel.ClientSize.Height - 28);
            }
        }

        /// <summary>Рисует горизонтальную размерную линию с подписью.</summary>
        /// <param name="g">Поверхность рисования.</param>
        /// <param name="pen">Перо размерных линий.</param>
        /// <param name="font">Шрифт размерной надписи.</param>
        /// <param name="x1">Первая горизонтальная координата.</param>
        /// <param name="x2">Вторая горизонтальная координата.</param>
        /// <param name="edgeY">Вертикальная координата выносной линии.</param>
        /// <param name="y">Вертикальная координата.</param>
        /// <param name="text">Подпись размера.</param>
        private static void Horizontal(Graphics g, Pen pen, Font font,
            float x1, float x2, float edgeY, float y, string text)
        {
            g.DrawLine(pen, x1, edgeY, x1, y);
            g.DrawLine(pen, x2, edgeY, x2, y);
            g.DrawLine(pen, x1, y, x2, y);
            Arrow(g, pen, x1, y, 1, 0);
            Arrow(g, pen, x2, y, -1, 0);
            SizeF size = g.MeasureString(text, font);
            g.DrawString(text, font, Brushes.Black,
                (x1 + x2 - size.Width) / 2, y - size.Height - 1);
        }

        /// <summary>Рисует вертикальную размерную линию с подписью.</summary>
        /// <param name="g">Поверхность рисования.</param>
        /// <param name="pen">Перо размерных линий.</param>
        /// <param name="font">Шрифт размерной надписи.</param>
        /// <param name="y1">Первая вертикальная координата.</param>
        /// <param name="y2">Вторая вертикальная координата.</param>
        /// <param name="edgeX">Горизонтальная координата выносной линии.</param>
        /// <param name="x">Горизонтальная координата.</param>
        /// <param name="text">Подпись размера.</param>
        private static void Vertical(Graphics g, Pen pen, Font font, float y1,
            float y2, float edgeX, float x, string text)
        {
            g.DrawLine(pen, edgeX, y1, x, y1);
            g.DrawLine(pen, edgeX, y2, x, y2);
            g.DrawLine(pen, x, y1, x, y2);
            Arrow(g, pen, x, y1, 0, 1);
            Arrow(g, pen, x, y2, 0, -1);
            SizeF size = g.MeasureString(text, font);
            g.FillRectangle(Brushes.White, x - size.Width / 2,
                (y1 + y2 - size.Height) / 2, size.Width, size.Height);
            g.DrawString(text, font, Brushes.Black, x - size.Width / 2,
                (y1 + y2 - size.Height) / 2);
        }

        /// <summary>Рисует стрелку размерной линии.</summary>
        /// <param name="g">Поверхность рисования.</param>
        /// <param name="pen">Перо размерных линий.</param>
        /// <param name="x">Горизонтальная координата.</param>
        /// <param name="y">Вертикальная координата.</param>
        /// <param name="dx">Горизонтальная составляющая направления.</param>
        /// <param name="dy">Вертикальная составляющая направления.</param>
        private static void Arrow(Graphics g, Pen pen, float x, float y,
            float dx, float dy)
        {
            const float length = 7;
            const float halfWidth = 3;
            PointF[] points = { new PointF(x, y),
                new PointF(x + dx * length - dy * halfWidth,
                    y + dy * length + dx * halfWidth),
                new PointF(x + dx * length + dy * halfWidth,
                    y + dy * length - dx * halfWidth) };
            g.FillPolygon(Brushes.DimGray, points);
        }
    }
}
