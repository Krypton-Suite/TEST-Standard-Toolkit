namespace TestForm
{
    partial class Windows11BackdropThemesDemo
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.kryptonManager1 = new Krypton.Toolkit.KryptonManager(this.components);
            this.kryptonPanelHeader = new Krypton.Toolkit.KryptonPanel();
            this.klblInstructions = new Krypton.Toolkit.KryptonLabel();
            this.klblTheme = new Krypton.Toolkit.KryptonLabel();
            this.cmbTheme = new Krypton.Toolkit.KryptonComboBox();
            this.klblStatus = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPanelCard = new Krypton.Toolkit.KryptonPanel();
            this.klblCard = new Krypton.Toolkit.KryptonLabel();
            this.kbtnSample = new Krypton.Toolkit.KryptonButton();
            this.kchkSample = new Krypton.Toolkit.KryptonCheckBox();
            this.ktxtSample = new Krypton.Toolkit.KryptonTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanelHeader)).BeginInit();
            this.kryptonPanelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTheme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanelCard)).BeginInit();
            this.kryptonPanelCard.SuspendLayout();
            this.SuspendLayout();
            //
            // kryptonPanelHeader
            //
            this.kryptonPanelHeader.Controls.Add(this.klblStatus);
            this.kryptonPanelHeader.Controls.Add(this.cmbTheme);
            this.kryptonPanelHeader.Controls.Add(this.klblTheme);
            this.kryptonPanelHeader.Controls.Add(this.klblInstructions);
            this.kryptonPanelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonPanelHeader.Location = new System.Drawing.Point(0, 0);
            this.kryptonPanelHeader.Name = "kryptonPanelHeader";
            this.kryptonPanelHeader.Size = new System.Drawing.Size(720, 132);
            this.kryptonPanelHeader.TabIndex = 0;
            //
            // klblInstructions
            //
            this.klblInstructions.Location = new System.Drawing.Point(16, 12);
            this.klblInstructions.Name = "klblInstructions";
            this.klblInstructions.Size = new System.Drawing.Size(680, 40);
            this.klblInstructions.StateCommon.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.klblInstructions.TabIndex = 0;
            this.klblInstructions.Values.Text = "Switch Mica and Acrylic, light and dark. The page below this strip is the desktop material. This strip and the card stay opaque.";
            //
            // klblTheme
            //
            this.klblTheme.Location = new System.Drawing.Point(16, 60);
            this.klblTheme.Name = "klblTheme";
            this.klblTheme.Size = new System.Drawing.Size(46, 20);
            this.klblTheme.TabIndex = 1;
            this.klblTheme.Values.Text = "Theme";
            //
            // cmbTheme
            //
            this.cmbTheme.DropDownWidth = 220;
            this.cmbTheme.Location = new System.Drawing.Point(112, 56);
            this.cmbTheme.Name = "cmbTheme";
            this.cmbTheme.Size = new System.Drawing.Size(220, 22);
            this.cmbTheme.TabIndex = 2;
            this.cmbTheme.SelectedIndexChanged += new System.EventHandler(this.cmbTheme_SelectedIndexChanged);
            //
            // klblStatus
            //
            this.klblStatus.Location = new System.Drawing.Point(16, 96);
            this.klblStatus.Name = "klblStatus";
            this.klblStatus.Size = new System.Drawing.Size(640, 20);
            this.klblStatus.TabIndex = 3;
            this.klblStatus.Values.Text = "Current theme";
            //
            // kryptonPanelCard
            //
            this.kryptonPanelCard.Controls.Add(this.ktxtSample);
            this.kryptonPanelCard.Controls.Add(this.kchkSample);
            this.kryptonPanelCard.Controls.Add(this.kbtnSample);
            this.kryptonPanelCard.Controls.Add(this.klblCard);
            this.kryptonPanelCard.Location = new System.Drawing.Point(24, 156);
            this.kryptonPanelCard.Name = "kryptonPanelCard";
            this.kryptonPanelCard.Size = new System.Drawing.Size(360, 180);
            this.kryptonPanelCard.TabIndex = 4;
            //
            // klblCard
            //
            this.klblCard.Location = new System.Drawing.Point(16, 16);
            this.klblCard.Name = "klblCard";
            this.klblCard.Size = new System.Drawing.Size(280, 20);
            this.klblCard.TabIndex = 0;
            this.klblCard.Values.Text = "This card stays opaque on the material.";
            //
            // kbtnSample
            //
            this.kbtnSample.Location = new System.Drawing.Point(16, 52);
            this.kbtnSample.Name = "kbtnSample";
            this.kbtnSample.Size = new System.Drawing.Size(140, 28);
            this.kbtnSample.TabIndex = 1;
            this.kbtnSample.Values.Text = "Sample button";
            //
            // kchkSample
            //
            this.kchkSample.Location = new System.Drawing.Point(16, 96);
            this.kchkSample.Name = "kchkSample";
            this.kchkSample.Size = new System.Drawing.Size(120, 20);
            this.kchkSample.TabIndex = 2;
            this.kchkSample.Values.Text = "Sample check";
            //
            // ktxtSample
            //
            this.ktxtSample.Location = new System.Drawing.Point(16, 128);
            this.ktxtSample.Name = "ktxtSample";
            this.ktxtSample.Size = new System.Drawing.Size(220, 23);
            this.ktxtSample.TabIndex = 3;
            this.ktxtSample.Text = "Sample text";
            //
            // Windows11BackdropThemesDemo
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 480);
            this.Controls.Add(this.kryptonPanelCard);
            this.Controls.Add(this.kryptonPanelHeader);
            this.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(640, 420);
            this.Name = "Windows11BackdropThemesDemo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Windows 11 Mica and Acrylic";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Windows11BackdropThemesDemo_FormClosed);
            this.Load += new System.EventHandler(this.Windows11BackdropThemesDemo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanelHeader)).EndInit();
            this.kryptonPanelHeader.ResumeLayout(false);
            this.kryptonPanelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmbTheme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanelCard)).EndInit();
            this.kryptonPanelCard.ResumeLayout(false);
            this.kryptonPanelCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Krypton.Toolkit.KryptonManager kryptonManager1;
        private Krypton.Toolkit.KryptonPanel kryptonPanelHeader;
        private Krypton.Toolkit.KryptonLabel klblInstructions;
        private Krypton.Toolkit.KryptonLabel klblTheme;
        private Krypton.Toolkit.KryptonComboBox cmbTheme;
        private Krypton.Toolkit.KryptonLabel klblStatus;
        private Krypton.Toolkit.KryptonPanel kryptonPanelCard;
        private Krypton.Toolkit.KryptonLabel klblCard;
        private Krypton.Toolkit.KryptonButton kbtnSample;
        private Krypton.Toolkit.KryptonCheckBox kchkSample;
        private Krypton.Toolkit.KryptonTextBox ktxtSample;
    }
}
