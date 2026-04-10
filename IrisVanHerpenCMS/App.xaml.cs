using System.Windows;
using IrisVanHerpenCMS.Models;

namespace IrisVanHerpenCMS
{
    public partial class App : Application
    {
        public static User? CurrentUser { get; set; }
    }
}
