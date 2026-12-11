using System;
using System.Collections.Generic;
using System.Windows;

namespace TaskMaster
{
    public partial class MainWindow : Window
    {
        private List<TaskItem> tasks;
        private int nextId = 1;

        public MainWindow()
        {
            InitializeComponent();


            tasks = TaskStorage.Load();

            if (tasks.Count == 0)
            {
                TaskStorage.Save(tasks);
            }

            UpdateList();
        }

        private void UpdateList()
        {
            TaskListBox.ItemsSource = null;
            TaskListBox.ItemsSource = tasks;
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название задачи!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (DeadlinePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату дедлайна!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newTask = new TaskItem
            {
                Id = nextId++,
                Title = TitleTextBox.Text,
                Description = DescTextBox.Text,
                Deadline = DeadlinePicker.SelectedDate.Value,
                Status = (StatusComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem).Content.ToString()
            };

            tasks.Add(newTask);

            TaskStorage.Save(tasks);

            UpdateList();

            TitleTextBox.Text = "";
            DescTextBox.Text = "";
            DeadlinePicker.SelectedDate = null;
            StatusComboBox.SelectedIndex = 0;
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (TaskListBox.SelectedItem is TaskItem selectedTask)
            {
                tasks.Remove(selectedTask);

                TaskStorage.Save(tasks);

                UpdateList();
            }
            else
            {
                MessageBox.Show("Выберите задачу для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}