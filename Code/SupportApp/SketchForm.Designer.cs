namespace SupportApp
{
    partial class SketchForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel sketchPanel;
        private System.Windows.Forms.Label sketchPlaceholder;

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
            this.sketchPanel = new System.Windows.Forms.Panel();
            this.sketchPlaceholder = new System.Windows.Forms.Label();
            this.sketchPanel.SuspendLayout();
            this.SuspendLayout();
            // sketchPanel
            this.sketchPanel.BackColor = System.Drawing.Color.White;
            this.sketchPanel.Controls.Add(this.sketchPlaceholder);
            this.sketchPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sketchPanel.Name = "sketchPanel";
            this.sketchPanel.Size = new System.Drawing.Size(640, 325);
            this.sketchPanel.TabIndex = 0;
            this.sketchPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.OnPaint);
            // sketchPlaceholder: подсказка в конструкторе, скрыта при работе программы.
            this.sketchPlaceholder.AutoSize = true;
            this.sketchPlaceholder.Location = new System.Drawing.Point(20, 20);
            this.sketchPlaceholder.Name = "sketchPlaceholder";
            this.sketchPlaceholder.Text = "Область эскиза: изображение строится по параметрам при запуске";
            // SketchForm
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 325);
            this.Controls.Add(this.sketchPanel);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "SketchForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Эскиз с размерами опоры";
            this.sketchPanel.ResumeLayout(false);
            this.sketchPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
