using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SupportApp
{
    /// <summary>
    /// Пользовательский контрол ввода параметров опоры. Хранит коллекцию
    /// полей ввода, привязанных к <see cref="SupportParameterId"/>.
    /// </summary>
    public partial class SupportParametersControl : UserControl
    {
        /// <summary>Связывает идентификаторы параметров с полями числового ввода.</summary>
        private readonly Dictionary<SupportParameterId, NumericUpDown>
            _fields = new Dictionary<SupportParameterId, NumericUpDown>();

        /// <summary>Возникает при изменении режима сквозного паза.</summary>
        public event EventHandler ParametersChanged;

        /// <summary>Вызывается после выхода из числового поля.</summary>
        public event EventHandler ParameterEditCompleted;

        /// <summary>Создаёт контрол и связывает идентификаторы с полями ввода.</summary>
        public SupportParametersControl()
        {
            InitializeComponent();
            _fields.Add(SupportParameterId.SupportLength, supportLengthInput);
            _fields.Add(SupportParameterId.SupportWidth, supportWidthInput);
            _fields.Add(SupportParameterId.SupportHeight, supportHeightInput);
            _fields.Add(SupportParameterId.GrooveLength, grooveLengthInput);
            _fields.Add(SupportParameterId.GrooveHeight, grooveHeightInput);
            _fields.Add(SupportParameterId.GrooveDepth, grooveDepthInput);
        }

        /// <summary>Переключает доступность глубины и уведомляет об изменении.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void OnThroughSlotChanged(object sender, EventArgs e)
        {
            grooveDepthInput.Enabled = !_throughSlot.Checked;
            ParametersChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Уведомляет форму о завершении редактирования поля.</summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void OnParameterValidated(object sender, EventArgs e)
        {
            ParameterEditCompleted?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Читает значения полей и формирует модель параметров.
        /// </summary>
        /// <returns>Модель параметров, прочитанная из полей.</returns>
        public SupportParameters GetParameters()
        {
            return new SupportParameters
            {
                SupportLength =
                    (double)_fields[SupportParameterId.SupportLength].Value,
                SupportWidth =
                    (double)_fields[SupportParameterId.SupportWidth].Value,
                SupportHeight =
                    (double)_fields[SupportParameterId.SupportHeight].Value,
                GrooveLength =
                    (double)_fields[SupportParameterId.GrooveLength].Value,
                GrooveHeight =
                    (double)_fields[SupportParameterId.GrooveHeight].Value,
                GrooveDepth =
                    (double)_fields[SupportParameterId.GrooveDepth].Value,
                ThroughSlot = _throughSlot.Checked
            };
        }

        /// <summary>
        /// Заполняет поля значениями из переданной модели.
        /// </summary>
        /// <param name="parameters">Параметры опоры.</param>
        /// <exception cref="ArgumentNullException">Переданные параметры не заданы.</exception>
        public void SetParameters(SupportParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            _throughSlot.Checked = parameters.ThroughSlot;
            _fields[SupportParameterId.SupportLength].Value =
                (decimal)parameters.SupportLength;
            _fields[SupportParameterId.SupportWidth].Value =
                (decimal)parameters.SupportWidth;
            _fields[SupportParameterId.SupportHeight].Value =
                (decimal)parameters.SupportHeight;
            _fields[SupportParameterId.GrooveLength].Value =
                (decimal)parameters.GrooveLength;
            _fields[SupportParameterId.GrooveHeight].Value =
                (decimal)parameters.GrooveHeight;
            _fields[SupportParameterId.GrooveDepth].Value =
                (decimal)parameters.GrooveDepth;
        }

        /// <summary>Заполняет поля параметрами по умолчанию.</summary>
        public void SetDefault()
        {
            SetParameters(SupportParameters.Default());
        }

    }
}
