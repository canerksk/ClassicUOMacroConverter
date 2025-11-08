using ClassicUOMacroConverter.Converters;
using ClassicUOMacroConverter.Models;
using ClassicUOMacroConverter.Parsers;
using System.Text;

namespace ClassicUOMacroConverter;

public partial class MainForm : Form
{
    private string? _selectedFilePath;
    private ConversionResult? _conversionResult;

    public MainForm()
    {
        InitializeComponent();
    }

    private void BtnSelectFile_Click(object? sender, EventArgs e)
    {
        using var openFileDialog = new OpenFileDialog
        {
            Title = "macros.txt veya macros2d.txt Seç",
            Filter = "Macro Files (*.txt)|*.txt|All Files (*.*)|*.*",
            FilterIndex = 1
        };

        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            _selectedFilePath = openFileDialog.FileName;
            txtFilePath.Text = _selectedFilePath;
            btnConvert.Enabled = true;
            btnSaveXml.Enabled = false;
            _conversionResult = null;

            txtLog.Clear();
            txtLog.AppendText($"Dosya seçildi: {Path.GetFileName(_selectedFilePath)}\r\n");
            lblStatus.Text = "Dosya seçildi - Çevir butonuna bas";
            lblStatus.ForeColor = Color.Blue;
        }
    }

    private async void BtnConvert_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_selectedFilePath) || !File.Exists(_selectedFilePath))
        {
            MessageBox.Show("Lütfen geçerli bir dosya seçin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        btnConvert.Enabled = false;
        btnSelectFile.Enabled = false;
        txtLog.Clear();

        try
        {
            lblStatus.Text = "Dosya okunuyor...";
            lblStatus.ForeColor = Color.Orange;
            Application.DoEvents();

            await Task.Run(() =>
            {

                var content = File.ReadAllText(_selectedFilePath);
                var logs = new List<string>();

                var fileName = Path.GetFileName(_selectedFilePath).ToLower();
                List<OsiMacro> osiMacros;

                if (fileName.Contains("macros2d"))
                {
                    var parser = new Macros2dTxtParser();
                    osiMacros = parser.Parse(content, logs);
                }
                else
                {
                    var parser = new MacrosTxtParser();
                    osiMacros = parser.Parse(content, logs);
                }


                this.Invoke((MethodInvoker)delegate
                {
                    foreach (var log in logs)
                    {
                        txtLog.AppendText(log + "\r\n");
                    }
                    txtLog.AppendText("\r\n");
                    lblStatus.Text = "Dönüştürme yapılıyor...";
                    Application.DoEvents();
                });


                var converter = new MacroToXmlConverter();
                _conversionResult = converter.Convert(osiMacros);

                this.Invoke((MethodInvoker)delegate
                {
                    foreach (var log in _conversionResult.Logs)
                    {
                        txtLog.AppendText(log + "\r\n");
                    }

                    if (_conversionResult.Warnings.Count > 0)
                    {
                        txtLog.AppendText("\r\nUYARILAR:\r\n");
                        foreach (var warning in _conversionResult.Warnings)
                        {
                            txtLog.AppendText(warning + "\r\n");
                        }
                    }

                    if (_conversionResult.Errors.Count > 0)
                    {
                        txtLog.AppendText("\r\nHATALAR:\r\n");
                        foreach (var error in _conversionResult.Errors)
                        {
                            txtLog.AppendText(error + "\r\n");
                        }
                    }

                    if (_conversionResult.Success)
                    {
                        txtLog.AppendText("\r\n" + new string('═', 50) + "\r\n");
                        txtLog.AppendText("BAŞARILI! XML dosyası hazır.\r\n");
                        txtLog.AppendText("'XML Dosyasını Kaydet' butonuna basarak kaydedin.\r\n");
                        txtLog.AppendText(new string('═', 50) + "\r\n");

                        btnSaveXml.Enabled = true;
                        lblStatus.Text = "Dönüştürme tamamlandı - XML'i kaydedebilirsin";
                        lblStatus.ForeColor = Color.Green;
                    }
                    else
                    {
                        txtLog.AppendText("\r\nBAŞARISIZ - Hatalar var!\r\n");
                        lblStatus.Text = "❌ Dönüştürme başarısız - Log'u kontrol et";
                        lblStatus.ForeColor = Color.Red;
                    }
                });
            });
        }
        catch (Exception ex)
        {
            txtLog.AppendText($"\r\nKRİTİK HATA: {ex.Message}\r\n");
            txtLog.AppendText($"Stack: {ex.StackTrace}\r\n");
            lblStatus.Text = "Kritik hata oluştu!";
            lblStatus.ForeColor = Color.Red;

            MessageBox.Show($"Hata: {ex.Message}", "Kritik Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnConvert.Enabled = true;
            btnSelectFile.Enabled = true;
        }
    }

    private void BtnSaveXml_Click(object? sender, EventArgs e)
    {
        if (_conversionResult == null || string.IsNullOrEmpty(_conversionResult.XmlOutput))
        {
            MessageBox.Show("Önce dosyayı çevirmelisin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var saveFileDialog = new SaveFileDialog
        {
            Title = "macros.xml Kaydet",
            Filter = "XML Files (*.xml)|*.xml",
            FileName = "macros.xml",
            DefaultExt = "xml"
        };

        if (saveFileDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                //File.WriteAllText(saveFileDialog.FileName, _conversionResult.XmlOutput);
                File.WriteAllText(saveFileDialog.FileName, _conversionResult.XmlOutput, new UTF8Encoding(false));

                txtLog.AppendText($"\r\nXML dosyası kaydedildi: {saveFileDialog.FileName}\r\n");
                lblStatus.Text = "XML dosyası başarıyla kaydedildi!";
                lblStatus.ForeColor = Color.Green;

                MessageBox.Show(
                    $"macros.xml başarıyla kaydedildi!\n\n{saveFileDialog.FileName}\n\nBu dosyayı ClassicUO profile klasörüne kopyala.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                txtLog.AppendText($"\r\nDosya kaydedilemedi: {ex.Message}\r\n");
                MessageBox.Show($"Dosya kaydedilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
