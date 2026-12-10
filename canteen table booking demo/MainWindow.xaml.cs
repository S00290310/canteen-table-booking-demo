using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace canteen_table_booking_demo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Window1 win1 = new Window1();
        Window2 win2 = new Window2();
        Window main = Application.Current.MainWindow;

        List<admin> admins = new List<admin>();
        List<user> users = new List<user>();

        public MainWindow()
        {
            InitializeComponent();
            Application.Current.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            admins.Add(new admin("admin1","12345"));
            users.Add(new user("leo", "98765"));
        }

        private void Loginbutton(object sender, RoutedEventArgs e)
        {
            foreach(admin a in admins)
            {
                if(a.check(emailinput.Text,passwordinput.Text) == true)
                {
                    globalinfo.currentuser = a;
                    win1.ShowDialog();
                }
            }

            foreach(user a in users)
            {
                if(a.check(emailinput.Text,passwordinput.Text))
                {
                    globalinfo.currentuser = a;
                    win2.ShowDialog();
                }
            }
        }
    }
}