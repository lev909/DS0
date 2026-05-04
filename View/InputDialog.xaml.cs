using System.Windows;

namespace DS0
{
    public partial class InputDialog : Window
    {
        public string Answer { get; private set; }

        public InputDialog(string title, string prompt, string defaultValue = "")
        {
            InitializeComponent();
            Title = title;
            PromptText.Text = prompt;
            AnswerBox.Text = defaultValue;
            AnswerBox.Focus();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            Answer = AnswerBox.Text;
            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}