namespace EllipseEditor
{
    partial class EllipseEditorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.toolbarPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.newButton = new System.Windows.Forms.Button();
            this.openButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.exportButton = new System.Windows.Forms.Button();
            this.colorButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.duplicateButton = new System.Windows.Forms.Button();
            this.moveUpButton = new System.Windows.Forms.Button();
            this.moveDownButton = new System.Windows.Forms.Button();
            this.randomButton = new System.Windows.Forms.Button();
            this.gridCheckBox = new System.Windows.Forms.CheckBox();
            this.hintLabel = new System.Windows.Forms.Label();
            this.canvasPanel = new EllipseEditor.DoubleBufferedPanel();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolbarPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            this.toolbarPanel.AutoSize = true;
            this.toolbarPanel.Controls.Add(this.newButton);
            this.toolbarPanel.Controls.Add(this.openButton);
            this.toolbarPanel.Controls.Add(this.saveButton);
            this.toolbarPanel.Controls.Add(this.exportButton);
            this.toolbarPanel.Controls.Add(this.colorButton);
            this.toolbarPanel.Controls.Add(this.deleteButton);
            this.toolbarPanel.Controls.Add(this.duplicateButton);
            this.toolbarPanel.Controls.Add(this.moveUpButton);
            this.toolbarPanel.Controls.Add(this.moveDownButton);
            this.toolbarPanel.Controls.Add(this.randomButton);
            this.toolbarPanel.Controls.Add(this.gridCheckBox);
            this.toolbarPanel.Controls.Add(this.hintLabel);
            this.toolbarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbarPanel.Location = new System.Drawing.Point(0, 0);
            this.toolbarPanel.Name = "toolbarPanel";
            this.toolbarPanel.Padding = new System.Windows.Forms.Padding(6);
            this.toolbarPanel.Size = new System.Drawing.Size(1060, 44);
            this.toolbarPanel.TabIndex = 0;

            this.newButton.AutoSize = true;
            this.newButton.Name = "newButton";
            this.newButton.Size = new System.Drawing.Size(75, 27);
            this.newButton.TabIndex = 0;
            this.newButton.Text = "Новый";
            this.newButton.UseVisualStyleBackColor = true;
            this.newButton.Click += new System.EventHandler(this.newButton_Click);

            this.openButton.AutoSize = true;
            this.openButton.Name = "openButton";
            this.openButton.Size = new System.Drawing.Size(75, 27);
            this.openButton.TabIndex = 1;
            this.openButton.Text = "Открыть";
            this.openButton.UseVisualStyleBackColor = true;
            this.openButton.Click += new System.EventHandler(this.openButton_Click);

