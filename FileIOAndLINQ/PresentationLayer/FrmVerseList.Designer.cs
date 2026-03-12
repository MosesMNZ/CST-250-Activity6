namespace FileIOAndLINQ.PresentationLayer
{
    partial class FrmVerseList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            mnsFileActions = new MenuStrip();
            tsmFile = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            loadToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            grpAddVerse = new GroupBox();
            button1 = new Button();
            btnExportExcel = new Button();
            lblImportanceError = new Label();
            lblMeaningError = new Label();
            lblTextError = new Label();
            lblVerseError = new Label();
            lblChapterError = new Label();
            lblBookError = new Label();
            nudVerseImportance = new NumericUpDown();
            txtVerseMeaning = new TextBox();
            txtVerseText = new TextBox();
            txtVerseVerse = new TextBox();
            txtVerseChapter = new TextBox();
            cmbVerseBook = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox1 = new GroupBox();
            rdoShowMostValuable = new RadioButton();
            rdoShowLeastValuable = new RadioButton();
            rdoShowAll = new RadioButton();
            trbNumberToShow = new TrackBar();
            dgvVerseDisplay = new DataGridView();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblTotalVerses = new Label();
            mnsFileActions.SuspendLayout();
            grpAddVerse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudVerseImportance).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trbNumberToShow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVerseDisplay).BeginInit();
            SuspendLayout();
            // 
            // mnsFileActions
            // 
            mnsFileActions.ImageScalingSize = new Size(24, 24);
            mnsFileActions.Items.AddRange(new ToolStripItem[] { tsmFile });
            mnsFileActions.Location = new Point(0, 0);
            mnsFileActions.Name = "mnsFileActions";
            mnsFileActions.Size = new Size(1240, 33);
            mnsFileActions.TabIndex = 0;
            mnsFileActions.Text = "menuStrip1";
            // 
            // tsmFile
            // 
            tsmFile.DropDownItems.AddRange(new ToolStripItem[] { saveToolStripMenuItem, loadToolStripMenuItem, exitToolStripMenuItem });
            tsmFile.Name = "tsmFile";
            tsmFile.Size = new Size(54, 29);
            tsmFile.Text = "File";
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(153, 34);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += TsmSaveClickEH;
            // 
            // loadToolStripMenuItem
            // 
            loadToolStripMenuItem.Name = "loadToolStripMenuItem";
            loadToolStripMenuItem.Size = new Size(153, 34);
            loadToolStripMenuItem.Text = "Load";
            loadToolStripMenuItem.Click += TsmLoadClickEH;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(153, 34);
            exitToolStripMenuItem.Text = "Exit";
            // 
            // grpAddVerse
            // 
            grpAddVerse.Controls.Add(button1);
            grpAddVerse.Controls.Add(lblImportanceError);
            grpAddVerse.Controls.Add(lblMeaningError);
            grpAddVerse.Controls.Add(lblTextError);
            grpAddVerse.Controls.Add(lblVerseError);
            grpAddVerse.Controls.Add(lblChapterError);
            grpAddVerse.Controls.Add(lblBookError);
            grpAddVerse.Controls.Add(nudVerseImportance);
            grpAddVerse.Controls.Add(txtVerseMeaning);
            grpAddVerse.Controls.Add(txtVerseText);
            grpAddVerse.Controls.Add(txtVerseVerse);
            grpAddVerse.Controls.Add(txtVerseChapter);
            grpAddVerse.Controls.Add(cmbVerseBook);
            grpAddVerse.Controls.Add(label6);
            grpAddVerse.Controls.Add(label5);
            grpAddVerse.Controls.Add(label4);
            grpAddVerse.Controls.Add(label3);
            grpAddVerse.Controls.Add(label2);
            grpAddVerse.Controls.Add(label1);
            grpAddVerse.Location = new Point(12, 36);
            grpAddVerse.Name = "grpAddVerse";
            grpAddVerse.Size = new Size(484, 538);
            grpAddVerse.TabIndex = 1;
            grpAddVerse.TabStop = false;
            grpAddVerse.Text = "Add A Bible Verse";
            // 
            // button1
            // 
            button1.Location = new Point(357, 498);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 18;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += BtnAddVerseClickEH;
            // 
            // lblImportanceError
            // 
            lblImportanceError.AutoSize = true;
            lblImportanceError.ForeColor = Color.Red;
            lblImportanceError.Location = new Point(157, 498);
            lblImportanceError.Name = "lblImportanceError";
            lblImportanceError.Size = new Size(146, 25);
            lblImportanceError.TabIndex = 17;
            lblImportanceError.Text = "Importance Error";
            // 
            // lblMeaningError
            // 
            lblMeaningError.AutoSize = true;
            lblMeaningError.ForeColor = Color.Red;
            lblMeaningError.Location = new Point(160, 429);
            lblMeaningError.Name = "lblMeaningError";
            lblMeaningError.Size = new Size(124, 25);
            lblMeaningError.TabIndex = 16;
            lblMeaningError.Text = "Meaning Error";
            // 
            // lblTextError
            // 
            lblTextError.AutoSize = true;
            lblTextError.ForeColor = Color.Red;
            lblTextError.Location = new Point(160, 328);
            lblTextError.Name = "lblTextError";
            lblTextError.Size = new Size(85, 25);
            lblTextError.TabIndex = 15;
            lblTextError.Text = "Text Error";
            // 
            // lblVerseError
            // 
            lblVerseError.AutoSize = true;
            lblVerseError.ForeColor = Color.Red;
            lblVerseError.Location = new Point(157, 214);
            lblVerseError.Name = "lblVerseError";
            lblVerseError.Size = new Size(97, 25);
            lblVerseError.TabIndex = 14;
            lblVerseError.Text = "Verse Error";
            // 
            // lblChapterError
            // 
            lblChapterError.AutoSize = true;
            lblChapterError.ForeColor = Color.Red;
            lblChapterError.Location = new Point(157, 144);
            lblChapterError.Name = "lblChapterError";
            lblChapterError.Size = new Size(117, 25);
            lblChapterError.TabIndex = 13;
            lblChapterError.Text = "Chapter Error";
            // 
            // lblBookError
            // 
            lblBookError.AutoSize = true;
            lblBookError.ForeColor = Color.Red;
            lblBookError.Location = new Point(160, 82);
            lblBookError.Name = "lblBookError";
            lblBookError.Size = new Size(96, 25);
            lblBookError.TabIndex = 12;
            lblBookError.Text = "Book Error";
            // 
            // nudVerseImportance
            // 
            nudVerseImportance.Location = new Point(157, 464);
            nudVerseImportance.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudVerseImportance.Name = "nudVerseImportance";
            nudVerseImportance.Size = new Size(180, 31);
            nudVerseImportance.TabIndex = 11;
            nudVerseImportance.ValueChanged += NudVerseImportanceLeaveEH;
            // 
            // txtVerseMeaning
            // 
            txtVerseMeaning.Location = new Point(158, 367);
            txtVerseMeaning.Multiline = true;
            txtVerseMeaning.Name = "txtVerseMeaning";
            txtVerseMeaning.Size = new Size(184, 59);
            txtVerseMeaning.TabIndex = 10;
            txtVerseMeaning.TextChanged += TxtVerseMeaningLeaveEH;
            // 
            // txtVerseText
            // 
            txtVerseText.Location = new Point(158, 259);
            txtVerseText.Multiline = true;
            txtVerseText.Name = "txtVerseText";
            txtVerseText.Size = new Size(184, 66);
            txtVerseText.TabIndex = 9;
            txtVerseText.TextChanged += TxtVerseTextLeaveEH;
            // 
            // txtVerseVerse
            // 
            txtVerseVerse.Location = new Point(158, 180);
            txtVerseVerse.Name = "txtVerseVerse";
            txtVerseVerse.Size = new Size(184, 31);
            txtVerseVerse.TabIndex = 8;
            txtVerseVerse.TextChanged += TxtVerseVerseLeaveEH;
            // 
            // txtVerseChapter
            // 
            txtVerseChapter.Location = new Point(158, 110);
            txtVerseChapter.Name = "txtVerseChapter";
            txtVerseChapter.Size = new Size(184, 31);
            txtVerseChapter.TabIndex = 7;
            txtVerseChapter.TextChanged += TxtVerseChapterLeaveEH;
            // 
            // cmbVerseBook
            // 
            cmbVerseBook.FormattingEnabled = true;
            cmbVerseBook.Location = new Point(160, 43);
            cmbVerseBook.Name = "cmbVerseBook";
            cmbVerseBook.Size = new Size(182, 33);
            cmbVerseBook.TabIndex = 6;
            cmbVerseBook.SelectedIndexChanged += CmbVerseBookLeaveEH;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(19, 460);
            label6.Name = "label6";
            label6.Size = new Size(103, 25);
            label6.TabIndex = 5;
            label6.Text = "Importance";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(19, 370);
            label5.Name = "label5";
            label5.Size = new Size(81, 25);
            label5.TabIndex = 4;
            label5.Text = "Meaning";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 262);
            label4.Name = "label4";
            label4.Size = new Size(42, 25);
            label4.TabIndex = 3;
            label4.Text = "Test";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(19, 180);
            label3.Name = "label3";
            label3.Size = new Size(54, 25);
            label3.TabIndex = 2;
            label3.Text = "Verse";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(19, 113);
            label2.Name = "label2";
            label2.Size = new Size(74, 25);
            label2.TabIndex = 1;
            label2.Text = "Chapter";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 51);
            label1.Name = "label1";
            label1.Size = new Size(53, 25);
            label1.TabIndex = 0;
            label1.Text = "Book";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoShowMostValuable);
            groupBox1.Controls.Add(rdoShowLeastValuable);
            groupBox1.Controls.Add(rdoShowAll);
            groupBox1.Location = new Point(502, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(300, 262);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filter And Sort";
            // 
            // rdoShowMostValuable
            // 
            rdoShowMostValuable.AutoSize = true;
            rdoShowMostValuable.Location = new Point(23, 189);
            rdoShowMostValuable.Name = "rdoShowMostValuable";
            rdoShowMostValuable.Size = new Size(212, 29);
            rdoShowMostValuable.TabIndex = 2;
            rdoShowMostValuable.TabStop = true;
            rdoShowMostValuable.Text = "Show Most Important";
            rdoShowMostValuable.UseVisualStyleBackColor = true;
            rdoShowMostValuable.CheckedChanged += RdoShowMostImportantCheckedChangedEH;
            // 
            // rdoShowLeastValuable
            // 
            rdoShowLeastValuable.AutoSize = true;
            rdoShowLeastValuable.Location = new Point(23, 128);
            rdoShowLeastValuable.Name = "rdoShowLeastValuable";
            rdoShowLeastValuable.Size = new Size(211, 29);
            rdoShowLeastValuable.TabIndex = 1;
            rdoShowLeastValuable.TabStop = true;
            rdoShowLeastValuable.Text = "Show Least Important";
            rdoShowLeastValuable.UseVisualStyleBackColor = true;
            rdoShowLeastValuable.CheckedChanged += RdoShowLeastImportantCheckChangedEH;
            // 
            // rdoShowAll
            // 
            rdoShowAll.AutoSize = true;
            rdoShowAll.Location = new Point(23, 68);
            rdoShowAll.Name = "rdoShowAll";
            rdoShowAll.Size = new Size(106, 29);
            rdoShowAll.TabIndex = 0;
            rdoShowAll.TabStop = true;
            rdoShowAll.Text = "Show All";
            rdoShowAll.UseVisualStyleBackColor = true;
            rdoShowAll.CheckedChanged += RdoShowAllCheckedChangedEH;
            // 
            // trbNumberToShow
            // 
            trbNumberToShow.Location = new Point(502, 307);
            trbNumberToShow.Name = "trbNumberToShow";
            trbNumberToShow.Size = new Size(300, 69);
            trbNumberToShow.TabIndex = 3;
            trbNumberToShow.Scroll += TrbNumberToShowScrollEH;
            // 
            // dgvVerseDisplay
            // 
            dgvVerseDisplay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVerseDisplay.Location = new Point(806, 47);
            dgvVerseDisplay.Name = "dgvVerseDisplay";
            dgvVerseDisplay.RowHeadersWidth = 62;
            dgvVerseDisplay.Size = new Size(400, 519);
            dgvVerseDisplay.TabIndex = 4;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(502, 382);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(67, 25);
            lblSearch.TabIndex = 5;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(575, 382);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(225, 31);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += TxtSearchTextChangedEH;
            // 
            // lblTotalVerses
            // 
            lblTotalVerses.AutoSize = true;
            lblTotalVerses.Location = new Point(502, 422);
            lblTotalVerses.Name = "lblTotalVerses";
            lblTotalVerses.Size = new Size(120, 25);
            lblTotalVerses.TabIndex = 7;
            lblTotalVerses.Text = "Total Verses: 0";
            // 
            // btnExportExcel
            // 
            btnExportExcel.Location = new Point(502, 460);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(300, 40);
            btnExportExcel.TabIndex = 8;
            btnExportExcel.Text = "Export to Excel";
            btnExportExcel.Click += BtnExportExcelClickEH;
            // 
            // FrmVerseList
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 578);
            Controls.Add(btnExportExcel);
            Controls.Add(lblTotalVerses);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(dgvVerseDisplay);
            Controls.Add(trbNumberToShow);
            Controls.Add(groupBox1);
            Controls.Add(grpAddVerse);
            Controls.Add(mnsFileActions);
            MainMenuStrip = mnsFileActions;
            Name = "FrmVerseList";
            Text = "Bible Verses";
            mnsFileActions.ResumeLayout(false);
            mnsFileActions.PerformLayout();
            grpAddVerse.ResumeLayout(false);
            grpAddVerse.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudVerseImportance).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trbNumberToShow).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVerseDisplay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mnsFileActions;
        private ToolStripMenuItem tsmFile;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem loadToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private GroupBox grpAddVerse;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtVerseVerse;
        private TextBox txtVerseChapter;
        private ComboBox cmbVerseBook;
        private TextBox txtVerseMeaning;
        private TextBox txtVerseText;
        private NumericUpDown nudVerseImportance;
        private Label lblImportanceError;
        private Label lblMeaningError;
        private Label lblTextError;
        private Label lblVerseError;
        private Label lblChapterError;
        private Label lblBookError;
        private Button button1;
        private GroupBox groupBox1;
        private RadioButton rdoShowMostValuable;
        private RadioButton rdoShowLeastValuable;
        private RadioButton rdoShowAll;
        private TrackBar trbNumberToShow;
        private DataGridView dgvVerseDisplay;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblTotalVerses;
        private Button btnExportExcel;
    }
}