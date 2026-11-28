using Overload_Sosnina.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace Overload_Sosnina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private StudentsRepo repo = new StudentsRepo();


        public MainWindow()
        {
            InitializeComponent();

            UpdateListBox();
        }

        private void UpdateListBox()
        {
            lbStudents.Items.Clear();
            foreach (var name in repo.GetNames())
            {
                lbStudents.Items.Add(name);
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string name = txtAddName.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите ФИО");
                return;
            }

            if (repo.GetNames().Contains(name))
            {
                MessageBox.Show("Такой студент уже есть в списке");
                return;
            }

            repo.AddName(name);

            UpdateListBox();

            txtAddName.Clear();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            repo.Clear();
            UpdateListBox();
            txtResult.Text = "";
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (lbStudents.SelectedItem == null)
            {
                MessageBox.Show("Выберите студента для удаления");
                return;
            }

            string selectedName = lbStudents.SelectedItem.ToString();

            repo.RemoveName(selectedName);

            UpdateListBox();
        }

        private void Print_Click(object sender, RoutedEventArgs e)
        {
            string sep = txtSeparator.Text;

            string rez;
            string met;

            if (txtMax.Text != "0" && txtMax.Text != "")
            {
                int max;
                try
                {
                    max = Convert.ToInt32(txtMax.Text);
                }
                catch
                {
                    MessageBox.Show("Введите число");
                    return;
                }
                rez = repo.PrintNames(sep, max);
                met = "PrintNames(string separator, int maxCount)";
            }

            else if (chkSort.IsChecked == true && chkReverse.IsChecked == true)
            {
                rez = repo.PrintNames(sep, true, true);
                met = "PrintNames(string separator, bool sort, bool reverse)";
            }

            else if (chkSort.IsChecked == true)
            {
                rez = repo.PrintNames(sep, true);
                met = "PrintNames(string separator, bool sort)";
            }

            else
            {
                rez = repo.PrintNames(sep);
                met = "PrintNames(string separator)";
            }
            txtResult.Text = rez + "\n\n\n Вызван метод: " + met;
        }

        private void CbSeparators_Selection(object sender, SelectionChangedEventArgs e)
        {
            if (cbSeparators.SelectedItem is ComboBoxItem item)
            {
                string content = item.Content.ToString();

                if (content == " (пробел)")
                    content = " ";
                else if (content == " (перенос)")
                    content = Environment.NewLine;

                txtSeparator.Text = content;
            }
        }

        

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string path = @"D:\3 курс\МДК 01.01 Ощепков\st.txt";
            repo.PrintNames(", ", path);
            MessageBox.Show("Сохранено");
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            string path = @"D:\3 курс\МДК 01.01 Ощепков\st.txt";
            repo.FromFile(path);
            UpdateListBox();
            MessageBox.Show("Открыто");
        }

        private void TxtSearch(object sender, TextChangedEventArgs e)
        {
            string text = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(text))
            {
                txtResult.Text = "";
                return;
            }

            var allSt = repo.GetNames();
            string result = "Результаты поиска: \n";

            foreach (string st in allSt)
            {
                if (st.ToLower().Contains(text))
                    result += st;
            }
            txtResult.Text = result;
        }
    }
}
