using System.IO;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using IrisVanHerpenCMS.Models;
using IrisVanHerpenCMS.Services;

namespace IrisVanHerpenCMS.Views
{
    public partial class DressDetailWindow : Window
    {
        public DressDetailWindow(Dress dress)
        {
            InitializeComponent();
            PopulateDressData(dress);
        }

        private void PopulateDressData(Dress dress)
        {
            Title = $"Iris Van Herpen — {dress.Name}";
            NameText.Text = dress.Name;
            CollectionText.Text = dress.Collection.ToUpper();
            PriceText.Text = $"€ {dress.Price:N0}";
            DateText.Text = dress.DateAdded.ToString("MMMM dd, yyyy", System.Globalization.CultureInfo.InvariantCulture);

            // Load image
            if (!string.IsNullOrEmpty(dress.ImagePath))
            {
                try
                {
                    string fullPath = DataService.GetAbsolutePath(dress.ImagePath);
                    if (File.Exists(fullPath))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new System.Uri(fullPath, System.UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        DressImage.Source = bitmap;
                    }
                }
                catch { }
            }

            // Load RTF description
            if (!string.IsNullOrEmpty(dress.RtfFilePath))
            {
                string fullRtfPath = DataService.GetAbsolutePath(dress.RtfFilePath);
                if (File.Exists(fullRtfPath))
                {
                    try
                    {
                        var doc = new FlowDocument
                        {
                            Foreground = DescriptionDocument.Foreground,
                            FontFamily = DescriptionDocument.FontFamily,
                            FontSize = DescriptionDocument.FontSize,
                            PagePadding = DescriptionDocument.PagePadding
                        };

                        using var stream = new FileStream(fullRtfPath, FileMode.Open);
                        var range = new TextRange(doc.ContentStart, doc.ContentEnd);
                        range.Load(stream, DataFormats.Rtf);

                        DescriptionViewer.Document = doc;
                    }
                    catch { }
                }
            }
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 1) DragMove();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
