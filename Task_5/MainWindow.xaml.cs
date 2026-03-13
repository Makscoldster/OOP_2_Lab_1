using System;
using System.Windows;
using System.Windows.Media;

namespace Task_5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool isRandomColor = false;
        Random randomColor = new Random();
        public MainWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            InitializeComponent();
        }

        void ChangeTransparency()
        {
            
            this.Opacity = this.Opacity == 1.0 ? 0.5 : 1.0;
        }

        void ChangeBackground()
        {
            if (!isRandomColor)
            {
                byte r = (byte)randomColor.Next(256);
                byte g = (byte)randomColor.Next(256);
                byte b = (byte)randomColor.Next(256);

                this.Background = new SolidColorBrush(Color.FromRgb(r, g, b));
                isRandomColor = true;
            }
            else
            {
                this.Background = SystemColors.ControlBrush;
                isRandomColor = false;
            }
        }
        void HelloWorld()
        {
            MessageBox.Show("Привіт світ!!!");
        }

        private void btnSuperMega_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Я супермегакнопка,\nі цього мене не позбавиш!");
        }

        private void btnTransparency_Click(object sender, RoutedEventArgs e) => ChangeTransparency();
        private void btnColor_Click(object sender, RoutedEventArgs e) => ChangeBackground();
        private void btnHelloWorld_Click(object sender, RoutedEventArgs e) => HelloWorld();


        private void CheckBoxColor_Checked(object sender, RoutedEventArgs e) => btnSuperMega.Click += btnColor_Click;
        private void CheckBoxColor_Unchecked(object sender, RoutedEventArgs e) => btnSuperMega.Click -= btnColor_Click;

        private void CheckBoxTransparency_Checked(object sender, RoutedEventArgs e) => btnSuperMega.Click += btnTransparency_Click;
        private void CheckBoxTransparency_Unchecked(object sender, RoutedEventArgs e) => btnSuperMega.Click -= btnTransparency_Click;

        private void CheckBoxHelloWorld_Checked(object sender, RoutedEventArgs e) => btnSuperMega.Click += btnHelloWorld_Click;
        private void CheckBoxHelloWorld_Unchecked(object sender, RoutedEventArgs e) => btnSuperMega.Click -= btnHelloWorld_Click;

    }
}