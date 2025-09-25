using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace bmi_calculator_app
{
    
    /// loqika
    
    public partial class MainWindow : Window
    {
        // konstruktor
        public MainWindow()
        {
            InitializeComponent(); // Инициализация XAML интерфейса
        }

        // metod vizivaem kogda najimaem calculate
        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // eto input informasii 
                int age = int.Parse(AgeTextBox.Text); // vozrast
                string gender = (GenderComboBox.SelectedItem as ComboBoxItem)?.Content.ToString(); // pol
                double heightCm = double.Parse(HeightTextBox.Text); // rost
                double weight = double.Parse(WeightTextBox.Text); // ves

                // mini proverka
                if (heightCm <= 0 || heightCm > 300 ||weight <= 0 || weight > 300 ||age <= 0 || age > 110)
                {
                    ResultTextBlock.Text = "Hey! Height and weight must be greater than zero!";
                    ResultTextBlock.Foreground = Brushes.Black;
                    return;
                }

                // metr to sm
                double height = heightCm / 100.0;

                // formula bmi
                double bmi = weight / (height * height);

                // kateqorii bmi
                string category = "";
                if (bmi < 18.5)
                    category = "Underweight. Eat a lot..";
                else if (bmi >= 18.5 && bmi < 25)
                    category = "Everything ok.. calm down..";
                else if (bmi >= 25 && bmi < 30)
                    category = "You're overweight!!!";
                else
                    category = "OMG!! Obesity";

                // menyayem svet ot resultata
                Brush color;
                if (bmi < 18.5)
                    color = Brushes.Orange;
                else if (bmi < 25)
                    color = Brushes.Green;
                else if (bmi < 30)
                    color = Brushes.Red;
                else
                    color = Brushes.DarkRed;

                // output rekemndasiy
                ResultTextBlock.Text = $" YOUR BMI: {bmi:F1}\n CATEGORY: {category}\n AGE: {age}, GENDER: {gender}";
                ResultTextBlock.Foreground = color;
            }
            catch
            {
                // Error esli input ne polniy
                ResultTextBlock.Text = " Come on man, write normal numbers!";
                ResultTextBlock.Foreground = Brushes.Black;
            }
        }
    }
}
