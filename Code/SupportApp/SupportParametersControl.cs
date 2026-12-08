using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SupportApp
{
    /// <summary>
    /// Пользовательский контрол ввода параметров опоры. Хранит коллекцию
    /// полей ввода, привязанных к <see cref="SupportParameter"/>.
    /// </summary>
    public partial class SupportParametersControl : UserControl
    {
        private readonly Dictionary<SupportParameter, NumericUpDown> _fields =
            new Dictionary<SupportParameter, NumericUpDown>();

        public event EventHandler ParametersChanged;

        /// <summary>Вызывается после выхода из числового поля.</summary>
        public event EventHandler ParameterEditCompleted;

        public SupportParametersControl()
        {
            InitializeComponent();
            _fields.Add(SupportParameter.SupportLength, supportLengthInput);
            _fields.Add(SupportParameter.SupportWidth, supportWidthInput);
            _fields.Add(SupportParameter.SupportHeight, supportHeightInput);
            _fields.Add(SupportParameter.GrooveLength, grooveLengthInput);
            _fields.Add(SupportParameter.GrooveHeight, grooveHeightInput);
            _fields.Add(SupportParameter.GrooveDepth, grooveDepthInput);
        }

        private void OnThroughSlotChanged(object sender, EventArgs e)
        {
            grooveDepthInput.Enabled = !_throughSlot.Checked;
            ParametersChanged?.Invoke(this, EventArgs.Empty);
        }

        private void OnParameterValidated(object sender, EventArgs e)
        {
            ParameterEditCompleted?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Читает значения из полей ввода и формирует модель параметров.</summary>
        public SupportParameters GetParameters()
        {
            return new SupportParameters
            {
                SupportLength = (double)_fields[SupportParameter.SupportLength].Value,
                SupportWidth = (double)_fields[SupportParameter.SupportWidth].Value,
                SupportHeight = (double)_fields[SupportParameter.SupportHeight].Value,
                GrooveLength = (double)_fields[SupportParameter.GrooveLength].Value,
                GrooveHeight = (double)_fields[SupportParameter.GrooveHeight].Value,
                GrooveDepth = (double)_fields[SupportParameter.GrooveDepth].Value,
                ThroughSlot = _throughSlot.Checked
            };
        }

        /// <summary>Заполняет поля ввода значениями из переданной модели.</summary>
        public void SetParameters(SupportParameters parameters)
        {
            if (parameters == null)
            {
                throw new ArgumentNullException(nameof(parameters));
            }

            _throughSlot.Checked = parameters.ThroughSlot;
            _fields[SupportParameter.SupportLength].Value = (decimal)parameters.SupportLength;
            _fields[SupportParameter.SupportWidth].Value = (decimal)parameters.SupportWidth;
            _fields[SupportParameter.SupportHeight].Value = (decimal)parameters.SupportHeight;
            _fields[SupportParameter.GrooveLength].Value = (decimal)parameters.GrooveLength;
            _fields[SupportParameter.GrooveHeight].Value = (decimal)parameters.GrooveHeight;
            _fields[SupportParameter.GrooveDepth].Value = (decimal)parameters.GrooveDepth;
        }

        public void SetDefault()
        {
            SetParameters(SupportParameters.Default());
        }

    }
}
