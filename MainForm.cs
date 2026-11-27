using System.Drawing;
using System.Windows.Forms;
using YMH219.KeyEventLogger.Models;
using YMH219.KeyEventLogger.Services;

namespace YMH219.KeyEventLogger;

public sealed class MainForm : Form
{
    private static readonly Color Ink = Color.FromArgb(25, 42, 65);
    private static readonly Color Muted = Color.FromArgb(102, 120, 142);
    private static readonly Color Blue = Color.FromArgb(45, 111, 216);
    private static readonly Color Green = Color.FromArgb(32, 151, 107);
    private static readonly Color Canvas = Color.FromArgb(241, 245, 250);

    private readonly KeyEventRecorder _recorder = new();
    private readonly ListView _eventList = new();
    private readonly Label _statusBadge = new();
    private readonly Label _recordingNote = new();
    private readonly Label _eventCount = new();
    private readonly Label _uniqueKeyCount = new();
    private readonly Label _elapsedValue = new();
    private readonly Button _startButton = new();
    private readonly Button _stopButton = new();
    private readonly System.Windows.Forms.Timer _uiTimer = new() { Interval = 250 };

    public MainForm()
    {
        Text = "YMH219 | Key Event Logger";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 640);
        ClientSize = new Size(1120, 760);
        BackColor = Canvas;
        Font = new Font("Segoe UI", 9F);
        KeyPreview = true;

        _recorder.EntryAdded += (_, entry) => AddEntryToList(entry);
        KeyDown += HandleKeyDown;
        KeyUp += (_, e) => _recorder.Release(e.KeyCode);
        Activated += (_, _) => RefreshRecordingStatus();
        Deactivate += (_, _) =>
        {
            _recorder.ResetPressedKeys();
            RefreshRecordingStatus();
        };
        FormClosed += (_, _) => _recorder.Stop();

