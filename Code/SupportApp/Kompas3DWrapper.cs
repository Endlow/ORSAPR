using System;

using Kompas6API5;

namespace SupportApp
{
    /// <summary>
    /// Обёртка над API КОМПАС-3D: создаёт документ, эскизы и операции
    /// выдавливания/вырезания. Для ряда ошибок используется
    /// <see cref="BuildException"/>.
    /// </summary>
    public class Kompas3DWrapper : IDisposable
    {
        /// <summary>Подключатель к COM-серверу КОМПАС-3D.</summary>
        private readonly KompasLauncher _launcher;
        /// <summary>Текущий трёхмерный документ.</summary>
        private ksDocument3D _document3D;
        /// <summary>Текущий компонент создаваемой детали.</summary>
        private ksPart _part;

        /// <summary>Создаёт обёртку с собственным подключателем к КОМПАС-3D.</summary>
        public Kompas3DWrapper()
        {
            _launcher = new KompasLauncher();
        }

        /// <summary>Получает подключение через принадлежащий обёртке подключатель.</summary>
        public void ConnectOrStart()
        {
            _launcher.ConnectOrStart();
        }

        /// <summary>Создаёт документ детали и получает её основной компонент.</summary>
        public void CreateNewPartDocument()
        {
            EnsureConnected();
            _document3D = (ksDocument3D)_launcher.Kompas.Document3D();
            if (!_document3D.Create(false, true))
            {
                throw new BuildException(
                    "Не удалось создать документ-деталь в КОМПАС-3D.");
            }
            _part = (ksPart)_document3D.GetPart(-1);
        }

        /// <summary>Создаёт эскиз и открывает его для редактирования.</summary>
        /// <param name="planeType">Идентификатор плоскости КОМПАС-3D.</param>
        /// <returns>Сеанс редактирования созданного эскиза.</returns>
        public SketchSession CreateSketch(int planeType)
        {
            EnsureConnected();
            const int sketchEntityType = 5;

            ksEntity sketch = (ksEntity)_part.NewEntity(sketchEntityType);
            ksSketchDefinition sketchDef =
                (ksSketchDefinition)sketch.GetDefinition();
            ksEntity plane =
                (ksEntity)_part.GetDefaultEntity((short)planeType);
            sketchDef.SetPlane(plane);
            sketch.Create();
            ksDocument2D doc2d = (ksDocument2D)sketchDef.BeginEdit();
            return new SketchSession(sketch, sketchDef, doc2d);
        }

        /// <summary>Строит основание операции выдавливания по эскизу.</summary>
        /// <param name="sketch">Эскиз операции.</param>
        /// <param name="depth">Глубина операции в миллиметрах.</param>
        public void BaseExtrude(ksEntity sketch, double depth)
        {
            EnsureConnected();
            const int baseExtrusionEntityType = 24;

            ksEntity boss =
                (ksEntity)_part.NewEntity(baseExtrusionEntityType);
            ksBaseExtrusionDefinition bossDef =
                (ksBaseExtrusionDefinition)boss.GetDefinition();
            bossDef.SetThinParam(false, (short)0, 0, 0);
            bossDef.SetSideParam(true, (short)0, depth, 0);
            bossDef.SetSketch(sketch);
            if (!boss.Create())
            {
                throw new BuildException(
                    "Операция выдавливания не выполнена.");
            }
            _part.RebuildModel();
        }

        /// <summary>Выполняет вырезание по эскизу на указанную глубину.</summary>
        /// <param name="sketch">Эскиз операции.</param>
        /// <param name="depth">Глубина операции в миллиметрах.</param>
        public void CutExtrude(ksEntity sketch, double depth)
        {
            EnsureConnected();
            const int cutExtrusionEntityType = 26;

            ksEntity cut = (ksEntity)_part.NewEntity(cutExtrusionEntityType);
            ksCutExtrusionDefinition cutDef =
                (ksCutExtrusionDefinition)cut.GetDefinition();
            cutDef.SetThinParam(false, (short)0, 0, 0);
            cutDef.SetSideParam(false, (short)0, depth, 0);
            cutDef.SetSketch(sketch);
            if (!cut.Create())
            {
                throw new BuildException(
                    "Операция вырезания не выполнена.");
            }
            _part.RebuildModel();
        }

        /// <summary>Пытается установить изометрическое направление просмотра.</summary>
        public void SetIsoView()
        {
            SetViewByName(new[] { "Изометрия XYZ",
                "Изометрия", "Isometric XYZ" });
        }

        /// <summary>Сохраняет документ детали по указанному пути.</summary>
        /// <param name="path">Путь к сохраняемому файлу модели.</param>
        public void SaveAs(string path)
        {
            EnsureConnected();
            try
            {
                _document3D.SaveAs(path);
            }
            catch (Exception ex)
            {
                throw new BuildException(
                    "Не удалось сохранить файл " +
                    "модели по указанному пути.\n" +
                    "Проверьте, что папка назначения " +
                    "существует и доступна для записи.",
                    ex);
            }

            if (!System.IO.File.Exists(path))
            {
                throw new BuildException(
                    "Не удалось сохранить файл " +
                    "модели по указанному пути.\n" +
                    "Проверьте, что папка назначения " +
                    "существует и доступна для записи.");
            }
        }

        /// <summary>Закрывает текущий документ и сбрасывает ссылки на него.</summary>
        public void CloseDocument()
        {
            if (_document3D != null)
            {
                try
                {
                    _document3D.close();
                }
                catch (Exception)
                {
                    // Документ уже мог быть
                    // закрыт пользователем в КОМПАС-3D.
                }

                _document3D = null;
                _part = null;
            }
        }

        /// <summary>Закрывает документ и освобождает принадлежащий подключатель.</summary>
        public void Dispose()
        {
            CloseDocument();
            _launcher.Dispose();
        }

        /// <summary>Проверяет наличие подключения к КОМПАС-3D.</summary>
        private void EnsureConnected()
        {
            if (!_launcher.IsConnected)
            {
                throw new BuildException(
                    "Нет подключения к КОМПАС-3D. " +
                    "Сначала выполните ConnectOrStart().");
            }
        }

        /// <summary>Устанавливает первый найденный вид из списка имён.</summary>
        /// <param name="names">Имена видов в порядке поиска.</param>
        private void SetViewByName(string[] names)
        {
            EnsureConnected();
            var views = (ksViewProjectionCollection)
                _document3D.GetViewProjectionCollection();
            foreach (string name in names)
            {
                ksViewProjection view =
                    (ksViewProjection)views.GetByName(name);
                if (view != null)
                {
                    view.SetCurrent();
                    return;
                }
            }
        }
    }
}
