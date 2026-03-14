using System;
using System.Drawing;
using System.Windows.Forms;

namespace GenshinRegistryEditor;

internal sealed class MainForm : Form
{
    private readonly RegistrySettingsService _registryService = new();
    private readonly TableLayoutPanel _rootLayout = new();

    private readonly NumericUpDown _fullscreenInput = new();
    private readonly NumericUpDown _widthInput = new();
    private readonly NumericUpDown _heightInput = new();
    private readonly Label _statusLabel = new();
    private readonly Label _registryValuesLabel = new();
    private readonly Label _monitorValuesLabel = new();
    private readonly Button _saveButton = new();
    private readonly Button _reloadButton = new();
    private readonly Button _useMonitorButton = new();
    private readonly Button _useRegistryButton = new();

    private RegistryValues? _loadedRegistryValues;

    public MainForm()
    {
        Text = "Genshin Registry Editor";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Dpi;
        MinimumSize = new Size(620, 500);
        Size = new Size(700, 540);

        Controls.Add(BuildLayout());

        Load += (_, _) => LoadValues();
    }

    private Control BuildLayout()
    {
        SuspendLayout();

        _rootLayout.Dock = DockStyle.Fill;
        _rootLayout.Padding = new Padding(16, 16, 16, 28);
        _rootLayout.ColumnCount = 2;
        _rootLayout.RowCount = 8;
        _rootLayout.AutoSize = true;
        _rootLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;

        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        _rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));

        _rootLayout.Controls.Add(new Label
        {
            AutoSize = true,
            Text = "Registry values are shown below. Editable resolution fields default to your current monitor.",
            Font = new Font(Font, FontStyle.Bold),
            Margin = new Padding(0, 0, 0, 12),
            MaximumSize = new Size(640, 0),
        }, 0, 0);
        _rootLayout.SetColumnSpan(_rootLayout.Controls[_rootLayout.Controls.Count - 1], 2);

        var registryGroup = new GroupBox
        {
            Text = "Current Registry Values",
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 12),
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
        };

        _registryValuesLabel.AutoSize = true;
        _registryValuesLabel.MaximumSize = new Size(620, 0);
        _registryValuesLabel.Text = "Loading...";
        registryGroup.Controls.Add(_registryValuesLabel);
        _rootLayout.Controls.Add(registryGroup, 0, 1);
        _rootLayout.SetColumnSpan(registryGroup, 2);

        var monitorGroup = new GroupBox
        {
            Text = "Current Monitor Resolution",
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 12),
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
        };

        _monitorValuesLabel.AutoSize = true;
        _monitorValuesLabel.MaximumSize = new Size(620, 0);
        _monitorValuesLabel.Text = "Detecting...";
        monitorGroup.Controls.Add(_monitorValuesLabel);
        _rootLayout.Controls.Add(monitorGroup, 0, 2);
        _rootLayout.SetColumnSpan(monitorGroup, 2);

        AddRow(_rootLayout, 3, "Fullscreen mode", _fullscreenInput);
        AddRow(_rootLayout, 4, "Resolution width", _widthInput);
        AddRow(_rootLayout, 5, "Resolution height", _heightInput);

        ConfigureNumericInput(_fullscreenInput, 0, int.MaxValue);
        ConfigureNumericInput(_widthInput, 1, 20000);
        ConfigureNumericInput(_heightInput, 1, 20000);

        var buttonPanel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Margin = new Padding(0, 20, 0, 12),
            Dock = DockStyle.Fill,
        };

        _saveButton.Text = "Save";
        _saveButton.AutoSize = true;
        _saveButton.Click += (_, _) => SaveValues();

        _reloadButton.Text = "Reload";
        _reloadButton.AutoSize = true;
        _reloadButton.Click += (_, _) => LoadValues();

        _useMonitorButton.Text = "Use Current Monitor";
        _useMonitorButton.AutoSize = true;
        _useMonitorButton.Click += (_, _) => ApplyCurrentMonitorResolution();

        _useRegistryButton.Text = "Use Registry Values";
        _useRegistryButton.AutoSize = true;
        _useRegistryButton.Click += (_, _) => ApplyLoadedRegistryValues();

        buttonPanel.Controls.Add(_saveButton);
        buttonPanel.Controls.Add(_reloadButton);
        buttonPanel.Controls.Add(_useMonitorButton);
        buttonPanel.Controls.Add(_useRegistryButton);

        _rootLayout.Controls.Add(buttonPanel, 0, 6);
        _rootLayout.SetColumnSpan(buttonPanel, 2);

        _statusLabel.AutoSize = true;
        _statusLabel.Margin = new Padding(0, 16, 0, 8);
        _statusLabel.MaximumSize = new Size(640, 0);
        _statusLabel.Text = "Ready.";
        _rootLayout.Controls.Add(_statusLabel, 0, 7);
        _rootLayout.SetColumnSpan(_statusLabel, 2);

        ResumeLayout(performLayout: true);
        return _rootLayout;
    }

    private static void AddRow(TableLayoutPanel root, int rowIndex, string labelText, Control input)
    {
        root.Controls.Add(new Label
        {
            Text = labelText,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 12, 6),
        }, 0, rowIndex);

        input.Dock = DockStyle.Fill;
        input.Margin = new Padding(0, 3, 0, 3);
        root.Controls.Add(input, 1, rowIndex);
    }

    private static void ConfigureNumericInput(NumericUpDown input, int minimum, int maximum)
    {
        input.Minimum = minimum;
        input.Maximum = maximum;
        input.DecimalPlaces = 0;
        input.ThousandsSeparator = true;
    }

    private void LoadValues()
    {
        try
        {
            SetBusyState(true);

            RegistryValues values = _registryService.Load();
            _loadedRegistryValues = values;

            _registryValuesLabel.Text =
                $"Fullscreen mode: {values.FullscreenMode}\nResolution: {values.Width} x {values.Height}";

            _fullscreenInput.Value = ClampToControlRange(_fullscreenInput, values.FullscreenMode);
            ApplyCurrentMonitorResolution();
            _statusLabel.Text = "Loaded registry values. Width and height were set to the current monitor.";
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Unable to load registry values.";
            MessageBox.Show(
                this,
                ex.Message,
                "Load Failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private void SaveValues()
    {
        try
        {
            SetBusyState(true);

            var values = new RegistryValues(
                Decimal.ToInt32(_fullscreenInput.Value),
                Decimal.ToInt32(_widthInput.Value),
                Decimal.ToInt32(_heightInput.Value));

            _registryService.Save(values);
            _loadedRegistryValues = values;
            _registryValuesLabel.Text =
                $"Fullscreen mode: {values.FullscreenMode}\nResolution: {values.Width} x {values.Height}";
            _statusLabel.Text = "Saved registry values successfully.";
            MessageBox.Show(
                this,
                "The registry values were updated successfully.",
                "Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            _statusLabel.Text = "Unable to save registry values.";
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

    private void ApplyCurrentMonitorResolution()
    {
        Screen currentScreen = Screen.FromPoint(Cursor.Position);
        Rectangle bounds = currentScreen.Bounds;
        _widthInput.Value = ClampToControlRange(_widthInput, bounds.Width);
        _heightInput.Value = ClampToControlRange(_heightInput, bounds.Height);
        _monitorValuesLabel.Text =
            $"Monitor under cursor: {bounds.Width} x {bounds.Height}\nWorking area: {currentScreen.WorkingArea.Width} x {currentScreen.WorkingArea.Height}";
    }

    private void ApplyLoadedRegistryValues()
    {
        if (_loadedRegistryValues is null)
        {
            return;
        }

        _fullscreenInput.Value = ClampToControlRange(_fullscreenInput, _loadedRegistryValues.FullscreenMode);
        _widthInput.Value = ClampToControlRange(_widthInput, _loadedRegistryValues.Width);
        _heightInput.Value = ClampToControlRange(_heightInput, _loadedRegistryValues.Height);
        _statusLabel.Text = "Editable fields reset to the current registry values.";
    }

    private void SetBusyState(bool isBusy)
    {
        UseWaitCursor = isBusy;
        _saveButton.Enabled = !isBusy;
        _reloadButton.Enabled = !isBusy;
        _useMonitorButton.Enabled = !isBusy;
        _useRegistryButton.Enabled = !isBusy;
    }

    private static decimal ClampToControlRange(NumericUpDown input, int value)
    {
        decimal decimalValue = value;
        if (decimalValue < input.Minimum)
        {
            return input.Minimum;
        }

        if (decimalValue > input.Maximum)
        {
            return input.Maximum;
        }

        return decimalValue;
    }
}