            this.saveButton.AutoSize = true;
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(75, 27);
            this.saveButton.TabIndex = 2;
            this.saveButton.Text = "Сохранить";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);

            this.exportButton.AutoSize = true;
            this.exportButton.Name = "exportButton";
            this.exportButton.Size = new System.Drawing.Size(75, 27);
            this.exportButton.TabIndex = 3;
            this.exportButton.Text = "Экспорт PNG";
            this.exportButton.UseVisualStyleBackColor = true;
            this.exportButton.Click += new System.EventHandler(this.exportButton_Click);

            this.colorButton.AutoSize = true;
            this.colorButton.Name = "colorButton";
            this.colorButton.Size = new System.Drawing.Size(75, 27);
            this.colorButton.TabIndex = 4;
            this.colorButton.Text = "Цвет заливки";
            this.colorButton.UseVisualStyleBackColor = true;
            this.colorButton.Click += new System.EventHandler(this.colorButton_Click);

            this.deleteButton.AutoSize = true;
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.Size = new System.Drawing.Size(75, 27);
            this.deleteButton.TabIndex = 5;
            this.deleteButton.Text = "Удалить";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);

            this.duplicateButton.AutoSize = true;
            this.duplicateButton.Name = "duplicateButton";
            this.duplicateButton.Size = new System.Drawing.Size(85, 27);
            this.duplicateButton.TabIndex = 6;
            this.duplicateButton.Text = "Дублировать";
            this.duplicateButton.UseVisualStyleBackColor = true;
            this.duplicateButton.Click += new System.EventHandler(this.duplicateButton_Click);

            this.moveUpButton.AutoSize = true;
            this.moveUpButton.Name = "moveUpButton";
            this.moveUpButton.Size = new System.Drawing.Size(60, 27);
            this.moveUpButton.TabIndex = 7;
            this.moveUpButton.Text = "Выше";
            this.moveUpButton.UseVisualStyleBackColor = true;
            this.moveUpButton.Click += new System.EventHandler(this.moveUpButton_Click);

            this.moveDownButton.AutoSize = true;
            this.moveDownButton.Name = "moveDownButton";
            this.moveDownButton.Size = new System.Drawing.Size(60, 27);
            this.moveDownButton.TabIndex = 8;
            this.moveDownButton.Text = "Ниже";
            this.moveDownButton.UseVisualStyleBackColor = true;
            this.moveDownButton.Click += new System.EventHandler(this.moveDownButton_Click);

            this.randomButton.AutoSize = true;
            this.randomButton.Name = "randomButton";
            this.randomButton.Size = new System.Drawing.Size(85, 27);
            this.randomButton.TabIndex = 9;
            this.randomButton.Text = "Случайный";
            this.randomButton.UseVisualStyleBackColor = true;
            this.randomButton.Click += new System.EventHandler(this.randomButton_Click);

            this.gridCheckBox.AutoSize = true;
            this.gridCheckBox.Margin = new System.Windows.Forms.Padding(8, 7, 3, 0);
            this.gridCheckBox.Name = "gridCheckBox";
            this.gridCheckBox.Size = new System.Drawing.Size(60, 19);
            this.gridCheckBox.TabIndex = 10;
            this.gridCheckBox.Text = "Сетка";
            this.gridCheckBox.UseVisualStyleBackColor = true;
            this.gridCheckBox.CheckedChanged += new System.EventHandler(this.gridCheckBox_CheckedChanged);

            this.hintLabel.AutoSize = true;
            this.hintLabel.Margin = new System.Windows.Forms.Padding(12, 8, 3, 0);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(360, 15);
            this.hintLabel.TabIndex = 11;
            this.hintLabel.Text = "ЛКМ — рисовать (Shift — круг), по фигуре — двигать, Ctrl+ЛКМ — ресайз";

            this.canvasPanel.BackColor = System.Drawing.Color.White;
            this.canvasPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.canvasPanel.Location = new System.Drawing.Point(0, 44);
            this.canvasPanel.Name = "canvasPanel";
            this.canvasPanel.Size = new System.Drawing.Size(1060, 574);
            this.canvasPanel.TabIndex = 1;
            this.canvasPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.canvasPanel_Paint);
            this.canvasPanel.MouseDown += new System.Windows.Forms.MouseEventHandler(this.canvasPanel_MouseDown);
            this.canvasPanel.MouseMove += new System.Windows.Forms.MouseEventHandler(this.canvasPanel_MouseMove);
            this.canvasPanel.MouseUp += new System.Windows.Forms.MouseEventHandler(this.canvasPanel_MouseUp);

            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 618);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1060, 22);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "statusStrip";

            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(100, 17);
            this.statusLabel.Text = "Готово";

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 640);
            this.Controls.Add(this.canvasPanel);
            this.Controls.Add(this.toolbarPanel);
            this.Controls.Add(this.statusStrip);
            this.KeyPreview = true;
            this.Name = "EllipseEditorForm";
            this.Text = "Редактор эллипсов";
            this.toolbarPanel.ResumeLayout(false);
            this.toolbarPanel.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.FlowLayoutPanel toolbarPanel;
        private System.Windows.Forms.Button newButton;
        private System.Windows.Forms.Button openButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button exportButton;
        private System.Windows.Forms.Button colorButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button duplicateButton;
        private System.Windows.Forms.Button moveUpButton;
        private System.Windows.Forms.Button moveDownButton;
        private System.Windows.Forms.Button randomButton;
        private System.Windows.Forms.CheckBox gridCheckBox;
        private System.Windows.Forms.Label hintLabel;
        private EllipseEditor.DoubleBufferedPanel canvasPanel;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}
