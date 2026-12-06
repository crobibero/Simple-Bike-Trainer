using Avalonia.Controls.Templates;
using Avalonia.Controls;
using SimpleBikeTrainer.Desktop.ViewModels;
using SimpleBikeTrainer.Desktop.Views;
using SimpleBikeTrainer.Desktop.Views.Phone;

namespace SimpleBikeTrainer.Desktop;

/// <summary>Maps each page's view model to its view; with <see cref="Phone"/>, to its phone view where it has one.</summary>
public sealed class ViewLocator : IDataTemplate
{
    /// <summary>A screen too small for the pages' desktop layout, such as a phone's.</summary>
    public bool Phone { get; init; }

    public Control? Build(object? param) => Phone ? BuildPhone(param) : BuildDesktop(param);

    private static Control BuildDesktop(object? param) => param switch
    {
        HomeViewModel => new HomeView(),
        RideViewModel => new RideView(),
        SummaryViewModel => new SummaryView(),
        SettingsViewModel => new SettingsView(),
        DevicesViewModel => new DevicesView(),
        HistoryViewModel => new HistoryView(),
        CalibrationViewModel => new CalibrationView(),
        _ => new TextBlock { Text = $"No view for {param?.GetType().Name}" },
    };

    // Settings and calibration lay themselves out in one column on a narrow screen.
    private static Control BuildPhone(object? param) => param switch
    {
        HomeViewModel => new PhoneHomeView(),
        RideViewModel => new PhoneRideView(),
        SummaryViewModel => new PhoneSummaryView(),
        DevicesViewModel => new PhoneDevicesView(),
        HistoryViewModel => new PhoneHistoryView(),
        _ => BuildDesktop(param),
    };

    public bool Match(object? data) => data is ViewModelBase;
}
