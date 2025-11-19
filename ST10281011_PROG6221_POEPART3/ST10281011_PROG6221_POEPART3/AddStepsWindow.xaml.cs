//  ST10281011 Akhilesh Parshotam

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
using System.Windows.Shapes;

namespace ST10281011_PROG6221_POEPART3
{
    /// <summary>
    /// Interaction logic for AddStepsWindow.xaml
    /// </summary>
    public partial class AddStepsWindow : Window
    {
        private int stepCount;

        public List<string> Steps { get; private set; }
        private List<TextBox> stepTextBoxes;
        public AddStepsWindow(int stepCount)
        {
            InitializeComponent();
            this.stepCount = stepCount;
            Steps = new List<string>();
            this.stepTextBoxes = new List<TextBox>();
            GenerateStepInputs();
        }

        // Generates input fields for each step
        private void GenerateStepInputs()
        {
            for (int i = 0; i < stepCount; i++)
            {
                AddStepControl(i + 1);
            }
        }

        // Adds a control for a single step
        private void AddStepControl(int stepNumber)
        {
            var stackPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 5, 0, 5) };
            var textBlock = new TextBlock { Text = $"Step {stepNumber}:", Width = 80, VerticalAlignment = VerticalAlignment.Center, FontSize = 19, FontFamily = new FontFamily("Arial") };
            var textBox = new TextBox { Name = $"StepTextBox{stepNumber}", Height = 29, Width = 600, FontSize = 19, FontFamily = new FontFamily("Arial") };

            var textBoxBorder = new Border
            {
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(2),
                Child = textBox
            };

            stackPanel.Children.Add(textBlock);
            stackPanel.Children.Add(textBoxBorder);
            StepsPanel.Children.Add(stackPanel);

            stepTextBoxes.Add(textBox);
        }

        // Handles the event when the Save button is clicked
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            bool stepsValid = true;
            int count = stepTextBoxes.Count;

            for (int i = 0; i < count; i++)
            {
                var textBox = stepTextBoxes[i];

                if (string.IsNullOrWhiteSpace(textBox.Text.Trim()))
                {
                    stepsValid = false;
                    break;
                }

                Steps.Add(textBox.Text.Trim());
            }

            if (!stepsValid)
            {
                MessageBox.Show("Please fill in all steps.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            MessageBox.Show("Steps added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            this.DialogResult = true;
            this.Close();
        }

        // Handles the event when the Cancel button is clicked
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}
//ST10281011 Akhilesh Parshotam