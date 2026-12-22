using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SupportApp
{
    /// <summary>
    /// Главное окно приложения. Отвечает за компоновку, валидацию
    /// и вызов строителя модели; геометрию строит
    /// <see cref="SupportBuilder"/>.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly SupportBuilder _builder = new SupportBuilder();

        public MainForm()
        {
            InitializeComponent();
            ResetParameters();
        }

        private void OnParametersChanged(object sender, EventArgs e)
        {
            ValidateParameters(_parametersControl.GetParameters());
        }

        private void OnResetClick(object sender, EventArgs e)
        {
            ResetParameters();
        }

        private void OnSketchClick(object sender, EventArgs e)
        {
            ShowSketch();
        }

        private void ResetParameters()
        {
            _parametersControl.SetDefault();
            _statusLabel.Text = string.Empty;
        }

        private void ShowSketch()
        {
            SupportParameters parameters = _parametersControl.GetParameters();
            if (ValidateParameters(parameters).Count > 0)
            {
                return;
            }

            using (var sketch = new SketchForm(parameters))
            {
                sketch.ShowDialog(this);
            }
        }

        /// <summary>
        /// Обработчик кнопки «Построить модель»: читает параметры,
        /// проверяет их и только при отсутствии ошибок вызывает строителя.
        /// </summary>
        private void OnBuildModelClick(object sender, EventArgs e)
        {
            SupportParameters parameters = _parametersControl.GetParameters();
            if (ValidateParameters(parameters).Count > 0)
            {
                return;
            }

            BuildModel(parameters);
        }

        /// <summary>
        /// Проверяет параметры и при наличии ошибок отображает их
        /// в области состояния. Возвращает список найденных ошибок.
        /// </summary>
        private IReadOnlyList<ValidationError>
            ValidateParameters(SupportParameters parameters)
        {
            var errors = parameters.Validate();

            _statusLabel.Text = errors.Count > 0
                ? "Проверьте параметры:\n" + string.Join("\n",
                    errors.Select(x => x.Message))
                : string.Empty;

            return errors;
        }

        private void BuildModel(SupportParameters parameters)
        {
            _statusLabel.Text = "Запуск КОМПАС-3D и построение модели…";
            Cursor = Cursors.WaitCursor;

            try
            {
                string directory = Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments),
                    "ОРСАПР");
                Directory.CreateDirectory(directory);

                string kind = parameters.ThroughSlot ? "сквозной" : "глухой";
                string path = Path.Combine(directory,
                    $"Опора_{parameters.SupportLength:0}x" +
                    $"{parameters.SupportWidth:0}x" +
                    $"{parameters.SupportHeight:0}_{kind}.m3d");

                _builder.Build(parameters, path);
                _statusLabel.Text = "Модель построена: " + path;
            }
            catch (Exception ex)
            {
                _statusLabel.Text = "Ошибка: " + ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _builder.Dispose();
            base.OnFormClosed(e);
        }

        private void OnParametersControlLoad(object sender, EventArgs e)
        {

        }
    }
}
