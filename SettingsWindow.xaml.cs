using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TarkovTracker.Models;
using TarkovTracker.Services;

namespace TarkovTracker;

public partial class SettingsWindow : Window
{
    private readonly MainWindow _owner;
    private bool _suppressResolutionRefresh;
    private bool _suppressOverlayOpacityRefresh;
    private bool _suppressOverlayCenterRefresh;
    private bool _suppressNumpadMapHotkeysRefresh;
    private bool _suppressNumpadPanStepRefresh;
    private bool _isLoadingSettings;

    public SettingsWindow(MainWindow owner)
    {
        _owner = owner;
        Owner = owner;
        _isLoadingSettings = true;
        _suppressOverlayOpacityRefresh = true;
        _suppressOverlayCenterRefresh = true;
        _suppressResolutionRefresh = true;
        _suppressNumpadMapHotkeysRefresh = true;
        _suppressNumpadPanStepRefresh = true;
        InitializeComponent();
        LoadCurrentValues();
        _isLoadingSettings = false;
    }

    private void LoadCurrentValues()
    {
        ScreenshotFolderText.Text = string.IsNullOrWhiteSpace(_owner.ScreenshotFolderPath)
            ? "Не задано"
            : _owner.ScreenshotFolderPath;

        ScreenshotParsingCheckBox.IsChecked = _owner.IsScreenshotParsingEnabled;

        _suppressResolutionRefresh = true;

        string preset = _owner.CurrentGameResolutionPreset;
        bool matched = false;

        foreach (ComboBoxItem item in GameResolutionComboBox.Items.OfType<ComboBoxItem>())
        {
            if (string.Equals(item.Tag as string, preset, StringComparison.OrdinalIgnoreCase))
            {
                GameResolutionComboBox.SelectedItem = item;
                matched = true;
                break;
            }
        }

        if (!matched)
            GameResolutionComboBox.SelectedIndex = 0;

        UpdateResolutionTextBoxesFromPreset(preset);
        _suppressResolutionRefresh = false;

        _suppressOverlayOpacityRefresh = true;
        OverlayOpacitySlider.Value = _owner.OverlayDefaultOpacityPercent;
        OverlayOpacityValueText.Text = $"{_owner.OverlayDefaultOpacityPercent:0}%";
        _suppressOverlayOpacityRefresh = false;

        _suppressOverlayCenterRefresh = true;
        OverlayCenterOnPlayerCheckBox.IsChecked = _owner.OverlayCenterOnPlayer;
        _suppressOverlayCenterRefresh = false;

        _suppressNumpadMapHotkeysRefresh = true;
        EnableNumpadMapHotkeysCheckBox.IsChecked = _owner.NumpadMapHotkeysEnabled;
        _suppressNumpadMapHotkeysRefresh = false;

        _suppressNumpadPanStepRefresh = true;
        NumpadPanStepSlider.Value = _owner.NumpadMapPanStepPixels;
        NumpadPanStepValueText.Text = $"{_owner.NumpadMapPanStepPixels} px";
        _suppressNumpadPanStepRefresh = false;

        CheckForUpdatesOnStartupCheckBox.IsChecked = _owner.CheckForUpdatesOnStartup;

        AboutProductText.Text = AppInfo.ProductName;
        AboutVersionText.Text = $"Версия {AppInfo.VersionLabel} (RU)";
        AboutDescriptionText.Text = AppInfo.AboutDescription;
        AboutDataCreditText.Text = AppInfo.DataCredit;
        AboutDisclaimerText.Text = AppInfo.Disclaimer;
        UpdateStatusText.Text = "";
        ShowLastMapDataRefresh();
    }

    private void ShowLastMapDataRefresh()
    {
        MapDataRefreshResult? last = _owner.LastMapDataRefresh;
        if (last == null || !last.Succeeded || string.IsNullOrWhiteSpace(last.Message))
        {
            MapDataRefreshStatusText.Text = "Используются встроенные данные до обновления.";
            MapDataRefreshStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTextMutedBrush");
            return;
        }

        MapDataRefreshStatusText.Text = last.Message.ToUpperInvariant();
        MapDataRefreshStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTerminalGreenBrush");
    }

