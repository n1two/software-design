namespace lab7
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
            lblTitle        = new Label();
            panelOps        = new Panel();
            lblBookID       = new Label();
            txtBookID       = new TextBox();
            lblBookTitle    = new Label();
            txtBookTitle    = new TextBox();
            lblAuthorName   = new Label();
            txtAuthorName   = new TextBox();
            btnAddBook      = new Button();
            btnUpdateBook   = new Button();
            btnDeleteBook   = new Button();
            btnClear        = new Button();
            panelMain       = new Panel();
            lblSearch       = new Label();
            txtSearch       = new TextBox();
            btnSearch       = new Button();
            btnFetchBooks   = new Button();
            listBoxBooks    = new ListBox();
            prgSearch       = new ProgressBar();
            lblImportSep    = new Label();
            txtImportPath   = new TextBox();
            btnBrowse       = new Button();
            btnImport       = new Button();
            lblImportStatus = new Label();
            listBoxImport   = new ListBox();

            panelOps.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();

            // ── Form ─────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode       = AutoScaleMode.Font;
            BackColor           = Color.FromArgb(25, 8, 8);
            ClientSize          = new Size(1060, 720);
            Font                = new Font("Segoe UI", 11F);
            FormBorderStyle     = FormBorderStyle.FixedSingle;
            MaximizeBox         = false;
            StartPosition       = FormStartPosition.CenterScreen;
            Text                = "Lab 7 - Bookstore System (Advanced Async)";
            Name                = "Form1";

            // ── lblTitle ─────────────────────────────────────────
            lblTitle.Text      = "Bookstore Management System";
            lblTitle.Font      = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(255, 80, 80);
            lblTitle.AutoSize  = true;
            lblTitle.Location  = new Point(14, 10);

            // ── panelOps (Left) — identical to lab5/6 ────────────
            panelOps.Location  = new Point(10, 52);
            panelOps.Size      = new Size(310, 660);
            panelOps.BackColor = Color.FromArgb(45, 12, 12);

            lblBookID.Text      = "Book ID";
            lblBookID.ForeColor = Color.FromArgb(255, 160, 160);
            lblBookID.Font      = new Font("Segoe UI", 11F);
            lblBookID.AutoSize  = true;
            lblBookID.Location  = new Point(16, 14);

            txtBookID.Location    = new Point(16, 38);
            txtBookID.Size        = new Size(278, 32);
            txtBookID.BackColor   = Color.FromArgb(60, 18, 18);
            txtBookID.ForeColor   = Color.FromArgb(220, 180, 180);
            txtBookID.BorderStyle = BorderStyle.FixedSingle;
            txtBookID.ReadOnly    = true;
            txtBookID.Font        = new Font("Segoe UI", 11F);
            txtBookID.Name        = "txtBookID";

            lblBookTitle.Text      = "Book Title";
            lblBookTitle.ForeColor = Color.FromArgb(255, 160, 160);
            lblBookTitle.Font      = new Font("Segoe UI", 11F);
            lblBookTitle.AutoSize  = true;
            lblBookTitle.Location  = new Point(16, 84);

            txtBookTitle.Location    = new Point(16, 108);
            txtBookTitle.Size        = new Size(278, 32);
            txtBookTitle.BackColor   = Color.FromArgb(70, 20, 20);
            txtBookTitle.ForeColor   = Color.White;
            txtBookTitle.BorderStyle = BorderStyle.FixedSingle;
            txtBookTitle.Font        = new Font("Segoe UI", 11F);
            txtBookTitle.Name        = "txtBookTitle";

            lblAuthorName.Text      = "Author Name";
            lblAuthorName.ForeColor = Color.FromArgb(255, 160, 160);
            lblAuthorName.Font      = new Font("Segoe UI", 11F);
            lblAuthorName.AutoSize  = true;
            lblAuthorName.Location  = new Point(16, 154);

            txtAuthorName.Location    = new Point(16, 178);
            txtAuthorName.Size        = new Size(278, 32);
            txtAuthorName.BackColor   = Color.FromArgb(70, 20, 20);
            txtAuthorName.ForeColor   = Color.White;
            txtAuthorName.BorderStyle = BorderStyle.FixedSingle;
            txtAuthorName.Font        = new Font("Segoe UI", 11F);
            txtAuthorName.Name        = "txtAuthorName";

            btnAddBook.Text      = "ADD BOOK";
            btnAddBook.Location  = new Point(16, 230);
            btnAddBook.Size      = new Size(278, 82);
            btnAddBook.BackColor = Color.FromArgb(180, 30, 30);
            btnAddBook.ForeColor = Color.White;
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.FlatAppearance.BorderSize = 0;
            btnAddBook.Font      = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnAddBook.Name      = "btnAddBook";
            btnAddBook.Click    += btnAddBook_Click;

            btnUpdateBook.Text      = "UPDATE";
            btnUpdateBook.Location  = new Point(16, 316);
            btnUpdateBook.Size      = new Size(278, 82);
            btnUpdateBook.BackColor = Color.FromArgb(150, 20, 60);
            btnUpdateBook.ForeColor = Color.White;
            btnUpdateBook.FlatStyle = FlatStyle.Flat;
            btnUpdateBook.FlatAppearance.BorderSize = 0;
            btnUpdateBook.Font      = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnUpdateBook.Name      = "btnUpdateBook";
            btnUpdateBook.Click    += btnUpdateBook_Click;

            btnDeleteBook.Text      = "DELETE";
            btnDeleteBook.Location  = new Point(16, 402);
            btnDeleteBook.Size      = new Size(278, 82);
            btnDeleteBook.BackColor = Color.FromArgb(200, 20, 20);
            btnDeleteBook.ForeColor = Color.White;
            btnDeleteBook.FlatStyle = FlatStyle.Flat;
            btnDeleteBook.FlatAppearance.BorderSize = 0;
            btnDeleteBook.Font      = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDeleteBook.Name      = "btnDeleteBook";
            btnDeleteBook.Click    += btnDeleteBook_Click;

            btnClear.Text      = "CLEAR FIELDS";
            btnClear.Location  = new Point(16, 488);
            btnClear.Size      = new Size(278, 82);
            btnClear.BackColor = Color.FromArgb(80, 20, 20);
            btnClear.ForeColor = Color.FromArgb(255, 200, 200);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.Font      = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnClear.Name      = "btnClear";
            btnClear.Click    += btnClear_Click;

            panelOps.Controls.AddRange(new Control[]
            {
                lblBookID, txtBookID, lblBookTitle, txtBookTitle,
                lblAuthorName, txtAuthorName,
                btnAddBook, btnUpdateBook, btnDeleteBook, btnClear
            });

            // ── panelMain (Right) ─────────────────────────────────
            panelMain.Location  = new Point(328, 52);
            panelMain.Size      = new Size(722, 660);
            panelMain.BackColor = Color.FromArgb(45, 12, 12);

            lblSearch.Text      = "Search by Title:";
            lblSearch.ForeColor = Color.FromArgb(255, 160, 160);
            lblSearch.Font      = new Font("Segoe UI", 11F);
            lblSearch.AutoSize  = true;
            lblSearch.Location  = new Point(6, 14);

            txtSearch.Location    = new Point(160, 9);
            txtSearch.Size        = new Size(312, 32);
            txtSearch.BackColor   = Color.FromArgb(70, 20, 20);
            txtSearch.ForeColor   = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font        = new Font("Segoe UI", 11F);
            txtSearch.Name        = "txtSearch";

            btnSearch.Text      = "SEARCH";
            btnSearch.Location  = new Point(480, 9);
            btnSearch.Size      = new Size(116, 34);
            btnSearch.BackColor = Color.FromArgb(160, 30, 30);
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.Name      = "btnSearch";
            btnSearch.Click    += btnSearch_Click;

            btnFetchBooks.Text      = "REFRESH";
            btnFetchBooks.Location  = new Point(600, 9);
            btnFetchBooks.Size      = new Size(116, 34);
            btnFetchBooks.BackColor = Color.FromArgb(100, 25, 25);
            btnFetchBooks.ForeColor = Color.FromArgb(255, 200, 200);
            btnFetchBooks.FlatStyle = FlatStyle.Flat;
            btnFetchBooks.FlatAppearance.BorderSize = 0;
            btnFetchBooks.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFetchBooks.Name      = "btnFetchBooks";
            btnFetchBooks.Click    += btnFetchBooks_Click;

            listBoxBooks.Location    = new Point(4, 52);
            listBoxBooks.Size        = new Size(714, 270);
            listBoxBooks.BackColor   = Color.FromArgb(35, 8, 8);
            listBoxBooks.ForeColor   = Color.FromArgb(255, 200, 200);
            listBoxBooks.BorderStyle = BorderStyle.None;
            listBoxBooks.Font        = new Font("Consolas", 11F);
            listBoxBooks.Name        = "listBoxBooks";
            listBoxBooks.SelectedIndexChanged += listBoxBooks_SelectedIndexChanged;

            prgSearch.Location  = new Point(4, 326);
            prgSearch.Size      = new Size(714, 10);
            prgSearch.Minimum   = 0;
            prgSearch.Maximum   = 100;
            prgSearch.Value     = 0;
            prgSearch.BackColor = Color.FromArgb(60, 15, 15);
            prgSearch.ForeColor = Color.FromArgb(220, 50, 50);
            prgSearch.Name      = "prgSearch";

            // ── Import Section ────────────────────────────────────
            lblImportSep.Text      = "Import Books from File";
            lblImportSep.ForeColor = Color.FromArgb(255, 130, 130);
            lblImportSep.Font      = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblImportSep.AutoSize  = true;
            lblImportSep.Location  = new Point(4, 346);

            txtImportPath.Location    = new Point(4, 376);
            txtImportPath.Size        = new Size(520, 32);
            txtImportPath.BackColor   = Color.FromArgb(60, 18, 18);
            txtImportPath.ForeColor   = Color.FromArgb(220, 180, 180);
            txtImportPath.BorderStyle = BorderStyle.FixedSingle;
            txtImportPath.ReadOnly    = true;
            txtImportPath.Font        = new Font("Segoe UI", 10F);
            txtImportPath.Name        = "txtImportPath";

            btnBrowse.Text      = "Browse";
            btnBrowse.Location  = new Point(530, 376);
            btnBrowse.Size      = new Size(92, 34);
            btnBrowse.BackColor = Color.FromArgb(120, 30, 30);
            btnBrowse.ForeColor = Color.FromArgb(255, 200, 200);
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBrowse.Name      = "btnBrowse";
            btnBrowse.Click    += btnBrowse_Click;

            btnImport.Text      = "Import Books";
            btnImport.Location  = new Point(4, 418);
            btnImport.Size      = new Size(200, 44);
            btnImport.BackColor = Color.FromArgb(180, 30, 30);
            btnImport.ForeColor = Color.White;
            btnImport.FlatStyle = FlatStyle.Flat;
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Font      = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnImport.Name      = "btnImport";
            btnImport.Click    += btnImport_Click;

            lblImportStatus.Text      = "";
            lblImportStatus.ForeColor = Color.FromArgb(255, 160, 160);
            lblImportStatus.AutoSize  = false;
            lblImportStatus.Size      = new Size(510, 24);
            lblImportStatus.Font      = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblImportStatus.Location  = new Point(210, 426);
            lblImportStatus.Name      = "lblImportStatus";

            listBoxImport.Location    = new Point(4, 472);
            listBoxImport.Size        = new Size(714, 182);
            listBoxImport.BackColor   = Color.FromArgb(35, 8, 8);
            listBoxImport.ForeColor   = Color.FromArgb(255, 180, 180);
            listBoxImport.BorderStyle = BorderStyle.None;
            listBoxImport.Font        = new Font("Consolas", 10F);
            listBoxImport.Name        = "listBoxImport";

            panelMain.Controls.AddRange(new Control[]
            {
                lblSearch, txtSearch, btnSearch, btnFetchBooks,
                listBoxBooks, prgSearch,
                lblImportSep, txtImportPath, btnBrowse, btnImport,
                lblImportStatus, listBoxImport
            });

            Controls.AddRange(new Control[] { lblTitle, panelOps, panelMain });

            panelOps.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label       lblTitle;
        private Panel       panelOps;
        private Label       lblBookID;
        private TextBox     txtBookID;
        private Label       lblBookTitle;
        private TextBox     txtBookTitle;
        private Label       lblAuthorName;
        private TextBox     txtAuthorName;
        private Button      btnAddBook;
        private Button      btnUpdateBook;
        private Button      btnDeleteBook;
        private Button      btnClear;
        private Panel       panelMain;
        private Label       lblSearch;
        private TextBox     txtSearch;
        private Button      btnSearch;
        private Button      btnFetchBooks;
        private ListBox     listBoxBooks;
        private ProgressBar prgSearch;
        private Label       lblImportSep;
        private TextBox     txtImportPath;
        private Button      btnBrowse;
        private Button      btnImport;
        private Label       lblImportStatus;
        private ListBox     listBoxImport;
    }
}
