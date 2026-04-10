using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using IrisVanHerpenCMS.Models;
using IrisVanHerpenCMS.Services;

namespace IrisVanHerpenCMS.Views
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<Dress> _dresses = new();

        public MainWindow()
        {
            InitializeComponent();
            ConfigureForUserRole();
            LoadDresses();
        }

        private void ConfigureForUserRole()
        {
            bool isAdmin = App.CurrentUser?.Role == UserRole.Admin;

            AdminButtonsPanel.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;
            SelectAllPanel.Visibility = isAdmin ? Visibility.Visible : Visibility.Collapsed;

            // Hide checkbox column for visitors
            if (!isAdmin && DressesDataGrid.Columns.Count > 0)
                DressesDataGrid.Columns[0].Visibility = Visibility.Collapsed;

            CurrentUserLabel.Text = $"{App.CurrentUser?.Username?.ToUpper()} — {App.CurrentUser?.Role.ToString().ToUpper()}";
        }

        private void LoadDresses()
        {
            var list = DataService.LoadDresses();
            _dresses = new ObservableCollection<Dress>(list);
            DressesDataGrid.ItemsSource = _dresses;
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            int total = _dresses.Count;
            int selected = 0;
            foreach (var d in _dresses) if (d.IsSelected) selected++;

            StatusText.Text = total == 0 ? "Archive is empty." : $"Showing {total} dress{(total != 1 ? "es" : "")} in the archive.";
            CountText.Text = selected > 0 ? $"{selected} selected" : "";
            EmptyStateText.Visibility = total == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 1) DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            App.CurrentUser = null;
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Wait;
            var addWindow = new AddEditDressWindow(null);
            Mouse.OverrideCursor = null;
            if (addWindow.ShowDialog() == true)
            {
                LoadDresses();
                StatusText.Text = "Dress added successfully.";
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var toDelete = _dresses.Where(d => d.IsSelected).ToList();
            if (toDelete.Count == 0)
            {
                MessageBox.Show(
                    "No dresses are selected for deletion.\nUse the checkboxes to select dresses.",
                    "No Selection",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete {toDelete.Count} selected dress{(toDelete.Count != 1 ? "es" : "")}?\n\nThis action cannot be undone.",
                "Confirm Deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            foreach (var dress in toDelete)
            {
                if (!string.IsNullOrEmpty(dress.RtfFilePath))
                    DataService.DeleteRtfFile(dress.RtfFilePath);
                _dresses.Remove(dress);
            }

            DataService.SaveDresses(_dresses.ToList());
            SelectAllCheckBox.IsChecked = false;

            MessageBox.Show(
                $"Successfully deleted {toDelete.Count} dress{(toDelete.Count != 1 ? "es" : "")} from the archive.",
                "Deletion Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            UpdateStatus();
        }

        private void DressHyperlink_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Hyperlink link && link.Tag is Dress dress)
            {
                if (App.CurrentUser?.Role == UserRole.Admin)
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    var editWindow = new AddEditDressWindow(dress);
                    Mouse.OverrideCursor = null;
                    if (editWindow.ShowDialog() == true)
                    {
                        LoadDresses();
                        StatusText.Text = "Dress updated successfully.";
                    }
                }
                else
                {
                    Mouse.OverrideCursor = Cursors.Wait;
                    var detailWindow = new DressDetailWindow(dress);
                    Mouse.OverrideCursor = null;
                    detailWindow.ShowDialog();
                }
            }
        }

        private void DressesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateStatus();
        }

        private void SelectAllCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            foreach (var dress in _dresses)
                dress.IsSelected = true;
            UpdateStatus();
        }

        private void SelectAllCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            foreach (var dress in _dresses)
                dress.IsSelected = false;
            UpdateStatus();
        }
    }
}
