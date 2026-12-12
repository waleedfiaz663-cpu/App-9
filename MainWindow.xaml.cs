using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace Question1_WPFControls
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<TaskItem> _tasks = new ObservableCollection<TaskItem>();

        public MainWindow()
        {
            InitializeComponent();
            lstTasks.ItemsSource = _tasks;

            
            _tasks.Add(new TaskItem { Title = "Complete Assignment 03", Category = "Assignment", IsUrgent = true });
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a task title.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedCategory = (cmbCategory.SelectedItem as ComboBoxItem)?.Content.ToString();

            var newTask = new TaskItem
            {
                Title = txtTitle.Text.Trim(),
                Category = selectedCategory,
                IsUrgent = chkUrgent.IsChecked == true
            };

            _tasks.Add(newTask);
            txtTitle.Clear();
            chkUrgent.IsChecked = false;
            lblStatus.Text = $"Added task: {newTask.Title}";
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (lstTasks.SelectedItem is TaskItem selected)
            {
                _tasks.Remove(selected);
                lblStatus.Text = $"Removed task: {selected.Title}";
            }
            else
            {
                MessageBox.Show("Select a task from the list first.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void LstTasks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstTasks.SelectedItem is TaskItem selected)
            {
                lblStatus.Text = $"Selected: {selected.Title} ({(selected.IsUrgent ? "Urgent" : "Normal")})";
            }
        }
    }
}