namespace NoteTaker;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    // UI Controls
    private TextBox txtNotes;
    private Button btnSave;
    private Button btnClear;
    private Button btnAbout;
    private Label lblTitle;
    private Label lblStatus;
    private Label lblWordCount;
    private Panel panelHeader;
    private Panel panelFooter;
    private Panel panelButtons;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        
        // Form settings
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(600, 450);
        Text = "Example Desktop - Note Taker";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(500, 350);
        BackColor = Color.FromArgb(245, 245, 250);

        // Header Panel
        panelHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 60,
            BackColor = Color.FromArgb(63, 81, 181),
            Padding = new Padding(15, 0, 15, 0)
        };

        // Title Label
        lblTitle = new Label
        {
            Text = "📝 Note Taker",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = false,
            Size = new Size(300, 40),
            Location = new Point(15, 10),
            TextAlign = ContentAlignment.MiddleLeft
        };
        panelHeader.Controls.Add(lblTitle);

        // Button Panel
        panelButtons = new Panel
        {
            Dock = DockStyle.Right,
            Width = 280,
            BackColor = Color.Transparent
        };

        // Save Button
        btnSave = new Button
        {
            Text = "💾 Save",
            Size = new Size(80, 35),
            Location = new Point(10, 12),
            BackColor = Color.FromArgb(76, 175, 80),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += btnSave_Click;

        // Clear Button
        btnClear = new Button
        {
            Text = "🗑️ Clear",
            Size = new Size(80, 35),
            Location = new Point(100, 12),
            BackColor = Color.FromArgb(244, 67, 54),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.Click += btnClear_Click;

        // About Button
        btnAbout = new Button
        {
            Text = "ℹ️ About",
            Size = new Size(80, 35),
            Location = new Point(190, 12),
            BackColor = Color.FromArgb(33, 150, 243),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnAbout.FlatAppearance.BorderSize = 0;
        btnAbout.Click += btnAbout_Click;

        panelButtons.Controls.AddRange(new Control[] { btnSave, btnClear, btnAbout });
        panelHeader.Controls.Add(panelButtons);

        // Footer Panel
        panelFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 30,
            BackColor = Color.FromArgb(238, 238, 238),
            Padding = new Padding(10, 0, 10, 0)
        };

        // Status Label
        lblStatus = new Label
        {
            Text = "Ready",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(97, 97, 97),
            AutoSize = false,
            Dock = DockStyle.Left,
            Width = 350,
            TextAlign = ContentAlignment.MiddleLeft
        };

        // Word Count Label
        lblWordCount = new Label
        {
            Text = "Words: 0 | Characters: 0",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(97, 97, 97),
            AutoSize = false,
            Dock = DockStyle.Right,
            Width = 200,
            TextAlign = ContentAlignment.MiddleRight
        };

        panelFooter.Controls.AddRange(new Control[] { lblStatus, lblWordCount });

        // Notes TextBox
        txtNotes = new TextBox
        {
            Multiline = true,
            Dock = DockStyle.Fill,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Consolas", 11),
            BackColor = Color.White,
            BorderStyle = BorderStyle.None,
            Padding = new Padding(10),
            AcceptsTab = true,
            AcceptsReturn = true
        };
        txtNotes.TextChanged += txtNotes_TextChanged;

        // Add padding panel for text area
        Panel panelContent = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(15, 10, 15, 10),
            BackColor = Color.FromArgb(245, 245, 250)
        };
        panelContent.Controls.Add(txtNotes);

        // Add controls to form in correct order
        Controls.Add(panelContent);
        Controls.Add(panelFooter);
        Controls.Add(panelHeader);
    }

    #endregion
}
