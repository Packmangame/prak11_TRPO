using prak7_romanov.Classes;
using System.Configuration;
using System.Data;
using System.Windows;

namespace prak7_romanov
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static string CurrentTheme { get; set; } = "/Styles/Themes/MaterialDesign/LightTheme.xaml";
    }

}
