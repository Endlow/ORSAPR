using Kompas6API5;

namespace SupportApp
{
    public class SketchSession
    {
        public ksEntity Sketch { get; }

        public ksSketchDefinition Definition { get; }

        public ksDocument2D Document2D { get; }

        public SketchSession(ksEntity sketch, ksSketchDefinition definition,
            ksDocument2D document2D)
        {
            Sketch = sketch;
            Definition = definition;
            Document2D = document2D;
        }

        public void Commit()
        {
            Definition.EndEdit();
        }
    }
}