        Controls.Add(BuildLayout());
        _uiTimer.Tick += (_, _) => RefreshMetrics();
        RefreshButtons();
        RefreshRecordingStatus();
    }

    private Control BuildLayout()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Canvas,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(24, 18, 24, 12)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        layout.Controls.Add(BuildHeader(), 0, 0);
        layout.Controls.Add(BuildContent(), 0, 1);
        layout.Controls.Add(BuildFooter(), 0, 2);
        return layout;
    }

    private Control BuildHeader()
    {
        var header = new Panel { Dock = DockStyle.Fill, BackColor = Canvas };
        var mark = new Label
        {
            Text = "KE",
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold),
            ForeColor = Color.White,
            BackColor = Blue,
            Bounds = new Rectangle(0, 8, 48, 48)
        };
        var title = MakeLabel("Key Event Logger", 16F, Ink, true);
        title.Location = new Point(62, 7);
        var subtitle = MakeLabel("YMH219 · Nesne Tabanlı Programlama", 9F, Muted);
        subtitle.Location = new Point(63, 35);
        _statusBadge.AutoSize = false;
        _statusBadge.Size = new Size(284, 34);
        _statusBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _statusBadge.Location = new Point(header.ClientSize.Width - 284, 15);
        _statusBadge.TextAlign = ContentAlignment.MiddleCenter;
        _statusBadge.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        _statusBadge.BackColor = Color.FromArgb(226, 233, 243);
        _statusBadge.ForeColor = Muted;
        header.Resize += (_, _) => _statusBadge.Left = header.ClientSize.Width - _statusBadge.Width;
        header.Controls.AddRange([mark, title, subtitle, _statusBadge]);
        return header;
    }

    private Control BuildContent()
    {
        var columns = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Canvas,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0)
        };
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 288));
        columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        columns.Controls.Add(BuildControlPanel(), 0, 0);
        columns.Controls.Add(BuildActivityPanel(), 1, 0);
        return columns;
    }

    private Control BuildControlPanel()
    {
        var panel = CreateCard(new Padding(20));
        var title = MakeLabel("Oturum kontrolü", 12F, Ink, true);
        title.Location = new Point(20, 20);
        var note = MakeLabel("Kayıt varsayılan olarak kapalıdır.", 8.5F, Muted);
        note.Location = new Point(20, 50);

        ConfigureActionButton(_startButton, "●  Kaydı Başlat", Green, Color.White);
        _startButton.SetBounds(20, 88, 232, 44);
        _startButton.Click += (_, _) => StartRecording();

        ConfigureActionButton(_stopButton, "■  Kaydı Durdur", Color.FromArgb(229, 235, 243), Ink);
        _stopButton.SetBounds(20, 140, 232, 42);
        _stopButton.Click += (_, _) => StopRecording();

        var clearButton = new Button
        {
            Text = "Temizle",
            Bounds = new Rectangle(20, 194, 108, 38),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Ink,
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        clearButton.FlatAppearance.BorderColor = Color.FromArgb(215, 224, 236);
        clearButton.Click += (_, _) => ClearEntries();

        var saveButton = new Button
        {
            Text = "TXT Kaydet",
            Bounds = new Rectangle(144, 194, 108, 38),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Ink,
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        saveButton.FlatAppearance.BorderColor = Color.FromArgb(215, 224, 236);
        saveButton.Click += (_, _) => SaveEntries();

        var divider = new Panel { BackColor = Color.FromArgb(229, 235, 243), Bounds = new Rectangle(20, 253, 232, 1) };
        var howTitle = MakeLabel("Nasıl kullanılır?", 10F, Ink, true);
        howTitle.Location = new Point(20, 272);
        var how = MakeLabel("1. Başlat düğmesine bas.\n2. Bu pencere açıkken tuşlara bas.\n3. Kayıtları incele veya TXT olarak kaydet.", 8.5F, Muted);
        how.Location = new Point(20, 303);
        how.Size = new Size(235, 72);

        var boundary = new Panel
        {
            BackColor = Color.FromArgb(237, 244, 255),
            Bounds = new Rectangle(20, 395, 232, 154),
            Padding = new Padding(13)
        };
        var boundaryTitle = MakeLabel("Gizlilik sınırı", 9F, Blue, true);
        boundaryTitle.Location = new Point(13, 13);
        var boundaryText = MakeLabel("Yalnızca bu pencere odaktayken tuş adı ve zaman kaydedilir. Yazılan metin, parola, arka plan uygulamaları veya ağ trafiği izlenmez.", 8F, Ink);
        boundaryText.AutoSize = false;
        boundaryText.Location = new Point(13, 39);
        boundaryText.Size = new Size(203, 95);
        boundary.Controls.AddRange([boundaryTitle, boundaryText]);

        _recordingNote.Text = "Kayıt kapalı";
        _recordingNote.Location = new Point(20, 572);
        _recordingNote.Size = new Size(235, 38);
        _recordingNote.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
        _recordingNote.ForeColor = Muted;

        panel.Controls.AddRange([title, note, _startButton, _stopButton, clearButton, saveButton, divider, howTitle, how, boundary, _recordingNote]);
        return panel;
    }

    private Control BuildActivityPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Canvas,
            ColumnCount = 1,
            RowCount = 3,
            Margin = new Padding(14, 0, 0, 0)
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 102));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(BuildActivityHeader(), 0, 0);
        panel.Controls.Add(BuildMetrics(), 0, 1);
        panel.Controls.Add(BuildEventList(), 0, 2);
        return panel;
    }

    private Control BuildActivityHeader()
    {
        var header = new Panel { Dock = DockStyle.Fill, BackColor = Canvas };
        var title = MakeLabel("Olay akışı", 13F, Ink, true);
        title.Location = new Point(5, 4);
        var subtitle = MakeLabel("Kullanıcı tarafından başlatılan bu oturumdaki klavye olayları", 8.5F, Muted);
        subtitle.Location = new Point(6, 31);
        header.Controls.AddRange([title, subtitle]);
        return header;
    }

    private Control BuildMetrics()
    {
        var metrics = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Canvas,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(0, 0, 0, 12)
        };
        metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        metrics.Controls.Add(CreateMetricCard("Kayıtlı olay", _eventCount, "Bu oturumda"), 0, 0);
        metrics.Controls.Add(CreateMetricCard("Farklı tuş", _uniqueKeyCount, "Benzersiz ad"), 1, 0);
        metrics.Controls.Add(CreateMetricCard("Geçen süre", _elapsedValue, "Oturum süresi"), 2, 0);
        return metrics;
    }

    private Control CreateMetricCard(string caption, Label valueLabel, string hint)
    {
        var card = CreateCard(new Padding(14, 10, 10, 8));
        card.Margin = new Padding(0, 0, 10, 0);
        var title = MakeLabel(caption, 8F, Muted, true);
        title.Location = new Point(13, 9);
        valueLabel.Text = "0";
        valueLabel.AutoSize = true;
        valueLabel.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        valueLabel.ForeColor = Ink;
        valueLabel.Location = new Point(13, 27);
        var sub = MakeLabel(hint, 7.5F, Muted);
        sub.Location = new Point(105, 42);
        card.Controls.AddRange([title, valueLabel, sub]);
        return card;
    }

    private Control BuildEventList()
    {
        var card = CreateCard(new Padding(0));
        var caption = new Label
        {
            Text = "  #       ZAMAN                              TUŞ",
            Dock = DockStyle.Top,
            Height = 38,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Muted,
            BackColor = Color.FromArgb(249, 251, 254),
            Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold),
            Padding = new Padding(10, 0, 0, 0)
        };
        _eventList.Dock = DockStyle.Fill;
        _eventList.View = View.Details;
        _eventList.FullRowSelect = true;
        _eventList.GridLines = false;
        _eventList.HeaderStyle = ColumnHeaderStyle.None;
        _eventList.MultiSelect = false;
        _eventList.HideSelection = false;
        _eventList.BorderStyle = BorderStyle.None;
        _eventList.Font = new Font("Consolas", 9F);
        _eventList.BackColor = Color.White;
        _eventList.ForeColor = Ink;
        _eventList.Columns.Add("#", 58);
        _eventList.Columns.Add("Zaman", 205);
        _eventList.Columns.Add("Tuş", 260);
        card.Controls.Add(_eventList);
        card.Controls.Add(caption);
        return card;
    }

    private Control BuildFooter()
    {
        var footer = new Panel { Dock = DockStyle.Fill, BackColor = Canvas };
        var left = MakeLabel("YMH219 · İbrahim Yıldırım · 250541040", 8F, Muted);
        left.Location = new Point(2, 7);
        var right = MakeLabel("Eğitsel yerel uygulama · C# / Windows Forms", 8F, Muted);
        right.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        right.Location = new Point(footer.ClientSize.Width - 280, 7);
        footer.Resize += (_, _) => right.Left = footer.ClientSize.Width - right.Width;
        footer.Controls.AddRange([left, right]);
        return footer;
    }

    private void StartRecording()
    {
        _recorder.Start();
        _uiTimer.Start();
        RefreshButtons();
        RefreshMetrics();
        RefreshRecordingStatus();
    }

    private void StopRecording()
    {
        _recorder.Stop();
        _uiTimer.Stop();
        RefreshButtons();
        RefreshMetrics();
        RefreshRecordingStatus();
    }

    private void ClearEntries()
    {
        _recorder.Clear();
        _eventList.Items.Clear();
        RefreshMetrics();
    }

    private void SaveEntries()
    {
        if (_recorder.Entries.Count == 0)
        {
            MessageBox.Show(this, "Kaydedilecek olay bulunmuyor.", "Key Event Logger", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Oturum kaydını dışa aktar",
            Filter = "Metin dosyası (*.txt)|*.txt",
            DefaultExt = "txt",
            AddExtension = true,
            FileName = $"key-events-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            File.WriteAllText(dialog.FileName, KeyLogExporter.Format(_recorder.Entries), System.Text.Encoding.UTF8);
            MessageBox.Show(this, "Kayıt seçtiğiniz konuma kaydedildi.", "Key Event Logger", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (IOException ex)
        {
            MessageBox.Show(this, $"Dosya kaydedilemedi.\n{ex.Message}", "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(this, $"Bu konuma yazma izni yok.\n{ex.Message}", "Kaydetme hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HandleKeyDown(object? sender, KeyEventArgs e)
    {
        if (!ContainsFocus || !Visible)
        {
            return;
        }

        _recorder.TryRecord(e.KeyCode, e.Modifiers, DateTime.Now);

        if (ActiveControl is Button && e.KeyCode is Keys.Space or Keys.Enter)
        {
            e.SuppressKeyPress = true;
        }
    }

    private void AddEntryToList(KeyEventEntry entry)
    {
        var item = new ListViewItem(entry.Sequence.ToString("D3"));
        item.SubItems.Add(entry.Timestamp.ToString("HH:mm:ss.fff"));
        item.SubItems.Add(entry.KeyName);
        _eventList.Items.Add(item);
        item.EnsureVisible();
        RefreshMetrics();
    }

    private void RefreshMetrics()
    {
        _eventCount.Text = _recorder.Entries.Count.ToString("N0");
        _uniqueKeyCount.Text = _recorder.Entries.Select(entry => entry.KeyName).Distinct(StringComparer.Ordinal).Count().ToString("N0");
        _elapsedValue.Text = FormatDuration(_recorder.Elapsed);
    }

    private void RefreshButtons()
    {
        _startButton.Enabled = !_recorder.IsRecording;
        _stopButton.Enabled = _recorder.IsRecording;
        _startButton.BackColor = _startButton.Enabled ? Green : Color.FromArgb(190, 214, 205);
        _stopButton.ForeColor = _stopButton.Enabled ? Ink : Muted;
    }

    private void RefreshRecordingStatus()
    {
        var isFocused = ContainsFocus && Visible;
        if (!_recorder.IsRecording)
        {
            _statusBadge.Text = "●  KAYIT KAPALI";
            _statusBadge.BackColor = Color.FromArgb(226, 233, 243);
            _statusBadge.ForeColor = Muted;
            _recordingNote.Text = "Kayıt kapalı";
            _recordingNote.ForeColor = Muted;
            return;
        }

        _statusBadge.Text = isFocused ? "●  KAYIT AÇIK · BU PENCERE" : "●  ODAK DIŞI · OLAY ALINMIYOR";
        _statusBadge.BackColor = isFocused ? Color.FromArgb(224, 245, 237) : Color.FromArgb(255, 242, 218);
        _statusBadge.ForeColor = isFocused ? Green : Color.FromArgb(151, 104, 20);
        _recordingNote.Text = isFocused ? "Kayıt açık · yalnızca bu pencere" : "Odak dışı · olay alınmıyor";
        _recordingNote.ForeColor = isFocused ? Green : Color.FromArgb(151, 104, 20);
    }

    private static string FormatDuration(TimeSpan duration) =>
        duration.TotalHours >= 1 ? duration.ToString(@"hh\:mm\:ss") : duration.ToString(@"mm\:ss");

    private static Panel CreateCard(Padding padding) => new()
    {
        Dock = DockStyle.Fill,
        BackColor = Color.White,
        Padding = padding,
        Margin = new Padding(0),
        BorderStyle = BorderStyle.FixedSingle
    };

    private static Label MakeLabel(string text, float size, Color color, bool semibold = false) => new()
    {
        Text = text,
        AutoSize = true,
        Font = new Font(semibold ? "Segoe UI Semibold" : "Segoe UI", size, semibold ? FontStyle.Bold : FontStyle.Regular),
        ForeColor = color,
        BackColor = Color.Transparent
    };

    private static void ConfigureActionButton(Button button, string text, Color background, Color foreground)
    {
        button.Text = text;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = background;
        button.ForeColor = foreground;
        button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        button.TabStop = false;
    }
}
