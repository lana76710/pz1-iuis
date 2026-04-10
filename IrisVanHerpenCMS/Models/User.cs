using System.Xml.Serialization;

namespace IrisVanHerpenCMS.Models
{
    [XmlRoot("User")]
    public class User
    {
        [XmlElement("Username")]
        public string Username { get; set; } = string.Empty;

        [XmlElement("Password")]
        public string Password { get; set; } = string.Empty;

        [XmlElement("Role")]
        public UserRole Role { get; set; }
    }
}
