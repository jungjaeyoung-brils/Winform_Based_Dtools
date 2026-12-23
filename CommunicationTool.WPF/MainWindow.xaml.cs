using System;
using System.Collections.Specialized;
using System.Windows;
using CommunicationTool.WPF.ViewModels;
using System.Windows.Threading;

namespace CommunicationTool.WPF;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
        _viewModel.Logs.CollectionChanged += OnLogChanged;
    }

    private void OnLogChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add)
            return;

        Dispatcher.BeginInvoke(
        DispatcherPriority.Background,
        new Action(() =>
        {
            if (lstLog.Items.Count > 0)
            {
                lstLog.ScrollIntoView(
                    lstLog.Items[lstLog.Items.Count - 1]);
            }
        }));

    }

    protected override void OnClosed(EventArgs e)
    {
        _viewModel.Logs.CollectionChanged -= OnLogChanged;
        _viewModel.Dispose();
        base.OnClosed(e);
    }
}
