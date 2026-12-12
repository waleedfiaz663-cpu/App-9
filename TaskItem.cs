using System.Windows;

namespace Question1_WPFControls
{
    public class TaskItem : DependencyObject
    {
        public string Title { get; set; }
        public string Category { get; set; }

       
        public static readonly DependencyProperty IsUrgentProperty =
            DependencyProperty.Register(
                nameof(IsUrgent),
                typeof(bool),
                typeof(TaskItem),
                new PropertyMetadata(false));

     
        public bool IsUrgent
        {
            get => (bool)GetValue(IsUrgentProperty);
            set => SetValue(IsUrgentProperty, value);
        }
    }
}