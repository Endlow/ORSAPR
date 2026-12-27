using Kompas6API5;

namespace SupportApp
{
    /// <summary>Хранит объекты эскиза во время его редактирования.</summary>
    public class SketchSession
    {
        /// <summary>Возвращает объект эскиза для операции построения.</summary>
        public ksEntity Sketch { get; }

        /// <summary>Возвращает параметры редактируемого эскиза.</summary>
        public ksSketchDefinition Definition { get; }

        /// <summary>Возвращает двумерный документ для построения примитивов.</summary>
        public ksDocument2D Document2D { get; }

        /// <summary>Хранит объекты эскиза во время его редактирования.</summary>
        /// <param name="sketch">Эскиз операции.</param>
        /// <param name="definition">Параметры эскиза.</param>
        /// <param name="document2D">Документ для построения линий эскиза.</param>
        public SketchSession(ksEntity sketch, ksSketchDefinition definition,
            ksDocument2D document2D)
        {
            Sketch = sketch;
            Definition = definition;
            Document2D = document2D;
        }

        /// <summary>Завершает редактирование эскиза.</summary>
        public void Commit()
        {
            Definition.EndEdit();
        }
    }
}
