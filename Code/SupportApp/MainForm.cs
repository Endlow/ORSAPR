using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SupportApp
{
    /// <summary>
    /// Главное окно приложения. Отвечает за компоновку, валидацию
    /// и вызов строителя модели; геометрию строит <see cref="SupportBuilder"/>.
    /// </summary>
    public class MainForm : Form
    {
        private readonly SupportParametersControl _parametersControl =
            new SupportParametersControl();

        private readonly SupportBuilder _builder = new SupportBuilder();
        private readonly Label _statusLabel = new Label();
        private bool _showingValidationErrors;

        public MainForm()
        {
            Text = "Опора с пазом — КОМПАС-3D";
            ClientSize = new Size(440, 415);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10f);

            var parametersGroup = new GroupBox
            {
                Text = "Параметры опоры",
                Location = new Point(16, 12),
                Size = new Size(408, 270)
            };
            _parametersControl.Dock = DockStyle.Fill;
            parametersGroup.Controls.Add(_parametersControl);

            var resetButton = new Button
            {
                Text = "Сбросить",
                Location = new Point(16, 292),
                Size = new Size(90, 32)
            };
            resetButton.Click += (sender, e) => ResetParameters();

            var sketchButton = new Button
            {
                Text = "Показать эскиз",
                Location = new Point(114, 292),
                Size = new Size(135, 32)
            };
            sketchButton.Click += (sender, e) => ShowSketch();

            var buildButton = new Button
            {
                Text = "Построить модель",
                Location = new Point(257, 292),
                Size = new Size(167, 32),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            buildButton.Click += OnBuildModelClick;

            // Область прокручивается, если ошибок несколько или сообщение длинное.
            var statusPanel = new Panel
            {
                Location = new Point(16, 334),
                Size = new Size(408, 68),
                AutoScroll = true
            };
            _statusLabel.AutoSize = true;
            _statusLabel.MaximumSize = new Size(380, 0);
            _statusLabel.ForeColor = Color.FromArgb(153, 105, 0);
            statusPanel.Controls.Add(_statusLabel);

            Controls.AddRange(new Control[]
            {
                parametersGroup, resetButton, sketchButton, buildButton, statusPanel
            });

            _parametersControl.ParametersChanged += (sender, e) =>
            {
                if (_showingValidationErrors)
                {
                    ValidateParameters(_parametersControl.GetParameters());
                }
                else
                {
                    _statusLabel.Text = string.Empty;
                }
            };

            ResetParameters();
        }

        private void ResetParameters()
        {
            _showingValidationErrors = false;
            _parametersControl.SetDefault();
            _statusLabel.Text = string.Empty;
        }

        private void ShowSketch()
        {
            using (var sketch = new SketchForm(_parametersControl.GetParameters()))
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
        private IReadOnlyList<ValidationError> ValidateParameters(SupportParameters parameters)
        {
            var errors = parameters.Validate();

            _showingValidationErrors = errors.Count > 0;
            _statusLabel.Text = _showingValidationErrors
                ? "Проверьте параметры:\n" + string.Join("\n", errors.Select(x => x.Message))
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
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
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
    }
}
