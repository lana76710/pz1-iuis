using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace IrisVanHerpenCMS.Models
{
    [XmlRoot("Dress")]
    public class Dress : INotifyPropertyChanged
    {
        private string _id = string.Empty;
        private string _name = string.Empty;
        private string _collection = string.Empty;
        private decimal _price;
        private string _imagePath = string.Empty;
        private string _rtfFilePath = string.Empty;
        private DateTime _dateAdded;
        private bool _isSelected;

        [XmlElement("Id")]
        public string Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(nameof(Id)); }
        }

        [XmlElement("Name")]
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        [XmlElement("Collection")]
        public string Collection
        {
            get => _collection;
            set { _collection = value; OnPropertyChanged(nameof(Collection)); }
        }

        [XmlElement("Price")]
        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(nameof(Price)); }
        }

        [XmlElement("ImagePath")]
        public string ImagePath
        {
            get => _imagePath;
            set { _imagePath = value; OnPropertyChanged(nameof(ImagePath)); }
        }

        [XmlElement("RtfFilePath")]
        public string RtfFilePath
        {
            get => _rtfFilePath;
            set { _rtfFilePath = value; OnPropertyChanged(nameof(RtfFilePath)); }
        }

        [XmlElement("DateAdded")]
        public DateTime DateAdded
        {
            get => _dateAdded;
            set { _dateAdded = value; OnPropertyChanged(nameof(DateAdded)); }
        }

        [XmlIgnore]
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(nameof(IsSelected)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
