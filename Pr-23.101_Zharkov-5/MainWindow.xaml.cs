using Pr_23._101_Zharkov_5.Entity;
using System;
using System.Linq;
using System.Windows;


namespace Pr_23._101_Zharkov_5
{
    public partial class MainWindow : Window
    {
        // Инициализация контекста базы данных
        private Entities context = new Entities();

        public MainWindow()
        {
            InitializeComponent();
        }

        // Обработчик кнопки поиска
        private void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            // Обработка исключений для предотвращения вылета программы
            try
            {
                string searchText = SearchTextBox.Text.Trim();
                var query = context.Teachers.AsQueryable();

                // Поиск по фамилии
                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(t => t.LastName.Contains(searchText));
                }

                // Сортировка по выбранному параметру
                if (SortComboBox.SelectedIndex == 0)
                {
                    query = query.OrderByDescending(t => t.FirstName);
                }
                else if (SortComboBox.SelectedIndex == 1)
                {
                    query = query.OrderBy(t => t.Speciality.Title);
                }

                var resultList = query.ToList();

                // Проверка на отсутствие результатов поиска
                if (resultList.Count == 0)
                {
                    MessageBox.Show("По заданным параметрам ничего не найдено.", "Результат поиска", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData.ItemsSource = null;
                }
                else
                {
                    // Загрузка данных в таблицу
                    LoadData.ItemsSource = resultList;
                }
            }
            catch (Exception ex)
            {
                // Вывод сообщения при ошибке
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}