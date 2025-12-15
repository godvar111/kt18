using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace кт18
{
    public partial class MainWindow : Window
    {
        public int score = 0;
        public int voprnomer = 0;

        string[] questions = {
            "Столица Франции?",
            "Сколько будет 5 * 3?",
            "Какой язык используется в WPF?",
            "мяу мяу гав гав рау рау...?",
            "маленький серинький на слона похож",
            "правильный ответ 1 клянусь",
            "хочу пить",
            "хочу есть",
            "спасите",
            "какой айфон вышел в этом году",
            "собака друг...",
            "вы робот?",
            "сих и тео 1000-7",
            "сколько в метре сантиметров",
            "сколько хромосом у человека?"
        };

        string[,] otveti = {
            { "Париж", "Берлин", "Лондон", "Рим" },
            { "10", "12", "15", "20" },
            { "C#", "Java", "Python", "C++" },
            { "мяу", "рау", "гав", "генг" },
            { "мышь", "слоненок", "тень слона", "слон" },
            { "1", "2", "3", "4" },
            { "пицца", "щавуха", "бургер", "вода" },
            { "липтон", "вода", "кола", "бургер" },
            { "спасаю", "ок", "ща", "нит" },
            { "14", "15", "16", "17" },
            { "Париж", "Берлин", "человека", "друг" },
            { "может быть", "хз", "нет", "да" },
            { "токийский гуль", "человек бензопила", "наруто", "саске" },
            { "10", "50", "100", "1" },
            { "что это?", "47", "23", "46" },
        };

        public int pravotveti = 0;

        public MainWindow()
        {
            InitializeComponent();
            vibor.Visibility = Visibility.Collapsed;
            ShowQuestion();
        }

        void ShowQuestion()
        {
            txtQuestion.Text = questions[voprnomer];

            if (voprnomer < 10)
            {

                cnopca1.Content = otveti[voprnomer, 0];
                cnopca2.Content = otveti[voprnomer, 1];
                cnopca3.Content = otveti[voprnomer, 2];
                cnopca4.Content = otveti[voprnomer, 3];

                if (voprnomer == 0) pravotveti = 0;
                if (voprnomer == 1) pravotveti = 2;
                if (voprnomer == 2) pravotveti = 0;
                if (voprnomer == 3) pravotveti = 3;
                if (voprnomer == 4) pravotveti = 1;
                if (voprnomer == 5) pravotveti = 0;
                if (voprnomer == 6) pravotveti = 3;
                if (voprnomer == 7) pravotveti = 3;
                if (voprnomer == 8) pravotveti = 0;
                if (voprnomer == 9) pravotveti = 3;
            }
            else
            {
                cnopca1.Visibility = Visibility.Collapsed;
                cnopca2.Visibility = Visibility.Collapsed;
                cnopca3.Visibility = Visibility.Collapsed;
                cnopca4.Visibility = Visibility.Collapsed;
                vibor.Visibility = Visibility.Visible;
                vibor.Items.Clear();
                vibor.Items.Add(otveti[voprnomer, 0]);
                vibor.Items.Add(otveti[voprnomer, 1]);
                vibor.Items.Add(otveti[voprnomer, 2]);
                vibor.Items.Add(otveti[voprnomer, 3]);
                if (voprnomer == 10) pravotveti = 2;
                if (voprnomer == 11) pravotveti = 2;
                if (voprnomer == 12) pravotveti = 0;
                if (voprnomer == 13) pravotveti = 2;
                if (voprnomer == 14) pravotveti = 3;
            }
            cnopca1.IsChecked = cnopca2.IsChecked = cnopca3.IsChecked = cnopca4.IsChecked = false;
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (voprnomer<10) {
                int selected = -1;

                if (cnopca1.IsChecked == true) selected = 0;
                if (cnopca2.IsChecked == true) selected = 1;
                if (cnopca3.IsChecked == true) selected = 2;
                if (cnopca4.IsChecked == true) selected = 3;

                if (selected == -1)
                {
                    MessageBox.Show("Выберите ответ!");
                    return;
                }

                if (selected == pravotveti)
                {
                    score++;
                    voprnomer++;
                }
                else
                {
                    voprnomer++;
                }
                if (voprnomer == 15)
                {
                    txscore.Text = "Ваш результат: " + score;
                    return;
                }
                else
                {
                    ShowQuestion();
                }
            }
            else
            {
                int selected = -1;
                if (vibor.SelectedIndex == -1)
                {
                    MessageBox.Show("Выберите ответ из списка!");
                    return;
                }
                selected = vibor.SelectedIndex;
                if (selected == pravotveti)
                {
                    score++;
                    voprnomer++;
                }
                else
                {
                    voprnomer++;
                }
                if (voprnomer == 15)
                {
                    txscore.Text = "Ваш результат: " + score;
                    return;
                }
                else
                {
                    ShowQuestion();
                }
            }
        
        }
    }
}