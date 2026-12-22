using System;

namespace SupportApp
{
    /// <summary>
    /// Строит модель опоры с пазом по переданным параметрам.
    /// Единственная точка входа для MainForm — метод <see cref="Build"/>.
    /// </summary>
    public class SupportBuilder : IDisposable
    {
        private readonly Kompas3DWrapper _wrapper;

        public SupportBuilder()
        {
            _wrapper = new Kompas3DWrapper();
        }

        /// <summary>
        /// Полностью строит модель и сохраняет её по указанному пути.
        /// Вызывающий код должен предварительно
        /// проверить размеры через Validate().
        /// </summary>
        public void Build(SupportParameters parameters, string filePath)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "Путь к файлу модели не задан.", nameof(filePath));
            }

            _wrapper.ConnectOrStart();
            _wrapper.CreateNewPartDocument();

            BuildBase(parameters);
            BuildSlot(parameters);

            _wrapper.SetIsoView();
            SaveModel(filePath);
        }

        /// <summary>Строит основание опоры —
        /// прямоугольную стойку L × W × H.</summary>
        private void BuildBase(SupportParameters parameters)
        {
            const int planeType = 1;
            const int lineStyle = 1;

            var sketch = _wrapper.CreateSketch(planeType);
            double halfLength = parameters.SupportLength / 2;
            double halfHeight = parameters.SupportHeight / 2;

            sketch.Document2D.ksLineSeg(-halfLength, -halfHeight, halfLength,
                -halfHeight, lineStyle);
            sketch.Document2D.ksLineSeg(halfLength, -halfHeight, halfLength,
                halfHeight, lineStyle);
            sketch.Document2D.ksLineSeg(halfLength, halfHeight, -halfLength,
                halfHeight, lineStyle);
            sketch.Document2D.ksLineSeg(-halfLength, halfHeight, -halfLength,
                -halfHeight, lineStyle);
            sketch.Commit();

            _wrapper.BaseExtrude(sketch.Sketch, parameters.SupportWidth);
        }

        /// <summary>Строит паз d × h глубиной p
        /// (или на всю ширину W).</summary>
        private void BuildSlot(SupportParameters parameters)
        {
            const int planeType = 1;
            const int lineStyle = 1;

            var sketch = _wrapper.CreateSketch(planeType);
            double halfLength = parameters.GrooveLength / 2;
            double halfHeight = parameters.GrooveHeight / 2;

            sketch.Document2D.ksLineSeg(-halfLength, -halfHeight, halfLength,
                -halfHeight, lineStyle);
            sketch.Document2D.ksLineSeg(halfLength, -halfHeight, halfLength,
                halfHeight, lineStyle);
            sketch.Document2D.ksLineSeg(halfLength, halfHeight, -halfLength,
                halfHeight, lineStyle);
            sketch.Document2D.ksLineSeg(-halfLength, halfHeight, -halfLength,
                -halfHeight, lineStyle);
            sketch.Commit();

            double depth = parameters.ThroughSlot
                ? parameters.SupportWidth
                : parameters.GrooveDepth;
            _wrapper.CutExtrude(sketch.Sketch, depth);
        }

        private void SaveModel(string filePath)
        {
            _wrapper.SaveAs(filePath);
        }

        public void CloseModel()
        {
            _wrapper.CloseDocument();
        }

        public void Dispose()
        {
            _wrapper.Dispose();
        }
    }
}
