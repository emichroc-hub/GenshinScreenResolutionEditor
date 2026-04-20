using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GenshinRegistryEditor;

internal sealed class MainForm : Form
{
    private readonly RegistrySettingsService _registryService = new();
    private readonly TableLayoutPanel _rootLayout = new();
    private readonly List<Label> _cardTitleLabels = new();

    private readonly Label _titleLabel = new();
    private readonly Label _registryValuesLabel = new();
    private readonly Label _monitorValuesLabel = new();
    private readonly Label _statusLabel = new();
    private readonly Button _applyButton = new();

    private RegistryValues? _loadedRegistryValues;
    private Screen? _currentScreen;

    public MainForm()
    {
        Text = "Genshin Resolution Setter";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(520, 360);
        AutoScaleMode = AutoScaleMode.None;
        BackColor = Color.FromArgb(248, 246, 239);

        Controls.Add(BuildLayout());

        Shown += (_, _) =>
        {
            ApplyResponsiveLayout();
            RefreshDisplay();
        };
        Resize += (_, _) => ApplyResponsiveLayout();
        DpiChanged += (_, _) => ApplyResponsiveLayout();
        LocationChanged += (_, _) =>
        {
            ApplyResponsiveLayout();
            RefreshMonitorValues();
        };
    }

    private Control BuildLayout()
    {
        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.ColumnCount = 1;
        _rootLayout.RowCount = 5;
        _rootLayout.BackColor = BackColor;

        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 18));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 24));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 24));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 22));
        _rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 12));

        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.Text = "Set Genshin to this monitor";
        _titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        _titleLabel.AutoEllipsis = true;
        _titleLabel.ForeColor = Color.FromArgb(36, 36, 31);
        _rootLayout.Controls.Add(_titleLabel, 0, 0);

        _monitorValuesLabel.Dock = DockStyle.Fill;
        _monitorValuesLabel.TextAlign = ContentAlignment.MiddleLeft;
        _monitorValuesLabel.AutoEllipsis = true;
        _rootLayout.Controls.Add(BuildCard("Detected monitor", _monitorValuesLabel), 0, 1);

        _registryValuesLabel.Dock = DockStyle.Fill;
        _registryValuesLabel.TextAlign = ContentAlignment.MiddleLeft;
        _registryValuesLabel.AutoEllipsis = true;
        _rootLayout.Controls.Add(BuildCard("Current registry values", _registryValuesLabel), 0, 2);

        _applyButton.Dock = DockStyle.Fill;
        _applyButton.Text = "Apply This Monitor Resolution";
        _applyButton.FlatStyle = FlatStyle.Flat;
        _applyButton.FlatAppearance.BorderSize = 0;
        _applyButton.BackColor = Color.FromArgb(38, 91, 72);
        _applyButton.ForeColor = Color.White;
        _applyButton.Click += (_, _) => ApplyCurrentMonitorResolution();
        _rootLayout.Controls.Add(_applyButton, 0, 3);

        _statusLabel.Dock = DockStyle.Fill;
        _statusLabel.Text = "Ready.";
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        _statusLabel.AutoEllipsis = true;
        _statusLabel.ForeColor = Color.FromArgb(66, 70, 61);
        _rootLayout.Controls.Add(_statusLabel, 0, 4);

        ApplyResponsiveLayout();
        return _rootLayout;
    }

    private Control BuildCard(string title, Control content)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 72));

        var titleLabel = new Label
        {
            Dock = DockStyle.Fill,
            Text = title.ToUpperInvariant(),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            ForeColor = Color.FromArgb(116, 112, 99)
        };
        _cardTitleLabels.Add(titleLabel);

        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(content, 0, 1);
        card.Controls.Add(layout);

        return card;
    }

    private void ApplyResponsiveLayout()
    {
        float dpiScale = Math.Max(1F, DeviceDpi / 96F);
        int shortestSide = Math.Max(1, Math.Min(ClientSize.Width, ClientSize.Height));

        int outerPadding = Clamp((int)(shortestSide * 0.026F / dpiScale), 8, 24);
        int cardPadding = Clamp((int)(shortestSide * 0.018F / dpiScale), 6, 16);
        int verticalGap = Clamp((int)(shortestSide * 0.009F / dpiScale), 2, 8);
        int buttonTopGap = Clamp((int)(shortestSide * 0.012F / dpiScale), 4, 10);
        int buttonBottomGap = Clamp((int)(shortestSide * 0.014F / dpiScale), 6, 14);

        _rootLayout.Padding = new Padding(outerPadding, outerPadding, outerPadding, outerPadding + buttonBottomGap);
        _titleLabel.Margin = new Padding(0, 0, 0, verticalGap);
        _applyButton.Margin = new Padding(0, buttonTopGap, 0, buttonBottomGap);
        _statusLabel.Margin = new Padding(0, verticalGap, 0, 0);

        foreach (Control control in _rootLayout.Controls)
        {
            if (control is Panel card)
            {
                card.Padding = new Padding(cardPadding);
                card.Margin = new Padding(0, verticalGap, 0, verticalGap);
            }
        }

        _titleLabel.Font = ScaledFont(20F, 9F, 14F, FontStyle.Bold);
        _monitorValuesLabel.Font = ScaledFont(18F, 9F, 13F, FontStyle.Bold);
        _registryValuesLabel.Font = ScaledFont(14F, 8F, 11F, FontStyle.Regular);
        _applyButton.Font = ScaledFont(16F, 8F, 12F, FontStyle.Bold);
        _statusLabel.Font = ScaledFont(11F, 7F, 9F, FontStyle.Regular);

        foreach (Label label in _cardTitleLabels)
        {
            label.Font = ScaledFont(9F, 6F, 8F, FontStyle.Bold);
        }
    }

    private Font ScaledFont(float baseSize, float minimum, float maximum, FontStyle style)
    {
        float dpiScale = Math.Max(1F, DeviceDpi / 96F);
        float responsiveScale = Math.Clamp(Math.Min(ClientSize.Width / 1920F, ClientSize.Height / 1080F), 0.72F, 1.0F);
        float size = Math.Clamp(baseSize * responsiveScale / dpiScale, minimum, maximum);
        return new Font("Segoe UI", size, style, GraphicsUnit.Point);
    }

    private void RefreshDisplay()
    {
        try
        {
            SetBusyState(true);
            _loadedRegistryValues = _registryService.Load();
            RefreshMonitorValues();
            RefreshRegistryValues();
            SetStatus("Tap the large button to update fullscreen, width, and height.", isError: false);
        }
        catch (Exception ex)
        {
            _loadedRegistryValues = null;
            RefreshMonitorValues();
            _registryValuesLabel.Text = "Unable to read the Genshin registry values.";
            SetStatus(ex.Message, isError: true);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private void RefreshMonitorValues()
    {
        _currentScreen = Screen.FromControl(this);
        Rectangle bounds = _currentScreen.Bounds;
        _monitorValuesLabel.Text = $"{bounds.Width} x {bounds.Height}";
    }

    private void RefreshRegistryValues()
    {
        if (_loadedRegistryValues is null)
        {
            return;
        }

        _registryValuesLabel.Text =
            $"Fullscreen: {_loadedRegistryValues.FullscreenMode}\n" +
            $"Resolution: {_loadedRegistryValues.Width} x {_loadedRegistryValues.Height}";
    }

    private void ApplyCurrentMonitorResolution()
    {
        try
        {
            SetBusyState(true);
            RefreshMonitorValues();

            Screen targetScreen = _currentScreen ?? Screen.FromControl(this);
            Rectangle bounds = targetScreen.Bounds;

            var values = new RegistryValues(
                FullscreenMode: _loadedRegistryValues?.FullscreenMode ?? 1,
                Width: bounds.Width,
                Height: bounds.Height);

            _registryService.Save(values);
            _loadedRegistryValues = values;
            RefreshRegistryValues();
            SetStatus($"Saved Genshin resolution as {bounds.Width} x {bounds.Height}.", isError: false);
        }
        catch (Exception ex)
        {
            SetStatus(ex.Message, isError: true);
            MessageBox.Show(
                this,
                ex.Message,
                "Save Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private void SetBusyState(bool isBusy)
    {
        UseWaitCursor = isBusy;
        _applyButton.Enabled = !isBusy;
    }

    private void SetStatus(string message, bool isError)
    {
        _statusLabel.ForeColor = isError
            ? Color.FromArgb(156, 48, 35)
            : Color.FromArgb(66, 70, 61);
        _statusLabel.Text = message;
    }

    private static int Clamp(int value, int minimum, int maximum)
    {
        return Math.Min(Math.Max(value, minimum), maximum);
    }
}
