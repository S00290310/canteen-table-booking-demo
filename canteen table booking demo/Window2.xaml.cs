using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace canteen_table_booking_demo
{
    /// <summary>
    /// Interaction logic for Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        int tables;

        public Window2()
        {
            InitializeComponent();
            hellouser.Text = $"Hello {globalinfo.currentuser.Getusername()} what table do you want to book?";
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book large table 1?";
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book large table 2?";
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book large table 3?";
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book large table 4?";
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("This table has been booked by another student");
            sure.Text = string.Empty;
        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book large table 6?";
        }

        private void Button_Click_6(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("This table has been booked by another student");
            sure.Text = string.Empty;
        }

        private void Button_Click_7(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 1?";
        }

        private void Button_Click_8(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 2?";
        }

        private void Button_Click_9(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 3?";
        }

        private void Button_Click_10(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 4?";
        }

        private void Button_Click_11(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 5?";
        }

        private void Button_Click_12(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("This table has been booked by another student");
            sure.Text = string.Empty;
        }

        private void Button_Click_13(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 7?";
        }

        private void Button_Click_14(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 8?";
        }

        private void Button_Click_15(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 9?";
        }

        private void Button_Click_16(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 10?";
        }

        private void Button_Click_17(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("This table has been booked by another student");
            sure.Text = string.Empty;
        }

        private void Button_Click_18(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 12?";
        }

        private void Button_Click_19(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 13?";
        }

        private void Button_Click_20(object sender, RoutedEventArgs e)
        {
            sure.Text = "Book small table 14?";
        }

        private void Button_Click_21(object sender, RoutedEventArgs e)
        {
            if(sure.Text != string.Empty)
            {
                tables++;
                tableslist.Items.Insert(tableslist.Items.Count, $"Booked Table {tables}");
            }
        }
    }
}
