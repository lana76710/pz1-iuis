using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using IrisVanHerpenCMS.Models;
using IrisVanHerpenCMS.Services;
using Microsoft.Win32;

namespace IrisVanHerpenCMS.Views
{
    public record ColorItem(string Name, SolidColorBrush Brush);

    public partial class AddEditDressWindow : Window
    {
        private readonly Dress? _editingDress;
        private readonly bool _isEditMode;
        private bool _suppressSelectionChanged = false;

        public AddEditDressWindow(Dress? dress)
        {
            InitializeComponent();

            _editingDress = dress;
            _isEditMode = dress != null;

            WindowTitleText.Text = _isEditMode ? "EDIT DRESS" : "ADD DRESS";
            SaveButton.Content = _isEditMode ? "SAVE CHANGES" : "SAVE DRESS";

            InitializeFontFamilies();
            InitializeFontSizes();
            InitializeColors();

            if (_isEditMode)
                LoadDressData();
        }

        private void InitializeFontFamilies()
        {
            var fonts = Fonts.SystemFontFamilies
                .OrderBy(f => f.Source)
                .ToList();
            FontFamilyComboBox.ItemsSource = fonts;
            FontFamilyComboBox.SelectedItem = fonts.FirstOrDefault(f => f.Source == "Segoe UI");
        }

        private void InitializeFontSizes()
        {
            var sizes = new[] { 8, 9, 10, 11, 12, 13, 14, 16, 18, 20, 22, 24, 28, 32, 36, 48, 72 };
            FontSizeComboBox.ItemsSource = sizes;
            FontSizeComboBox.SelectedItem = 14;
        }

        private void InitializeColors()
        {
            var colors = typeof(Colors).GetProperties(BindingFlags.Static | BindingFlags.Public)
                .Select(p => new ColorItem(p.Name, new SolidColorBrush((Color)p.GetValue(null)!)))
                .OrderBy(c => c.Name)
                .ToList();

            TextColorComboBox.ItemsSource = colors;
            TextColorComboBox.SelectedItem = colors.FirstOrDefault(c => c.Name == "White")
                                             ?? colors.FirstOrDefault(c => c.Name == "Black");
        }

        private void LoadDressData()
        {
            if (_editingDress == null) return;

            NameTextBox.Text = _editingDress.Name;
            CollectionTextBox.Text = _editingDress.Collection;
            PriceTextBox.Text = _editingDress.Price.ToString("G", System.Globalization.CultureInfo.InvariantCulture);
            ImagePathTextBox.Text = _editingDress.ImagePath;
            RtfPathTextBox.Text = _editingDress.RtfFilePath;

            // Load image preview
            if (!string.IsNullOrEmpty(_editingDress.ImagePath))
                ShowImagePreview(DataService.GetAbsolutePath(_editingDress.ImagePath));

            // Load RTF content
            if (!string.IsNullOrEmpty(_editingDress.RtfFilePath))
            {
                string fullRtfPath = DataService.GetAbsolutePath(_editingDress.RtfFilePath);
                if (File.Exists(fullRtfPath))
                {
                    try
                    {
                        using var stream = new FileStream(fullRtfPath, FileMode.Open);
                        var range = new TextRange(DescriptionRichTextBox.Document.ContentStart,
                                                  DescriptionRichTextBox.Document.ContentEnd);
                        range.Load(stream, DataFormats.Rtf);
                    }
                    catch { }
                }
            }

            UpdateWordCount();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 1) DragMove();
        }

