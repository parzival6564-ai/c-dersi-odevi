// [DOSYA: AboutForm.Designer.cs] [KATMAN: Forms (Arayüz)]
// [AÇIKLAMA: Hakkında penceresinin Designer kodu - uygulama adı, sürüm, ders/ekip bilgisi ve teknoloji listesi]

#nullable disable

namespace TeknikServisOtomasyonu.Forms
{
    // [BÖLÜM: Forms > AboutForm (Designer kısmı)]
    // [AMAÇ: AboutForm sınıfının Visual Studio Designer tarafından yönetilen partial yarısı]
    // [İÇERİK: Kontrol alanları, Dispose ve InitializeComponent; olay/iş mantığı AboutForm.cs dosyasındadır]
    partial class AboutForm
    {
        // [BÖLÜM: Designer > Bileşen kabı]
        private System.ComponentModel.IContainer components = null;

        // [BÖLÜM: Designer > Dispose]
        // [AMAÇ: Form kapanırken bileşenleri serbest bırakır]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        // [BÖLÜM: Designer > InitializeComponent]
        // [AMAÇ: Formdaki tüm kontrolleri oluşturur, konum/boyut/stil ve olay bağlantılarını ayarlar]
        // [İÇERİK: Kurucuda (constructor) ilk iş çağrılır; Designer yeniden ürettiğinde bu bölgenin içi değişebilir]
        private void InitializeComponent()
        {
            // [BÖLÜM: Designer > Kontrol nesnelerinin oluşturulması ve SuspendLayout]
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblCourse = new System.Windows.Forms.Label();
            this.lblTeam = new System.Windows.Forms.Label();
            this.grpTech = new System.Windows.Forms.GroupBox();
            this.lblTech = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.grpTech.SuspendLayout();
            this.SuspendLayout();
            //
            // [BÖLÜM: Designer > Üst lacivert bant (logo, ad, sürüm)]
            //
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(30, 42, 58);
            this.pnlTop.Controls.Add(this.lblVersion);
            this.pnlTop.Controls.Add(this.lblAppName);
            this.pnlTop.Controls.Add(this.lblLogo);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(460, 104);
            this.pnlTop.TabIndex = 0;
            //
            // lblLogo
            //
            this.lblLogo.BackColor = System.Drawing.Color.FromArgb(45, 127, 249);
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(24, 24);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(56, 56);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "TF";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblAppName
            //
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(94, 24);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(226, 30);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Text = "TechFix Service Desk";
            //
            // lblVersion
            //
            this.lblVersion.AutoSize = true;
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblVersion.Location = new System.Drawing.Point(96, 58);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(88, 17);
            this.lblVersion.TabIndex = 2;
            this.lblVersion.Text = "Version 1.0.0";
            //
            // [BÖLÜM: Designer > Açıklama, ders ve ekip bilgisi]
            //
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblDescription.Location = new System.Drawing.Point(24, 120);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(412, 40);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "Technical Service and Fault Tracking Automation\r\n(Teknik Servis ve Arıza Takip Otomasyonu)";
            //
            // lblCourse
            //
            this.lblCourse.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCourse.Location = new System.Drawing.Point(24, 168);
            this.lblCourse.Name = "lblCourse";
            this.lblCourse.Size = new System.Drawing.Size(412, 22);
            this.lblCourse.TabIndex = 2;
            this.lblCourse.Text = "Visual Programming – Graduation Project";
            //
            // lblTeam
            //
            this.lblTeam.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTeam.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblTeam.Location = new System.Drawing.Point(24, 192);
            this.lblTeam.Name = "lblTeam";
            this.lblTeam.Size = new System.Drawing.Size(412, 22);
            this.lblTeam.TabIndex = 3;
            this.lblTeam.Text = "Team: [Student Name] – [Student Number]";
            //
            // [BÖLÜM: Designer > Teknoloji listesi grubu]
            //
            this.grpTech.Controls.Add(this.lblTech);
            this.grpTech.Location = new System.Drawing.Point(24, 224);
            this.grpTech.Name = "grpTech";
            this.grpTech.Size = new System.Drawing.Size(412, 92);
            this.grpTech.TabIndex = 4;
            this.grpTech.TabStop = false;
            this.grpTech.Text = "Technology Stack";
            //
            // lblTech
            //
            this.lblTech.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblTech.Location = new System.Drawing.Point(14, 26);
            this.lblTech.Name = "lblTech";
            this.lblTech.Size = new System.Drawing.Size(384, 56);
            this.lblTech.TabIndex = 0;
            this.lblTech.Text = "C# · .NET 8 · Windows Forms (3-layer architecture)\r\nSQLite with ADO.NET · QuestPDF · ClosedXML · ScottPlot";
            //
            // btnClose
            //
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnClose.Location = new System.Drawing.Point(336, 330);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 36);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            //
            // [BÖLÜM: Designer > Form ayarları]
            //
            this.AcceptButton = this.btnClose;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(460, 382);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpTech);
            this.Controls.Add(this.lblTeam);
            this.Controls.Add(this.lblCourse);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "About";
            this.Load += new System.EventHandler(this.AboutForm_Load);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpTech.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        // [BÖLÜM: Designer > Kontrol alanları]
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblCourse;
        private System.Windows.Forms.Label lblTeam;
        private System.Windows.Forms.GroupBox grpTech;
        private System.Windows.Forms.Label lblTech;
        private System.Windows.Forms.Button btnClose;
    }
}
