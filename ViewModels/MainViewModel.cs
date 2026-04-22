using PokerLogViewer.Models;
using PokerLogViewer.Services;
using System.Collections.ObjectModel;
using PokerLogViewer.Infrastructure;
using System.IO;
using System.Windows;

namespace PokerLogViewer.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly JsonParser _parser = new();

        public ObservableCollection<PokerHand> Hands { get; } = new();

        private string _status = "Готово";
        public string Status
        {
            get => _status;
            set => Set(ref _status, value);
        }

        public RelayCommand StartScanCommand { get; }

        public MainViewModel()
        {
            StartScanCommand = new RelayCommand(StartScan);
        }

        private void StartScan()
        {
            Hands.Clear();
            Status = "Сканирование...";

            new Thread(() =>
            {
                try
                {
                    var files = Directory.GetFiles(
                        Directory.GetCurrentDirectory(),
                        "*.json",
                        SearchOption.AllDirectories);

                    int processed = 0;

                    foreach (var file in files)
                    {
                        var hands = _parser.Parse(file);

                        foreach (var hand in hands)
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                Hands.Add(hand);
                            });
                        }

                        processed++;
                    }

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Status = $"Готово ({processed} файлов)";
                    });
                }
                catch (Exception ex)
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Status = $"Ошибка: {ex.Message}";
                    });
                }
            })
            { IsBackground = true }.Start();
        }
    }
}