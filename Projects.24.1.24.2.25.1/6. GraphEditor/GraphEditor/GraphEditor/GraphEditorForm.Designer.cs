namespace GraphEditor
{
    partial class GraphEditorForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layoutPanel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Panel gameBoardPanel;
        private System.Windows.Forms.Panel footerPanel;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label moveCountLabel;
        private System.Windows.Forms.Label helpLabel;
        private System.Windows.Forms.Button newGameButton;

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
            this.layoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.gameBoardPanel = new System.Windows.Forms.Panel();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.moveCountLabel = new System.Windows.Forms.Label();
            this.helpLabel = new System.Windows.Forms.Label();
            this.newGameButton = new System.Windows.Forms.Button();
            this.layoutPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();

this.layoutPanel.ColumnCount = 1;
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.Controls.Add(this.headerPanel, 0, 0);
            this.layoutPanel.Controls.Add(this.gameBoardPanel, 0, 1);
            this.layoutPanel.Controls.Add(this.footerPanel, 0, 2);
            this.layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutPanel.RowCount = 3;
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this.layoutPanel.BackColor = System.Drawing.Color.FromArgb(11, 17, 31);
            this.layoutPanel.Name = "layoutPanel";

this.headerPanel.BackColor = System.Drawing.Color.FromArgb(15, 24, 42);
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Controls.Add(this.subtitleLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Name = "headerPanel";

this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(244, 248, 255);
            this.titleLabel.Location = new System.Drawing.Point(26, 13);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(143, 41);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "СИГНАЛ";

this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(163, 180, 203);
            this.subtitleLabel.Location = new System.Drawing.Point(30, 66);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(359, 19);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Погасите все клетки. Ретрансляторы усиливают импульс.";

this.gameBoardPanel.BackColor = System.Drawing.Color.FromArgb(11, 17, 31);
            this.gameBoardPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gameBoardPanel.Name = "gameBoardPanel";
            this.gameBoardPanel.TabIndex = 1;
            this.gameBoardPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.GameBoardPanel_Paint);
            this.gameBoardPanel.MouseClick += new System.Windows.Forms.MouseEventHandler(this.GameBoardPanel_MouseClick);

this.footerPanel.BackColor = System.Drawing.Color.FromArgb(15, 24, 42);
            this.footerPanel.Controls.Add(this.statusLabel);
            this.footerPanel.Controls.Add(this.moveCountLabel);
            this.footerPanel.Controls.Add(this.helpLabel);
            this.footerPanel.Controls.Add(this.newGameButton);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerPanel.Name = "footerPanel";

this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statusLabel.ForeColor = System.Drawing.Color.FromArgb(226, 233, 242);
            this.statusLabel.Location = new System.Drawing.Point(26, 13);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(56, 19);
            this.statusLabel.TabIndex = 0;
            this.statusLabel.Text = "Готово";

this.moveCountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.moveCountLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.moveCountLabel.ForeColor = System.Drawing.Color.FromArgb(48, 211, 176);
            this.moveCountLabel.Location = new System.Drawing.Point(26, 38);
            this.moveCountLabel.Name = "moveCountLabel";
            this.moveCountLabel.Size = new System.Drawing.Size(250, 20);
            this.moveCountLabel.TabIndex = 1;
            this.moveCountLabel.Text = "Осталось ходов: 15";
            this.moveCountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

this.helpLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.helpLabel.ForeColor = System.Drawing.Color.FromArgb(163, 180, 203);
            this.helpLabel.Location = new System.Drawing.Point(26, 66);
            this.helpLabel.Name = "helpLabel";
            this.helpLabel.Size = new System.Drawing.Size(390, 54);
            this.helpLabel.TabIndex = 2;
            this.helpLabel.Text = "Обычная клетка переключает крест. Золотой ретранслятор меняет весь квадрат 3×3.";

this.newGameButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.newGameButton.BackColor = System.Drawing.Color.FromArgb(48, 211, 176);
            this.newGameButton.FlatAppearance.BorderSize = 0;
            this.newGameButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.newGameButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.newGameButton.ForeColor = System.Drawing.Color.FromArgb(11, 17, 31);
            this.newGameButton.Location = new System.Drawing.Point(526, 55);
            this.newGameButton.Name = "newGameButton";
            this.newGameButton.Size = new System.Drawing.Size(200, 39);
            this.newGameButton.TabIndex = 3;
            this.newGameButton.Text = "Новая игра";
            this.newGameButton.UseVisualStyleBackColor = false;
            this.newGameButton.Click += new System.EventHandler(this.NewGameButton_Click);

this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(11, 17, 31);
            this.ClientSize = new System.Drawing.Size(760, 720);
            this.Controls.Add(this.layoutPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MinimumSize = new System.Drawing.Size(680, 640);
            this.Name = "GraphEditorForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Сигнал — логическая игра";
            this.layoutPanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
