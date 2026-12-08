namespace SupportApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox parametersGroup;
        private SupportApp.SupportParametersControl _parametersControl;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.Button sketchButton;
        private System.Windows.Forms.Button buildButton;
        private System.Windows.Forms.Panel statusPanel;
        private System.Windows.Forms.Label _statusLabel;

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
            this.parametersGroup = new System.Windows.Forms.GroupBox();
            this.resetButton = new System.Windows.Forms.Button();
            this.sketchButton = new System.Windows.Forms.Button();
            this.buildButton = new System.Windows.Forms.Button();
            this.statusPanel = new System.Windows.Forms.Panel();
            this._statusLabel = new System.Windows.Forms.Label();
            this._parametersControl = new SupportApp.SupportParametersControl();
            this.parametersGroup.SuspendLayout();
            this.statusPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // parametersGroup
            // 
            this.parametersGroup.Controls.Add(this._parametersControl);
            this.parametersGroup.Location = new System.Drawing.Point(16, 12);
            this.parametersGroup.Name = "parametersGroup";
            this.parametersGroup.Size = new System.Drawing.Size(358, 270);
            this.parametersGroup.TabIndex = 0;
            this.parametersGroup.TabStop = false;
            this.parametersGroup.Text = "Параметры опоры";
            // 
            // resetButton
            // 
            this.resetButton.Location = new System.Drawing.Point(16, 283);
            this.resetButton.Name = "resetButton";
            this.resetButton.Size = new System.Drawing.Size(78, 32);
            this.resetButton.TabIndex = 1;
            this.resetButton.Text = "Сбросить";
            this.resetButton.UseVisualStyleBackColor = true;
            this.resetButton.Click += new System.EventHandler(this.OnResetClick);
            // 
            // sketchButton
            // 
            this.sketchButton.Location = new System.Drawing.Point(100, 283);
            this.sketchButton.Name = "sketchButton";
            this.sketchButton.Size = new System.Drawing.Size(123, 32);
            this.sketchButton.TabIndex = 2;
            this.sketchButton.Text = "Показать эскиз";
            this.sketchButton.UseVisualStyleBackColor = true;
            this.sketchButton.Click += new System.EventHandler(this.OnSketchClick);
            // 
            // buildButton
            // 
            this.buildButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.buildButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buildButton.ForeColor = System.Drawing.Color.White;
            this.buildButton.Location = new System.Drawing.Point(229, 283);
            this.buildButton.Name = "buildButton";
            this.buildButton.Size = new System.Drawing.Size(145, 32);
            this.buildButton.TabIndex = 3;
            this.buildButton.Text = "Построить модель";
            this.buildButton.UseVisualStyleBackColor = false;
            this.buildButton.Click += new System.EventHandler(this.OnBuildModelClick);
            // 
            // statusPanel
            // 
            this.statusPanel.AutoScroll = true;
            this.statusPanel.Controls.Add(this._statusLabel);
            this.statusPanel.Location = new System.Drawing.Point(16, 319);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.Size = new System.Drawing.Size(358, 68);
            this.statusPanel.TabIndex = 4;
            // 
            // _statusLabel
            // 
            this._statusLabel.AutoSize = true;
            this._statusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(153)))), ((int)(((byte)(105)))), ((int)(((byte)(0)))));
            this._statusLabel.Location = new System.Drawing.Point(0, 0);
            this._statusLabel.MaximumSize = new System.Drawing.Size(330, 0);
            this._statusLabel.Name = "_statusLabel";
            this._statusLabel.Size = new System.Drawing.Size(0, 19);
            this._statusLabel.TabIndex = 0;
            // 
            // _parametersControl
            // 
            this._parametersControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._parametersControl.Location = new System.Drawing.Point(3, 21);
            this._parametersControl.Name = "_parametersControl";
            this._parametersControl.Size = new System.Drawing.Size(352, 246);
            this._parametersControl.TabIndex = 0;
            this._parametersControl.ParametersChanged += new System.EventHandler(this.OnParametersChanged);
            this._parametersControl.ParameterEditCompleted += new System.EventHandler(this.OnParametersChanged);
            this._parametersControl.Load += new System.EventHandler(this._parametersControl_Load);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 400);
            this.Controls.Add(this.parametersGroup);
            this.Controls.Add(this.resetButton);
            this.Controls.Add(this.sketchButton);
            this.Controls.Add(this.buildButton);
            this.Controls.Add(this.statusPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Опора с пазом — КОМПАС-3D";
            this.parametersGroup.ResumeLayout(false);
            this.statusPanel.ResumeLayout(false);
            this.statusPanel.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