        private void BrowseImageButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Dress Image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff;*.webp|All Files|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                ImagePathTextBox.Text = dialog.FileName;
                ShowImagePreview(dialog.FileName);
                ImageError.Visibility = Visibility.Collapsed;
            }
        }

        private void ShowImagePreview(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(path, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    ImagePreview.Source = bitmap;
                    ImagePreview.Visibility = Visibility.Visible;
                    ImagePreviewPlaceholder.Visibility = Visibility.Collapsed;
                }
            }
            catch
            {
                ImagePreview.Visibility = Visibility.Collapsed;
                ImagePreviewPlaceholder.Visibility = Visibility.Visible;
            }
        }

        // ===================== Validation =====================

        private bool ValidateAll()
        {
            bool valid = true;

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                NameError.Text = "Dress name is required.";
                NameError.Visibility = Visibility.Visible;
                valid = false;
            }
            else NameError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(CollectionTextBox.Text))
            {
                CollectionError.Text = "Collection name is required.";
                CollectionError.Visibility = Visibility.Visible;
                valid = false;
            }
            else CollectionError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(PriceTextBox.Text))
            {
                PriceError.Text = "Price is required.";
                PriceError.Visibility = Visibility.Visible;
                valid = false;
            }
            else if (!decimal.TryParse(PriceTextBox.Text.Trim(),
                         System.Globalization.NumberStyles.Any,
                         System.Globalization.CultureInfo.InvariantCulture,
                         out decimal parsedPrice) || parsedPrice < 0)
            {
                PriceError.Text = "Price must be a valid positive number.";
                PriceError.Visibility = Visibility.Visible;
                valid = false;
            }
            else PriceError.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(ImagePathTextBox.Text))
            {
                ImageError.Text = "Dress image is required. Use the Browse button.";
                ImageError.Visibility = Visibility.Visible;
                valid = false;
            }
            else ImageError.Visibility = Visibility.Collapsed;

            var descText = new TextRange(
                DescriptionRichTextBox.Document.ContentStart,
                DescriptionRichTextBox.Document.ContentEnd).Text;

            if (string.IsNullOrWhiteSpace(descText))
            {
                DescriptionError.Text = "Description is required. Enter some text in the editor.";
                DescriptionError.Visibility = Visibility.Visible;
                valid = false;
            }
            else DescriptionError.Visibility = Visibility.Collapsed;

            return valid;
        }

        private void NameTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NameTextBox.Text))
                NameError.Visibility = Visibility.Collapsed;
        }

        private void CollectionTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(CollectionTextBox.Text))
                CollectionError.Visibility = Visibility.Collapsed;
        }

        private void PriceTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (decimal.TryParse(PriceTextBox.Text.Trim(),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal val) && val >= 0)
                PriceError.Visibility = Visibility.Collapsed;
        }

        // ===================== Save =====================

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAll()) return;

            Mouse.OverrideCursor = Cursors.Wait;

            try
            {
                decimal.TryParse(PriceTextBox.Text.Trim(),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal price);

                var dresses = DataService.LoadDresses();

                if (_isEditMode && _editingDress != null)
                {
                    var existing = dresses.FirstOrDefault(d => d.Id == _editingDress.Id);
                    if (existing != null)
                    {
                        existing.Name = NameTextBox.Text.Trim();
                        existing.Collection = CollectionTextBox.Text.Trim();
                        existing.Price = price;

                        // Copy image to Data/images if it's a new path
                        string imagePath = SaveImageFile(ImagePathTextBox.Text);
                        existing.ImagePath = imagePath;

                        // Save RTF
                        string rtfPath = string.IsNullOrEmpty(existing.RtfFilePath)
                            ? DataService.CreateRtfFile(existing.Id)
                            : existing.RtfFilePath;
                        SaveRtfContent(rtfPath);
                        existing.RtfFilePath = rtfPath;
                    }
                }
                else
                {
                    string id = Guid.NewGuid().ToString("N")[..12];
                    string imagePath = SaveImageFile(ImagePathTextBox.Text);
                    string rtfPath = DataService.CreateRtfFile(id);
                    SaveRtfContent(rtfPath);

                    var newDress = new Dress
                    {
                        Id = id,
                        Name = NameTextBox.Text.Trim(),
                        Collection = CollectionTextBox.Text.Trim(),
                        Price = price,
                        ImagePath = imagePath,
                        RtfFilePath = rtfPath,
                        DateAdded = DateTime.UtcNow
                    };
                    dresses.Add(newDress);
                }

                DataService.SaveDresses(dresses);
                Mouse.OverrideCursor = null;

                MessageBox.Show(
                    _isEditMode ? "Dress updated successfully." : "New dress added to the archive.",
                    _isEditMode ? "Update Complete" : "Dress Added",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                Mouse.OverrideCursor = null;
                MessageBox.Show($"An error occurred while saving: {ex.Message}",
                    "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string SaveImageFile(string sourcePath)
        {
            // If image is already inside the app Data folder, return relative path
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            if (sourcePath.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase))
                return DataService.GetRelativePath(sourcePath);

            // Copy to Data/images
            string ext = Path.GetExtension(sourcePath);
            string destFileName = Guid.NewGuid().ToString("N")[..12] + ext;
            string destPath = Path.Combine(DataService.ImagesFolder, destFileName);
            File.Copy(sourcePath, destPath, overwrite: true);
            return DataService.GetRelativePath(destPath);
        }

        private void SaveRtfContent(string relativePath)
        {
            string fullPath = DataService.GetAbsolutePath(relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            using var stream = new FileStream(fullPath, FileMode.Create);
            var range = new TextRange(DescriptionRichTextBox.Document.ContentStart,
                                      DescriptionRichTextBox.Document.ContentEnd);
            range.Save(stream, DataFormats.Rtf);
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // ===================== RichTextBox editor =====================

        private void DescriptionRichTextBox_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_suppressSelectionChanged) return;
            UpdateFormatButtons();
        }

        private void UpdateFormatButtons()
        {
            _suppressSelectionChanged = true;
            try
            {
                var sel = DescriptionRichTextBox.Selection;

                // Bold
                var boldValue = sel.GetPropertyValue(TextElement.FontWeightProperty);
                BoldButton.IsChecked = boldValue != DependencyProperty.UnsetValue
                    && (FontWeight)boldValue == FontWeights.Bold;

                // Italic
                var italicValue = sel.GetPropertyValue(TextElement.FontStyleProperty);
                ItalicButton.IsChecked = italicValue != DependencyProperty.UnsetValue
                    && (FontStyle)italicValue == FontStyles.Italic;

                // Underline
                var decorations = sel.GetPropertyValue(Inline.TextDecorationsProperty);
                UnderlineButton.IsChecked = decorations != DependencyProperty.UnsetValue
                    && decorations is TextDecorationCollection dc
                    && dc.Any(d => d.Location == TextDecorationLocation.Underline);

                // Font family
                var fontFamilyValue = sel.GetPropertyValue(TextElement.FontFamilyProperty);
                if (fontFamilyValue != DependencyProperty.UnsetValue && fontFamilyValue is FontFamily ff)
                {
                    var match = (FontFamilyComboBox.ItemsSource as IEnumerable<FontFamily>)?
                        .FirstOrDefault(f => f.Source == ff.Source);
                    if (match != null) FontFamilyComboBox.SelectedItem = match;
                }

                // Font size
                var fontSizeValue = sel.GetPropertyValue(TextElement.FontSizeProperty);
                if (fontSizeValue != DependencyProperty.UnsetValue)
                {
                    int size = (int)(double)fontSizeValue;
                    if (FontSizeComboBox.Items.Contains(size))
                        FontSizeComboBox.SelectedItem = size;
                }
            }
            finally
            {
                _suppressSelectionChanged = false;
            }
        }

        private void BoldButton_Click(object sender, RoutedEventArgs e)
        {
            DescriptionRichTextBox.Selection.ApplyPropertyValue(
                TextElement.FontWeightProperty,
                BoldButton.IsChecked == true ? FontWeights.Bold : FontWeights.Normal);
            DescriptionRichTextBox.Focus();
        }

        private void ItalicButton_Click(object sender, RoutedEventArgs e)
        {
            DescriptionRichTextBox.Selection.ApplyPropertyValue(
                TextElement.FontStyleProperty,
                ItalicButton.IsChecked == true ? FontStyles.Italic : FontStyles.Normal);
            DescriptionRichTextBox.Focus();
        }

        private void UnderlineButton_Click(object sender, RoutedEventArgs e)
        {
            if (UnderlineButton.IsChecked == true)
                DescriptionRichTextBox.Selection.ApplyPropertyValue(
                    Inline.TextDecorationsProperty, TextDecorations.Underline);
            else
                DescriptionRichTextBox.Selection.ApplyPropertyValue(
                    Inline.TextDecorationsProperty, null);
            DescriptionRichTextBox.Focus();
        }

        private void FontFamilyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppressSelectionChanged) return;
            if (FontFamilyComboBox.SelectedItem is FontFamily ff)
            {
                DescriptionRichTextBox.Selection.ApplyPropertyValue(
                    TextElement.FontFamilyProperty, ff);
                DescriptionRichTextBox.Focus();
            }
        }

        private void FontSizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppressSelectionChanged) return;
            if (FontSizeComboBox.SelectedItem is int size)
            {
                DescriptionRichTextBox.Selection.ApplyPropertyValue(
                    TextElement.FontSizeProperty, (double)size);
                DescriptionRichTextBox.Focus();
            }
        }

        private void TextColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_suppressSelectionChanged) return;
            if (TextColorComboBox.SelectedItem is ColorItem colorItem)
            {
                DescriptionRichTextBox.Selection.ApplyPropertyValue(
                    TextElement.ForegroundProperty, colorItem.Brush);
                DescriptionRichTextBox.Focus();
            }
        }

        private void DescriptionRichTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateWordCount();
            var descText = new TextRange(
                DescriptionRichTextBox.Document.ContentStart,
                DescriptionRichTextBox.Document.ContentEnd).Text;
            if (!string.IsNullOrWhiteSpace(descText))
                DescriptionError.Visibility = Visibility.Collapsed;
        }

        private void UpdateWordCount()
        {
            var text = new TextRange(
                DescriptionRichTextBox.Document.ContentStart,
                DescriptionRichTextBox.Document.ContentEnd).Text;
            int wordCount = string.IsNullOrWhiteSpace(text)
                ? 0
                : text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            WordCountLabel.Text = $"{wordCount} word{(wordCount != 1 ? "s" : "")}";
        }
    }
}
