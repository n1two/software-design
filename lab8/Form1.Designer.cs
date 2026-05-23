namespace lab8
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            panelOps = new Panel();
            lblISBN = new Label();
            txtISBN = new TextBox();
            btnFetchBook = new Button();
            lblDetails = new Label();
            txtBookDetails = new TextBox();
            panelMain = new Panel();
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            btnSearchAuthor = new Button();
            listBoxBooks = new ListBox();
            btnPrevPage = new Button();
            lblPageInfo = new Label();
            btnNextPage = new Button();

            panelOps.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();

            // ── Form ─────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 8, 8);
            ClientSize = new Size(1060, 720);
            Font = new Font("Segoe UI", 11F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lab 8 - API Integration";
            Name = "Form1";

            // ── panelOps (Left) ──────────────────────────────────
            panelOps.Location = new Point(10, 52);
            panelOps.Size = new Size(310, 660);
            panelOps.BackColor = Color.FromArgb(45, 12, 12);

            lblISBN.Text = "Search by ISBN";
            lblISBN.ForeColor = Color.FromArgb(255, 160, 160);
            lblISBN.Font = new Font("Segoe UI", 11F);
            lblISBN.AutoSize = true;
            lblISBN.Location = new Point(16, 14);

            txtISBN.Location = new Point(16, 38);
            txtISBN.Size = new Size(278, 32);
            txtISBN.BackColor = Color.FromArgb(70, 20, 20);
            txtISBN.ForeColor = Color.White;
            txtISBN.BorderStyle = BorderStyle.FixedSingle;
            txtISBN.Font = new Font("Segoe UI", 11F);
            txtISBN.Name = "txtISBN";

            btnFetchBook.Text = "FETCH DETAILS";
            btnFetchBook.Location = new Point(16, 80);
            btnFetchBook.Size = new Size(278, 50);
            btnFetchBook.BackColor = Color.FromArgb(180, 30, 30);
            btnFetchBook.ForeColor = Color.White;
            btnFetchBook.FlatStyle = FlatStyle.Flat;
            btnFetchBook.FlatAppearance.BorderSize = 0;
            btnFetchBook.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnFetchBook.Name = "btnFetchBook";
            btnFetchBook.Click += btnFetchBook_Click;

            lblDetails.Text = "Book Details:";
            lblDetails.ForeColor = Color.FromArgb(255, 160, 160);
            lblDetails.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetails.AutoSize = true;
            lblDetails.Location = new Point(16, 145);

            txtBookDetails.Location = new Point(16, 170);
            txtBookDetails.Size = new Size(278, 474);
            txtBookDetails.BackColor = Color.FromArgb(60, 18, 18);
            txtBookDetails.ForeColor = Color.FromArgb(255, 200, 200);
            txtBookDetails.BorderStyle = BorderStyle.FixedSingle;
            txtBookDetails.Font = new Font("Consolas", 10F);
            txtBookDetails.Multiline = true;
            txtBookDetails.ScrollBars = ScrollBars.Vertical;
            txtBookDetails.ReadOnly = true;
            txtBookDetails.Name = "txtBookDetails";

            panelOps.Controls.AddRange(new Control[]
            {
                lblISBN, txtISBN, btnFetchBook, lblDetails, txtBookDetails
            });

            // ── panelMain (Right) ────────────────────────────────
            panelMain.Location = new Point(328, 52);
            panelMain.Size = new Size(722, 660);
            panelMain.BackColor = Color.FromArgb(45, 12, 12);

            lblAuthor.Text = "Search by Author:";
            lblAuthor.ForeColor = Color.FromArgb(255, 160, 160);
            lblAuthor.Font = new Font("Segoe UI", 11F);
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(14, 14);

            txtAuthor.Location = new Point(160, 11);
            txtAuthor.Size = new Size(346, 32);
            txtAuthor.BackColor = Color.FromArgb(70, 20, 20);
            txtAuthor.ForeColor = Color.White;
            txtAuthor.BorderStyle = BorderStyle.FixedSingle;
            txtAuthor.Font = new Font("Segoe UI", 11F);
            txtAuthor.Name = "txtAuthor";

            btnSearchAuthor.Text = "SEARCH";
            btnSearchAuthor.Location = new Point(526, 10);
            btnSearchAuthor.Size = new Size(180, 34);
            btnSearchAuthor.BackColor = Color.FromArgb(160, 30, 30);
            btnSearchAuthor.ForeColor = Color.White;
            btnSearchAuthor.FlatStyle = FlatStyle.Flat;
            btnSearchAuthor.FlatAppearance.BorderSize = 0;
            btnSearchAuthor.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearchAuthor.Name = "btnSearchAuthor";
            btnSearchAuthor.Click += btnSearchAuthor_Click;

            listBoxBooks.Location = new Point(14, 60);
            listBoxBooks.Size = new Size(692, 530);
            listBoxBooks.BackColor = Color.FromArgb(35, 8, 8);
            listBoxBooks.ForeColor = Color.FromArgb(255, 200, 200);
            listBoxBooks.BorderStyle = BorderStyle.None;
            listBoxBooks.Font = new Font("Consolas", 11F);
            listBoxBooks.Name = "listBoxBooks";

            // Pagination
            btnPrevPage.Text = "◄ PREV";
            btnPrevPage.Location = new Point(14, 606);
            btnPrevPage.Size = new Size(100, 38);
            btnPrevPage.BackColor = Color.FromArgb(80, 20, 20);
            btnPrevPage.ForeColor = Color.White;
            btnPrevPage.FlatStyle = FlatStyle.Flat;
            btnPrevPage.FlatAppearance.BorderSize = 0;
            btnPrevPage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Click += btnPrevPage_Click;
            btnPrevPage.Enabled = false;

            lblPageInfo.Text = "Page 1";
            lblPageInfo.ForeColor = Color.FromArgb(255, 160, 160);
            lblPageInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPageInfo.AutoSize = false;
            lblPageInfo.Size = new Size(472, 38);
            lblPageInfo.TextAlign = ContentAlignment.MiddleCenter;
            lblPageInfo.Location = new Point(124, 606);
            lblPageInfo.Name = "lblPageInfo";

            btnNextPage.Text = "NEXT ►";
            btnNextPage.Location = new Point(606, 606);
            btnNextPage.Size = new Size(100, 38);
            btnNextPage.BackColor = Color.FromArgb(80, 20, 20);
            btnNextPage.ForeColor = Color.White;
            btnNextPage.FlatStyle = FlatStyle.Flat;
            btnNextPage.FlatAppearance.BorderSize = 0;
            btnNextPage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Click += btnNextPage_Click;
            btnNextPage.Enabled = false;

            panelMain.Controls.AddRange(new Control[]
            {
                lblAuthor, txtAuthor, btnSearchAuthor,
                listBoxBooks,
                btnPrevPage, lblPageInfo, btnNextPage
            });

            Controls.AddRange(new Control[] { panelOps, panelMain });

            panelOps.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Panel panelOps;
        private Label lblISBN;
        private TextBox txtISBN;
        private Button btnFetchBook;
        private Label lblDetails;
        private TextBox txtBookDetails;

        private Panel panelMain;
        private Label lblAuthor;
        private TextBox txtAuthor;
        private Button btnSearchAuthor;
        private ListBox listBoxBooks;
        
        private Button btnPrevPage;
        private Label lblPageInfo;
        private Button btnNextPage;
    }
}
