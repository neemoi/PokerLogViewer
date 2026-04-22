using PokerLogViewer.Infrastructure;
using PokerLogViewer.Models;
using PokerLogViewer.Services;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;

namespace PokerLogViewer.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly JsonParser _parser = new();

        public ObservableCollection<PokerHand> Hands { get; } = new();
        public ObservableCollection<string> Tables { get; } = new();
        public ObservableCollection<PokerHand> HandsFiltered { get; } = new();

        private string _folderPath;
        public string FolderPath
        {
            get => _folderPath;
            set => Set(ref _folderPath, value);
        }

        private string _status = "Готово";
        public string Status
        {
            get => _status;
            set => Set(ref _status, value);
        }

        private string _selectedTable;
        public string SelectedTable
        {
            get => _selectedTable;
            set
            {
                if (Set(ref _selectedTable, value))
                    LoadHandsForTable();
            }
        }

        private PokerHand _selectedHand;
        public PokerHand SelectedHand
        {
            get => _selectedHand;
            set
            {
                if (Set(ref _selectedHand, value))
                {
                    OnPropertyChanged(nameof(PlayersText));
                    OnPropertyChanged(nameof(WinnersText));
                }
            }
        }

        public string PlayersText =>
            SelectedHand == null ? "" : string.Join(", ", SelectedHand.Players);

        public string WinnersText =>
            SelectedHand == null ? "" : string.Join(", ", SelectedHand.Winners);

        public RelayCommand SelectFolderCommand { get; }
        public RelayCommand StartScanCommand { get; }

        public MainViewModel()
        {
            SelectFolderCommand = new RelayCommand(SelectFolder);
            StartScanCommand = new RelayCommand(StartScan);
        }

        private void SelectFolder()
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog();

            if (dialog.ShowDialog() == true)
            {
                FolderPath = dialog.FolderName;
            }
        }

        private void StartScan()
        {
            if (string.IsNullOrWhiteSpace(FolderPath))
            {
                Status = "Папка не выбрана";
                return;
            }

            Hands.Clear();
            Tables.Clear();
            HandsFiltered.Clear();

            Status = "Сканирование...";

            new Thread(() =>
            {
                try
                {
                    var files = Directory.GetFiles(FolderPath, "*.json", SearchOption.AllDirectories);

                    var existing = new HashSet<long>();

                    int skipped = 0;

                    foreach (var file in files)
                    {
                        var hands = _parser.Parse(file);

                        if (hands == null || hands.Count == 0)
                        {
                            skipped++;
                            continue;
                        }

                        foreach (var hand in hands)
                        {
                            Application.Current.Dispatcher.Invoke(() =>
                            {
                                if (existing.Add(hand.HandID))
                                    Hands.Add(hand);
                            });
                        }
                    }

                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        foreach (var table in Hands.Select(x => x.TableName).Distinct().OrderBy(x => x))
                        {
                            Tables.Add(table);
                        }

                        Status = $"Готово ({files.Length} файлов, пропущено: {skipped})";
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

        private void LoadHandsForTable()
        {
            HandsFiltered.Clear();

            if (string.IsNullOrWhiteSpace(SelectedTable))
                return;

            foreach (var hand in Hands.Where(x => x.TableName == SelectedTable))
            {
                HandsFiltered.Add(hand);
            }
        }
    }
}