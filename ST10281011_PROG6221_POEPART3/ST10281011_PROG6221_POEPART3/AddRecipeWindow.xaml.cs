// ST10281011 Akhilesh Parshotam

using ST10281011_PROG6221_POEPART3.Model;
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
    /// Interaction logic for AddRecipeWindow.xaml
    /// </summary>
    public partial class AddRecipeWindow : Window
    {
        public Recipe NewRecipe { get; private set; }
        private int ingredientCount;
        private int currentIngredientIndex;
        private int stepCount;

        public AddRecipeWindow()
        {
            InitializeComponent();
        }

        // Handles the event when the Add Ingredients button is clicked
        private void AddIngredients_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtIngredientCount.Text.Trim(), out ingredientCount) || ingredientCount <= 0)
            {
                MessageBox.Show("Please enter a valid number of ingredients.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            currentIngredientIndex = 0;
            if (NewRecipe == null)
            {
                NewRecipe = new Recipe(txtRecipeName.Text.Trim());
            }

            AddIngredient();
        }

        // Adds a new ingredient to the recipe
        private void AddIngredient()
        {
            if (currentIngredientIndex < ingredientCount)
            {
                AddIngridentsWindow ingredientEntryWindow = new AddIngridentsWindow();
                ingredientEntryWindow.Owner = this;
                ingredientEntryWindow.Closed += IngredientEntryWindow_Closed;
                ingredientEntryWindow.ShowDialog();
            }
        }

        // Handles the event when the ingredient entry window is closed
        private void IngredientEntryWindow_Closed(object sender, EventArgs e)
        {
            currentIngredientIndex++;
            if (currentIngredientIndex < ingredientCount)
            {
                AddIngredient();
            }
        }

        // Handles the event when the Add Steps button is clicked
        private void AddSteps_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtStepCount.Text.Trim(), out int stepCount) || stepCount <= 0)
            {
                MessageBox.Show("Please enter a valid number of steps.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            AddStepsWindow addStepsWindow = new AddStepsWindow(stepCount);
            if (addStepsWindow.ShowDialog() == true)
            {
                for (int i = 0; i < addStepsWindow.Steps.Count; i++)
                {
                    NewRecipe.AddStep(addStepsWindow.Steps[i]);
                }
            }
        }

        // Handles the event when the Next button is clicked
        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRecipeName.Text.Trim()))
            {
                MessageBox.Show("Please enter a name for the recipe.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(txtIngredientCount.Text.Trim(), out ingredientCount) || ingredientCount <= 0)
            {
                MessageBox.Show("Please enter a valid number of ingredients.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!int.TryParse(txtStepCount.Text.Trim(), out stepCount) || stepCount <= 0)
            {
                MessageBox.Show("Please enter a valid number of steps.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (NewRecipe == null || NewRecipe.Ingredients.Count < ingredientCount)
            {
                MessageBox.Show("Please add the ingredient details before proceeding.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (NewRecipe.Steps.Count == 0)
            {
                MessageBox.Show("Please add steps to the recipe before proceeding.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MainWindow.Recipes.Add(NewRecipe);

            MessageBox.Show("Recipe added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }

        // Handles the event when the Back button is clicked
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
// ST10281011 Akhilesh Parshotam