    private void UpdateResolutionTextBoxesFromPreset(string preset)
    {
        (int width, int height) = ScreenshotResolutionHelper.ParsePreset(preset);
        ResolutionWidthTextBox.Text = width > 0 ? width.ToString(CultureInfo.InvariantCulture) : string.Empty;
        ResolutionHeightTextBox.Text = height > 0 ? height.ToString(CultureInfo.InvariantCulture) : string.Empty;
    }

    private void BrowseScreenshotFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_owner.PromptForScreenshotFolder())
            ScreenshotFolderText.Text = _owner.ScreenshotFolderPath;
    }

    private void OpenScreenshotFolder_Click(object sender, RoutedEventArgs e)
    {
        _owner.OpenScreenshotFolder();
    }

    private void ScreenshotParsingCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (_isLoadingSettings)
            return;

        _owner.ApplyScreenshotParsingEnabled(ScreenshotParsingCheckBox.IsChecked == true);
    }

    private void GameResolutionComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppressResolutionRefresh)
            return;

        if (GameResolutionComboBox.SelectedItem is not ComboBoxItem item)
            return;

        string preset = item.Tag as string ?? "auto";
        _owner.ApplyGameResolutionPreset(preset);
        UpdateResolutionTextBoxesFromPreset(preset);
    }

    private void SetCustomResolution_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(ResolutionWidthTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int width) ||
            !int.TryParse(ResolutionHeightTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int height) ||
            width < 640 || height < 480)
        {
            MessageBox.Show(
                this,
                "Введите корректное разрешение (минимум 640 × 480).",
                "Неверное разрешение",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        string preset = $"{width}x{height}";
        _owner.ApplyGameResolutionPreset(preset);

        _suppressResolutionRefresh = true;

        bool matched = false;
        foreach (ComboBoxItem item in GameResolutionComboBox.Items.OfType<ComboBoxItem>())
        {
            if (string.Equals(item.Tag as string, preset, StringComparison.OrdinalIgnoreCase))
            {
                GameResolutionComboBox.SelectedItem = item;
                matched = true;
                break;
            }
        }

        if (!matched)
            GameResolutionComboBox.SelectedIndex = -1;

        _suppressResolutionRefresh = false;

        MessageBox.Show(
            this,
            $"Разрешение игры: {width} × {height}.",
            "Разрешение изменено",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void OverlayOpacitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_suppressOverlayOpacityRefresh || _isLoadingSettings || OverlayOpacityValueText == null)
            return;

        double percent = Math.Round(e.NewValue);
        OverlayOpacityValueText.Text = $"{percent:0}%";
        _owner.ApplyOverlayDefaultOpacityPercent(percent);
    }

    private void OverlayCenterOnPlayerCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (_isLoadingSettings || _suppressOverlayCenterRefresh)
            return;

        _owner.ApplyOverlayCenterOnPlayer(OverlayCenterOnPlayerCheckBox.IsChecked == true);
    }

    private void CheckForUpdatesOnStartupCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (_isLoadingSettings)
            return;

        _owner.ApplyCheckForUpdatesOnStartup(CheckForUpdatesOnStartupCheckBox.IsChecked == true);
    }

    private void EnableNumpadMapHotkeysCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        if (_isLoadingSettings || _suppressNumpadMapHotkeysRefresh)
            return;

        _owner.ApplyNumpadMapHotkeysEnabled(EnableNumpadMapHotkeysCheckBox.IsChecked == true);
    }

    private void NumpadPanStepSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_isLoadingSettings || _suppressNumpadPanStepRefresh || NumpadPanStepValueText == null)
            return;

        int panStep = (int)Math.Round(e.NewValue);
        NumpadPanStepValueText.Text = $"{panStep} px";
        _owner.ApplyNumpadMapPanStepPixels(panStep);
    }

    private async void RefreshMapData_Click(object sender, RoutedEventArgs e)
    {
        RefreshMapDataButton.IsEnabled = false;
        MapDataRefreshStatusText.Text = "CHECKING…";
        MapDataRefreshStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTextMutedBrush");

        try
        {
            var progress = new Progress<string>(status =>
            {
                MapDataRefreshStatusText.Text = status.ToUpperInvariant();
            });

            MapDataRefreshResult result = await _owner.RefreshMapDataFromTarkovDevAsync(progress);

            MapDataRefreshStatusText.Text = result.Message.ToUpperInvariant();
            MapDataRefreshStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTerminalGreenBrush");
        }
        catch (Exception ex)
        {
            MapDataRefreshStatusText.Text = "ОШИБКА ОБНОВЛЕНИЯ";
            MapDataRefreshStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTerminalRedBrush");
            MessageBox.Show(
                this,
                "Не удалось обновить данные карт с json.tarkov.dev.\n\n" + ex.Message,
                "Ошибка обновления карт",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            RefreshMapDataButton.IsEnabled = true;
        }
    }

    private void ClearRaidExfilHighlights_Click(object sender, RoutedEventArgs e)
    {
        _owner.ClearRaidExfilHighlights();
        MessageBox.Show(
            this,
            "Подсветка выходов текущей карты сброшена.",
            "Подсветка выходов",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void DeleteAllScreenshots_Click(object sender, RoutedEventArgs e)
    {
        string folder = _owner.ScreenshotFolderPath;

        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            MessageBox.Show(
                this,
                "Папка скриншотов не задана или не существует.",
                "Удаление скриншотов",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        string[] screenshots = Directory.GetFiles(folder, "*.png");
        if (screenshots.Length == 0)
        {
            MessageBox.Show(
                this,
                "В папке нет PNG-скриншотов.",
                "Удаление скриншотов",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        MessageBoxResult confirm = MessageBox.Show(
            this,
            $"Безвозвратно удалить скриншоты ({screenshots.Length}) из:\n{folder}",
            "Удалить все скриншоты",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);

        if (confirm != MessageBoxResult.Yes)
            return;

        int deleted = _owner.DeleteAllScreenshots();
        MessageBox.Show(
            this,
            $"Удалено скриншотов: {deleted}.",
            "Удаление скриншотов",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private async void CheckForUpdates_Click(object sender, RoutedEventArgs e)
    {
        CheckForUpdatesButton.IsEnabled = false;
        UpdateStatusText.Text = "CHECKING…";
        UpdateStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTextMutedBrush");

        try
        {
            AppUpdateCheckResult result = await AppUpdateService.CheckForUpdatesAsync();

            if (!result.Succeeded)
            {
                UpdateStatusText.Text = result.Message;
                UpdateStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTerminalRedBrush");
                MessageBox.Show(this, result.Message, "Проверка обновлений", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!result.UpdateAvailable)
            {
                UpdateStatusText.Text = result.Message;
                UpdateStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTerminalGreenBrush");
                MessageBox.Show(this, result.Message, "Установлена актуальная версия", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            UpdateStatusText.Text = result.Message;
            UpdateStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalAmberBrightBrush");

            MessageBoxResult install = MessageBox.Show(
                this,
                $"{result.Message}\n\nУстановить {result.LatestVersion}? Оригинальное обновление может заменить русскую версию.\nПрограмма перезапустится.",
                "Доступно обновление",
                MessageBoxButton.YesNo,
                MessageBoxImage.Information);

            if (install != MessageBoxResult.Yes)
                return;

            UpdateStatusText.Text = "DOWNLOADING…";
            var progress = new Progress<string>(status => UpdateStatusText.Text = status.ToUpperInvariant());
            AppUpdateFlowOutcome outcome = await AppUpdateFlow.DownloadAndRestartAsync(this, result, progress);

            if (outcome == AppUpdateFlowOutcome.Installing)
            {
                UpdateStatusText.Text = "INSTALLING…";
                UpdateStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTerminalGreenBrush");
            }
            else
            {
                UpdateStatusText.Text = "ОБНОВЛЕНИЕ НЕ УСТАНОВЛЕНО";
                UpdateStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTerminalRedBrush");
            }
        }
        catch (Exception ex)
        {
            UpdateStatusText.Text = "ОШИБКА ПРОВЕРКИ";
            UpdateStatusText.Foreground = (System.Windows.Media.Brush)FindResource("TacticalTerminalRedBrush");
            MessageBox.Show(this, ex.Message, "Ошибка проверки обновлений", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            CheckForUpdatesButton.IsEnabled = true;
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
