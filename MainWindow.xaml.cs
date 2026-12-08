using System;
using System.Windows;
using System.Windows.Controls;

namespace DynamicElements
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            string type = TypeTextBox.Text.Trim().ToUpper();

            if (!double.TryParse(XTextBox.Text, out double x) ||
                !double.TryParse(YTextBox.Text, out double y))
            {
                MessageBox.Show("Введите правильные координаты.");
                return;
            }

            if (x < 0 || y < 0 ||
                x > MainCanvas.ActualWidth ||
                y > MainCanvas.ActualHeight)
            {
                MessageBox.Show("Указанные координаты выходят за пределы рабочей области.");
                return;
            }

            Control element;

            if (type == "К")
            {
                Button button = new Button();
                button.Content = "Новая кнопка";
                button.Width = 120;
                button.Height = 35;
                element = button;
            }
            else if (type == "П")
            {
                TextBox textBox = new TextBox();
                textBox.Text = "Новое поле";
                textBox.Width = 130;
                textBox.Height = 30;
                element = textBox;
            }
            else if (type == "М")
            {
                Label label = new Label();
                label.Content = "Новая метка";
                label.Width = 120;
                label.Height = 30;
                element = label;
            }
            else
            {
                MessageBox.Show("Введите К, П или М.");
                return;
            }

            Canvas.SetLeft(element, x);
            Canvas.SetTop(element, y);

            MainCanvas.Children.Add(element);
        }
    }
}