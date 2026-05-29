using System;
using System.Linq;
using System.Windows.Forms;

/// <summary>
/// Main application window for controlling UTC mode and the Windows time zone.
/// </summary>
public class MainForm : Form
{
    private readonly Label statusLabel;
    private readonly Label timezoneLabel;
    private readonly Button enableButton;
    private readonly Button disableButton;
    private readonly Button toggleButton;
    private readonly Button refreshButton;
    private readonly ComboBox timezoneComboBox;
    private readonly Button applyTimeZoneButton;

    /// <summary>
    /// Initializes the main form and loads current UTC and timezone settings.
    /// </summary>
    public MainForm()
    {
        Text = "DualBootTimeFixer";
        Width = 640;
        Height = 420;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var header = new Label
        {
            Text = "Windows UTC / hardware clock fixer",
            AutoSize = true,
            Font = new System.Drawing.Font(Font.FontFamily, 12, System.Drawing.FontStyle.Bold)
        };

        statusLabel = new Label
        {
            AutoSize = true,
            MaximumSize = new System.Drawing.Size(600, 0)
        };

        timezoneLabel = new Label
        {
            AutoSize = true,
            MaximumSize = new System.Drawing.Size(600, 0)
        };

        enableButton = new Button { Text = "Enable UTC", AutoSize = true }; 
        disableButton = new Button { Text = "Disable UTC", AutoSize = true };
        toggleButton = new Button { Text = "Toggle UTC", AutoSize = true };
        refreshButton = new Button { Text = "Refresh", AutoSize = true };
        timezoneComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 520 };
        applyTimeZoneButton = new Button { Text = "Apply and Fix Time", AutoSize = true };

        enableButton.Click += (sender, args) => RunAction(() => AppLogicSetUtc(true), "UTC mode enabled.");
        disableButton.Click += (sender, args) => RunAction(() => AppLogicSetUtc(false), "UTC mode disabled.");
        toggleButton.Click += (sender, args) => RunAction(AppLogicToggleUtc, "UTC mode toggled.");
        refreshButton.Click += (sender, args) => LoadStatus();
        applyTimeZoneButton.Click += (sender, args) => ChangeTimeZone();

        var buttonPanel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            WrapContents = true,
            Dock = DockStyle.Top
        };

        buttonPanel.Controls.Add(enableButton);
        buttonPanel.Controls.Add(disableButton);
        buttonPanel.Controls.Add(toggleButton);
        buttonPanel.Controls.Add(refreshButton);

        var timezonePanel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            WrapContents = true,
            Dock = DockStyle.Top
        };

        timezonePanel.Controls.Add(new Label { Text = "Choose time zone:", AutoSize = true, Anchor = AnchorStyles.Left, Padding = new Padding(0, 6, 0, 0) });
        timezonePanel.Controls.Add(timezoneComboBox);
        timezonePanel.Controls.Add(applyTimeZoneButton);

        var mainPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            Padding = new Padding(12),
            AutoScroll = true,
            WrapContents = false
        };

        mainPanel.Controls.Add(header);
        mainPanel.Controls.Add(new Label { Text = "Status:", AutoSize = true, Font = new System.Drawing.Font(Font.FontFamily, 10, System.Drawing.FontStyle.Bold) });
        mainPanel.Controls.Add(statusLabel);
        mainPanel.Controls.Add(new Label { Text = "Time zone:", AutoSize = true, Font = new System.Drawing.Font(Font.FontFamily, 10, System.Drawing.FontStyle.Bold) });
        mainPanel.Controls.Add(timezoneLabel);
        mainPanel.Controls.Add(buttonPanel);
        mainPanel.Controls.Add(new Label { Text = "Time zone selector:", AutoSize = true, Font = new System.Drawing.Font(Font.FontFamily, 10, System.Drawing.FontStyle.Bold) });
        mainPanel.Controls.Add(timezonePanel);

        Controls.Add(mainPanel);

        LoadStatus();
    }

    private void LoadStatus()
    {
        try
        {
            statusLabel.Text = AppLogicGetUtcDescription();
        }
        catch (Exception ex)
        {
            statusLabel.Text = $"Unable to read UTC status: {ex.Message}";
        }

        var localZone = TimeZoneInfo.Local;
        timezoneLabel.Text = $"{localZone.DisplayName} ({localZone.Id})";

        if (timezoneComboBox.Items.Count == 0)
        {
            var zones = TimeZoneInfo.GetSystemTimeZones().Select(zone => zone.Id).ToArray();
            timezoneComboBox.Items.AddRange(zones);
        }

        timezoneComboBox.SelectedItem = localZone.Id;
    }

    private void RunAction(Action action, string successMessage)
    {
        try
        {
            AppLogicEnsureAdmin();
            action();
            MessageBox.Show(successMessage, "DualBootTimeFixer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStatus();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ChangeTimeZone()
    {
        if (timezoneComboBox.SelectedItem is not string timeZoneId)
        {
            MessageBox.Show("Please select a valid time zone.", "DualBootTimeFixer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            AppLogicEnsureAdmin();
            AppLogicSetTimeZone(timeZoneId);
            AppLogicSetUtc(true);
            MessageBox.Show($"Time zone set to {timeZoneId} and UTC mode enabled to fix the clock.", "DualBootTimeFixer", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadStatus();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static void AppLogicSetUtc(bool enable) => Program.SetUtcMode(enable);
    private static void AppLogicToggleUtc() => Program.ToggleUtcMode();
    private static string AppLogicGetUtcDescription() => Program.GetUtcModeDescription();
    private static void AppLogicSetTimeZone(string id) => Program.SetTimeZone(id);
    private static void AppLogicEnsureAdmin() => Program.EnsureAdmin();
}
