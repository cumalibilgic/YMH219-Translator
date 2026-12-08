using Translator.Models;
using Translator.Services;

namespace Translator.Forms;

public sealed class MainForm : Form
{
    private readonly CeviriServisi _servis = new();
    private readonly GecmisDeposu _gecmis = new();

    private readonly ComboBox _kaynakCombo = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _hedefCombo = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Button _degistirBtn = new() { Text = "⇄" };
    private readonly TextBox _girdiBox = new() { Multiline = true, ScrollBars = ScrollBars.Vertical };
    private readonly TextBox _sonucBox = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };
    private readonly Button _cevirBtn = new() { Text = "Çevir" };
    private readonly Label _durumLabel = new() { AutoSize = true, Text = "Hazır." };
    private readonly ListBox _gecmisList = new();
    private readonly Button _kaydetBtn = new() { Text = "Geçmişi Kaydet" };
    private readonly Button _temizleBtn = new() { Text = "Geçmişi Temizle" };

    public MainForm()
    {
        Text = "Çok Dilli Sözlük ve Çeviri";
        MinimumSize = new Size(760, 520);
        Size = new Size(820, 580);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10f);

        foreach (var dil in Dil.Hepsi)
        {
            _kaynakCombo.Items.Add(dil);
            _hedefCombo.Items.Add(dil);
        }
        _kaynakCombo.SelectedIndex = 1; // İngilizce
        _hedefCombo.SelectedIndex = 0;  // Türkçe

        KurulumuYap();

        _cevirBtn.Click += async (_, _) => await CevirAsync();
        _degistirBtn.Click += (_, _) => DilleriDegistir();
        _kaydetBtn.Click += (_, _) => GecmisiKaydet();
        _temizleBtn.Click += (_, _) => GecmisiTemizle();
        _girdiBox.KeyDown += async (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await CevirAsync();
            }
        };
        FormClosed += (_, _) => _servis.Dispose();
    }

    private void KurulumuYap()
    {
        var kok = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(12) };
        kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        kok.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

        // Sol: çeviri alanı
        var sol = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6 };
        sol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        sol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sol.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        sol.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var diller = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        diller.Controls.Add(Etiket("Kaynak:"));
        _kaynakCombo.Width = 130;
        diller.Controls.Add(_kaynakCombo);
        _degistirBtn.Width = 44;
        diller.Controls.Add(_degistirBtn);
        diller.Controls.Add(Etiket("Hedef:"));
        _hedefCombo.Width = 130;
        diller.Controls.Add(_hedefCombo);

        _girdiBox.Dock = DockStyle.Fill;
        _sonucBox.Dock = DockStyle.Fill;
        _cevirBtn.Dock = DockStyle.Left;
        _cevirBtn.Width = 120;
        _cevirBtn.Height = 36;

        var butonSatiri = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        butonSatiri.Controls.Add(_cevirBtn);
        butonSatiri.Controls.Add(_durumLabel);
        _durumLabel.Margin = new Padding(12, 10, 0, 0);

        sol.Controls.Add(diller, 0, 0);
        sol.Controls.Add(_girdiBox, 0, 1);
        sol.Controls.Add(butonSatiri, 0, 2);
        sol.Controls.Add(_sonucBox, 0, 3);
        sol.Controls.Add(new Label { Text = "Ctrl+Enter ile de çevirebilirsiniz.", AutoSize = true, ForeColor = Color.Gray }, 0, 4);

        // Sağ: geçmiş
        var sag = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(10, 0, 0, 0) };
        sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sag.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sag.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _gecmisList.Dock = DockStyle.Fill;
        _gecmisList.HorizontalScrollbar = true;
        var gecmisButonlar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        _kaydetBtn.AutoSize = true;
        _temizleBtn.AutoSize = true;
        gecmisButonlar.Controls.Add(_kaydetBtn);
        gecmisButonlar.Controls.Add(_temizleBtn);
        sag.Controls.Add(Etiket("Çeviri geçmişi"), 0, 0);
        sag.Controls.Add(_gecmisList, 0, 1);
        sag.Controls.Add(gecmisButonlar, 0, 2);

        kok.Controls.Add(sol, 0, 0);
        kok.Controls.Add(sag, 1, 0);
        Controls.Add(kok);
    }

    private static Label Etiket(string metin) =>
        new() { Text = metin, AutoSize = true, Margin = new Padding(6, 8, 6, 0) };

    private void DilleriDegistir()
    {
        (_kaynakCombo.SelectedIndex, _hedefCombo.SelectedIndex) = (_hedefCombo.SelectedIndex, _kaynakCombo.SelectedIndex);
    }

    private async Task CevirAsync()
    {
        var kaynak = (Dil)_kaynakCombo.SelectedItem!;
        var hedef = (Dil)_hedefCombo.SelectedItem!;
        var metin = _girdiBox.Text.Trim();

        // İstek sürerken arayüz donmaz; yalnızca tekrar tıklama engellenir.
        _cevirBtn.Enabled = false;
        _durumLabel.ForeColor = Color.DimGray;
        _durumLabel.Text = "Çevriliyor...";
        UseWaitCursor = true;

        try
        {
            var sonuc = await _servis.CevirAsync(metin, kaynak, hedef);
            _sonucBox.Text = sonuc;

            var kayit = new CeviriKaydi(DateTime.Now, kaynak.Ad, hedef.Ad, metin, sonuc);
            _gecmis.Ekle(kayit);
            _gecmisList.Items.Insert(0, kayit);

            _durumLabel.ForeColor = Color.SeaGreen;
            _durumLabel.Text = "Çeviri tamamlandı.";
        }
        catch (CeviriHatasi ex)
        {
            _durumLabel.ForeColor = Color.Firebrick;
            _durumLabel.Text = ex.Message;
        }
        catch (Exception ex)
        {
            _durumLabel.ForeColor = Color.Firebrick;
            _durumLabel.Text = "Beklenmeyen bir hata oluştu: " + ex.Message;
        }
        finally
        {
            UseWaitCursor = false;
            _cevirBtn.Enabled = true;
        }
    }

    private void GecmisiKaydet()
    {
        if (_gecmis.Kayitlar.Count == 0)
        {
            MessageBox.Show("Kaydedilecek bir çeviri yok.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog { Filter = "Metin dosyası|*.txt", FileName = "gecmis.txt" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _gecmis.DosyayaKaydet(dialog.FileName);
            _durumLabel.ForeColor = Color.SeaGreen;
            _durumLabel.Text = "Geçmiş kaydedildi.";
        }
        catch (IOException ex)
        {
            MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void GecmisiTemizle()
    {
        _gecmis.Temizle();
        _gecmisList.Items.Clear();
        _durumLabel.ForeColor = Color.DimGray;
        _durumLabel.Text = "Geçmiş temizlendi.";
    }
}
