namespace ClassicUOMacroConverter;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    private Button btnSelectFile;
    private Button btnConvert;
    private Button btnSaveXml;
    private TextBox txtFilePath;
    private TextBox txtLog;
    private Label lblFilePath;
    private Label lblLog;
    private Label lblStatus;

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
        btnSelectFile = new Button();
        btnConvert = new Button();
        btnSaveXml = new Button();
        txtFilePath = new TextBox();
        txtLog = new TextBox();
        lblFilePath = new Label();
        lblLog = new Label();
        lblStatus = new Label();
        SuspendLayout();
        // 
        // btnSelectFile
        // 
        btnSelectFile.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSelectFile.Location = new Point(660, 32);
        btnSelectFile.Name = "btnSelectFile";
        btnSelectFile.Size = new Size(112, 28);
        btnSelectFile.TabIndex = 3;
        btnSelectFile.Text = "Dosya Seç";
        btnSelectFile.UseVisualStyleBackColor = true;
        btnSelectFile.Click += BtnSelectFile_Click;
        // 
        // btnConvert
        // 
        btnConvert.Enabled = false;
        btnConvert.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnConvert.Location = new Point(12, 65);
        btnConvert.Name = "btnConvert";
        btnConvert.Size = new Size(380, 40);
        btnConvert.TabIndex = 4;
        btnConvert.Text = "🔄 Çevir (macros.xml)";
        btnConvert.UseVisualStyleBackColor = true;
        btnConvert.Click += BtnConvert_Click;
        // 
        // btnSaveXml
        // 
        btnSaveXml.Enabled = false;
        btnSaveXml.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnSaveXml.Location = new Point(398, 66);
        btnSaveXml.Name = "btnSaveXml";
        btnSaveXml.Size = new Size(372, 40);
        btnSaveXml.TabIndex = 5;
        btnSaveXml.Text = "💾 XML Dosyasını Kaydet";
        btnSaveXml.UseVisualStyleBackColor = true;
        btnSaveXml.Click += BtnSaveXml_Click;
        // 
        // txtFilePath
        // 
        txtFilePath.Font = new Font("Segoe UI", 10F);
        txtFilePath.Location = new Point(12, 34);
        txtFilePath.Name = "txtFilePath";
        txtFilePath.ReadOnly = true;
        txtFilePath.Size = new Size(640, 25);
        txtFilePath.TabIndex = 2;
        // 
        // txtLog
        // 
        txtLog.BackColor = Color.FromArgb(30, 30, 30);
        txtLog.Font = new Font("Consolas", 9F);
        txtLog.ForeColor = Color.LimeGreen;
        txtLog.Location = new Point(12, 130);
        txtLog.Multiline = true;
        txtLog.Name = "txtLog";
        txtLog.ReadOnly = true;
        txtLog.ScrollBars = ScrollBars.Vertical;
        txtLog.Size = new Size(760, 280);
        txtLog.TabIndex = 8;
        // 
        // lblFilePath
        // 
        lblFilePath.AutoSize = true;
        lblFilePath.Font = new Font("Segoe UI", 10F);
        lblFilePath.Location = new Point(12, 9);
        lblFilePath.Name = "lblFilePath";
        lblFilePath.Size = new Size(149, 19);
        lblFilePath.TabIndex = 1;
        lblFilePath.Text = "📁 Macro Dosyası Seç:";
        // 
        // lblLog
        // 
        lblLog.AutoSize = true;
        lblLog.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblLog.Location = new Point(12, 108);
        lblLog.Name = "lblLog";
        lblLog.Size = new Size(59, 19);
        lblLog.TabIndex = 7;
        lblLog.Text = "📋 Log:";
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.Location = new Point(12, 413);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(230, 15);
        lblStatus.TabIndex = 9;
        lblStatus.Text = "Hazır - macros.txt veya macros2d.txt seçin";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 437);
        Controls.Add(lblStatus);
        Controls.Add(txtLog);
        Controls.Add(lblLog);
        Controls.Add(btnSaveXml);
        Controls.Add(btnConvert);
        Controls.Add(btnSelectFile);
        Controls.Add(txtFilePath);
        Controls.Add(lblFilePath);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "OSI to ClassicUO Macro Converter v1.0";
        ResumeLayout(false);
        PerformLayout();
    }
}
