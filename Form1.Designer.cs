namespace AnomaliAvcisi
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Timer uiTimer;
        private Panel pnlGameArea;
        private Label lblSanity;
        private Label lblTime;
        private Label lblLevel;
        private Label lblScore;
        private Label lblStatus;
        private ProgressBar pbSanity;
        private Button btnStart;
        private Button btnHint;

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
            this.components = new System.ComponentModel.Container();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.uiTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlGameArea = new Panel();
            this.lblSanity = new Label();
            this.lblTime = new Label();
            this.lblLevel = new Label();
            this.lblScore = new Label();
            this.lblStatus = new Label();
            this.pbSanity = new ProgressBar();
            this.btnStart = new Button();
            this.btnHint = new Button();

            this.SuspendLayout();

            // Game Area
            this.pnlGameArea.BackColor = Color.Black;
            this.pnlGameArea.Dock = DockStyle.Fill;
            this.pnlGameArea.Location = new Point(0, 0);
            this.pnlGameArea.Name = "pnlGameArea";
            this.pnlGameArea.Size = new Size(1200, 800);
            this.pnlGameArea.TabIndex = 0;
            this.pnlGameArea.Paint += new PaintEventHandler(this.pnlGameArea_Paint);
            this.pnlGameArea.MouseDown += new MouseEventHandler(this.pnlGameArea_MouseDown);
            this.pnlGameArea.MouseMove += new MouseEventHandler(this.pnlGameArea_MouseMove);

            // UI Elements
            Panel pnlSidebar = new Panel();
            pnlSidebar.BackColor = Color.FromArgb(20, 20, 20);
            pnlSidebar.Dock = DockStyle.Right;
            pnlSidebar.Width = 300; // Increased width
            pnlSidebar.Padding = new Padding(15);

            lblLevel.ForeColor = Color.White;
            lblLevel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblLevel.Text = "SEVİYE: 1";
            lblLevel.Dock = DockStyle.Top;
            lblLevel.Height = 40;

            lblScore.ForeColor = Color.Gold;
            lblScore.Font = new Font("Segoe UI", 14);
            lblScore.Text = "PUAN: 0";
            lblScore.Dock = DockStyle.Top;
            lblScore.Height = 40;

            lblSanity.ForeColor = Color.LightCoral;
            lblSanity.Font = new Font("Segoe UI", 12);
            lblSanity.Text = "AKIL SAĞLIĞI: %100";
            lblSanity.Dock = DockStyle.Top;
            lblSanity.Height = 30;

            pbSanity.Dock = DockStyle.Top;
            pbSanity.Value = 100;
            pbSanity.Height = 20;

            lblTime.ForeColor = Color.LightBlue;
            lblTime.Font = new Font("Consolas", 20, FontStyle.Bold); // Reduced from 24
            lblTime.Text = "00:00 AM";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            lblTime.Dock = DockStyle.Top;
            lblTime.Height = 60;

            lblStatus.ForeColor = Color.Yellow;
            lblStatus.Font = new Font("Segoe UI", 11, FontStyle.Italic);
            lblStatus.Text = "HOŞ GELDİNİZ";
            lblStatus.Dock = DockStyle.Bottom;
            lblStatus.Height = 100;
            lblStatus.TextAlign = ContentAlignment.TopCenter;

            btnStart.BackColor = Color.DarkSlateBlue;
            btnStart.ForeColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.Text = "NÖBETE BAŞLA";
            btnStart.Dock = DockStyle.Bottom;
            btnStart.Height = 50;
            btnStart.Click += (s, e) => this.StartGame();

            btnHint.BackColor = Color.DarkOliveGreen;
            btnHint.ForeColor = Color.White;
            btnHint.FlatStyle = FlatStyle.Flat;
            btnHint.Text = "İPUCU KULLAN (-200)";
            btnHint.Dock = DockStyle.Bottom;
            btnHint.Height = 50;
            btnHint.Enabled = false;
            btnHint.Click += (s, e) => this.UseHint();

            pnlSidebar.Controls.Add(lblStatus);
            pnlSidebar.Controls.Add(btnHint);
            pnlSidebar.Controls.Add(btnStart);
            pnlSidebar.Controls.Add(lblTime);
            pnlSidebar.Controls.Add(pbSanity);
            pnlSidebar.Controls.Add(lblSanity);
            pnlSidebar.Controls.Add(lblScore);
            pnlSidebar.Controls.Add(lblLevel);

            this.Controls.Add(this.pnlGameArea);
            this.Controls.Add(pnlSidebar);

            this.Text = "Gece Nöbeti: Lanetli Miras";
            this.Size = new Size(1450, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;

            this.ResumeLayout(false);
        }
    }
}
