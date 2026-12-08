namespace SupportApp
{
    partial class SupportParametersControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel parameterLayout;
        private System.Windows.Forms.Label supportLengthLabel;
        private System.Windows.Forms.NumericUpDown supportLengthInput;
        private System.Windows.Forms.Label supportWidthLabel;
        private System.Windows.Forms.NumericUpDown supportWidthInput;
        private System.Windows.Forms.Label supportHeightLabel;
        private System.Windows.Forms.NumericUpDown supportHeightInput;
        private System.Windows.Forms.Label grooveLengthLabel;
        private System.Windows.Forms.NumericUpDown grooveLengthInput;
        private System.Windows.Forms.Label grooveHeightLabel;
        private System.Windows.Forms.NumericUpDown grooveHeightInput;
        private System.Windows.Forms.Label grooveDepthLabel;
        private System.Windows.Forms.NumericUpDown grooveDepthInput;
        private System.Windows.Forms.CheckBox _throughSlot;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.parameterLayout = new System.Windows.Forms.TableLayoutPanel();
            this.supportLengthLabel = new System.Windows.Forms.Label();
            this.supportLengthInput = new System.Windows.Forms.NumericUpDown();
            this.supportWidthLabel = new System.Windows.Forms.Label();
            this.supportWidthInput = new System.Windows.Forms.NumericUpDown();
            this.supportHeightLabel = new System.Windows.Forms.Label();
            this.supportHeightInput = new System.Windows.Forms.NumericUpDown();
            this.grooveLengthLabel = new System.Windows.Forms.Label();
            this.grooveLengthInput = new System.Windows.Forms.NumericUpDown();
            this.grooveHeightLabel = new System.Windows.Forms.Label();
            this.grooveHeightInput = new System.Windows.Forms.NumericUpDown();
            this.grooveDepthLabel = new System.Windows.Forms.Label();
            this.grooveDepthInput = new System.Windows.Forms.NumericUpDown();
            this._throughSlot = new System.Windows.Forms.CheckBox();
            this.parameterLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.supportLengthInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.supportWidthInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.supportHeightInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grooveLengthInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grooveHeightInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grooveDepthInput)).BeginInit();
            this.SuspendLayout();
            // parameterLayout
            this.parameterLayout.AutoSize = true;
            this.parameterLayout.ColumnCount = 2;
            this.parameterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.parameterLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.parameterLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.parameterLayout.Name = "parameterLayout";
            this.parameterLayout.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this.parameterLayout.RowCount = 7;
            this.parameterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.parameterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.parameterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.parameterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.parameterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.parameterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.parameterLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.parameterLayout.Controls.Add(this.supportLengthLabel, 0, 0);
            this.parameterLayout.Controls.Add(this.supportLengthInput, 1, 0);
            this.parameterLayout.Controls.Add(this.supportWidthLabel, 0, 1);
            this.parameterLayout.Controls.Add(this.supportWidthInput, 1, 1);
            this.parameterLayout.Controls.Add(this.supportHeightLabel, 0, 2);
            this.parameterLayout.Controls.Add(this.supportHeightInput, 1, 2);
            this.parameterLayout.Controls.Add(this.grooveLengthLabel, 0, 3);
            this.parameterLayout.Controls.Add(this.grooveLengthInput, 1, 3);
            this.parameterLayout.Controls.Add(this.grooveHeightLabel, 0, 4);
            this.parameterLayout.Controls.Add(this.grooveHeightInput, 1, 4);
            this.parameterLayout.Controls.Add(this.grooveDepthLabel, 0, 5);
            this.parameterLayout.Controls.Add(this.grooveDepthInput, 1, 5);
            this.parameterLayout.Controls.Add(this._throughSlot, 0, 6);
            this.parameterLayout.SetColumnSpan(this._throughSlot, 2);
            // supportLengthLabel
            this.supportLengthLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.supportLengthLabel.AutoSize = true;
            this.supportLengthLabel.Margin = new System.Windows.Forms.Padding(2, 4, 8, 4);
            this.supportLengthLabel.Name = "supportLengthLabel";
            this.supportLengthLabel.Text = "Длина опоры L, мм (60–150)";
            // supportLengthInput
            this.supportLengthInput.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.supportLengthInput.DecimalPlaces = 1;
            this.supportLengthInput.Minimum = new decimal(new int[] {10000, 0, 0, -2147483648});
            this.supportLengthInput.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.supportLengthInput.Value = new decimal(new int[] {80, 0, 0, 0});
            this.supportLengthInput.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.supportLengthInput.Name = "supportLengthInput";
            this.supportLengthInput.Size = new System.Drawing.Size(80, 25);
            this.supportLengthInput.TabIndex = 0;
            this.supportLengthInput.Validated += new System.EventHandler(this.OnParameterValidated);
            // supportWidthLabel
            this.supportWidthLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.supportWidthLabel.AutoSize = true;
            this.supportWidthLabel.Margin = new System.Windows.Forms.Padding(2, 4, 8, 4);
            this.supportWidthLabel.Name = "supportWidthLabel";
            this.supportWidthLabel.Text = "Ширина опоры W, мм (50–100)";
            // supportWidthInput
            this.supportWidthInput.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.supportWidthInput.DecimalPlaces = 1;
            this.supportWidthInput.Minimum = new decimal(new int[] {10000, 0, 0, -2147483648});
            this.supportWidthInput.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.supportWidthInput.Value = new decimal(new int[] {60, 0, 0, 0});
            this.supportWidthInput.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.supportWidthInput.Name = "supportWidthInput";
            this.supportWidthInput.Size = new System.Drawing.Size(80, 25);
            this.supportWidthInput.TabIndex = 1;
            this.supportWidthInput.Validated += new System.EventHandler(this.OnParameterValidated);
            // supportHeightLabel
            this.supportHeightLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.supportHeightLabel.AutoSize = true;
            this.supportHeightLabel.Margin = new System.Windows.Forms.Padding(2, 4, 8, 4);
            this.supportHeightLabel.Name = "supportHeightLabel";
            this.supportHeightLabel.Text = "Высота опоры H, мм (100–300)";
            // supportHeightInput
            this.supportHeightInput.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.supportHeightInput.DecimalPlaces = 1;
            this.supportHeightInput.Minimum = new decimal(new int[] {10000, 0, 0, -2147483648});
            this.supportHeightInput.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.supportHeightInput.Value = new decimal(new int[] {120, 0, 0, 0});
            this.supportHeightInput.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.supportHeightInput.Name = "supportHeightInput";
            this.supportHeightInput.Size = new System.Drawing.Size(80, 25);
            this.supportHeightInput.TabIndex = 2;
            this.supportHeightInput.Validated += new System.EventHandler(this.OnParameterValidated);
            // grooveLengthLabel
            this.grooveLengthLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.grooveLengthLabel.AutoSize = true;
            this.grooveLengthLabel.Margin = new System.Windows.Forms.Padding(2, 4, 8, 4);
            this.grooveLengthLabel.Name = "grooveLengthLabel";
            this.grooveLengthLabel.Text = "Длина паза d, мм (20–100)";
            // grooveLengthInput
            this.grooveLengthInput.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.grooveLengthInput.DecimalPlaces = 1;
            this.grooveLengthInput.Minimum = new decimal(new int[] {10000, 0, 0, -2147483648});
            this.grooveLengthInput.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.grooveLengthInput.Value = new decimal(new int[] {40, 0, 0, 0});
            this.grooveLengthInput.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.grooveLengthInput.Name = "grooveLengthInput";
            this.grooveLengthInput.Size = new System.Drawing.Size(80, 25);
            this.grooveLengthInput.TabIndex = 3;
            this.grooveLengthInput.Validated += new System.EventHandler(this.OnParameterValidated);
            // grooveHeightLabel
            this.grooveHeightLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.grooveHeightLabel.AutoSize = true;
            this.grooveHeightLabel.Margin = new System.Windows.Forms.Padding(2, 4, 8, 4);
            this.grooveHeightLabel.Name = "grooveHeightLabel";
            this.grooveHeightLabel.Text = "Высота паза h, мм (20–80)";
            // grooveHeightInput
            this.grooveHeightInput.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.grooveHeightInput.DecimalPlaces = 1;
            this.grooveHeightInput.Minimum = new decimal(new int[] {10000, 0, 0, -2147483648});
            this.grooveHeightInput.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.grooveHeightInput.Value = new decimal(new int[] {50, 0, 0, 0});
            this.grooveHeightInput.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.grooveHeightInput.Name = "grooveHeightInput";
            this.grooveHeightInput.Size = new System.Drawing.Size(80, 25);
            this.grooveHeightInput.TabIndex = 4;
            this.grooveHeightInput.Validated += new System.EventHandler(this.OnParameterValidated);
            // grooveDepthLabel
            this.grooveDepthLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.grooveDepthLabel.AutoSize = true;
            this.grooveDepthLabel.Margin = new System.Windows.Forms.Padding(2, 4, 8, 4);
            this.grooveDepthLabel.Name = "grooveDepthLabel";
            this.grooveDepthLabel.Text = "Глубина паза p, мм (20–80)";
            // grooveDepthInput
            this.grooveDepthInput.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.grooveDepthInput.DecimalPlaces = 1;
            this.grooveDepthInput.Minimum = new decimal(new int[] {10000, 0, 0, -2147483648});
            this.grooveDepthInput.Maximum = new decimal(new int[] {10000, 0, 0, 0});
            this.grooveDepthInput.Value = new decimal(new int[] {30, 0, 0, 0});
            this.grooveDepthInput.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.grooveDepthInput.Name = "grooveDepthInput";
            this.grooveDepthInput.Size = new System.Drawing.Size(80, 25);
            this.grooveDepthInput.TabIndex = 5;
            this.grooveDepthInput.Validated += new System.EventHandler(this.OnParameterValidated);
            // _throughSlot
            this._throughSlot.AutoSize = true;
            this._throughSlot.Margin = new System.Windows.Forms.Padding(2, 8, 2, 2);
            this._throughSlot.Name = "_throughSlot";
            this._throughSlot.TabIndex = 6;
            this._throughSlot.Text = "Сквозной паз (вырез на всю ширину W)";
            this._throughSlot.UseVisualStyleBackColor = true;
            this._throughSlot.CheckedChanged += new System.EventHandler(this.OnThroughSlotChanged);
            // SupportParametersControl
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.parameterLayout);
            this.Name = "SupportParametersControl";
            this.Size = new System.Drawing.Size(352, 230);
            this.parameterLayout.ResumeLayout(false);
            this.parameterLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.supportLengthInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.supportWidthInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.supportHeightInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grooveLengthInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grooveHeightInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grooveDepthInput)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
