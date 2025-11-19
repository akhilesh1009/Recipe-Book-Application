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
    /// Interaction logic for DisplayRecipieWindow.xaml
    /// </summary>
    public partial class DisplayRecipeWindow : Window
    {
        private List<Recipe> recipes;
        private Recipe originalRecipe;

        public DisplayRecipeWindow(List<Recipe> recipes)
        {
            InitializeComponent();
            this.recipes = recipes;
            LoadRecipes();        
        }

        // Loads the recipes into the combo box
        private void LoadRecipes()
        {
            cbRecipes.ItemsSource = recipes;
            cbRecipes.DisplayMemberPath = "Name"; 
        }

        // Handles the event when a recipe is selected from the combo box
        private void cbRecipes_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cbRecipes.SelectedItem is Recipe selectedRecipe)
            {
                originalRecipe = selectedRecipe;
                DisplayRecipeDetails(selectedRecipe);
            }
        }

        // Displays the details of the selected recipe
        private void DisplayRecipeDetails(Recipe recipe)
            {
            var recipeDetails = new StringBuilder();
            recipeDetails.AppendLine($"Recipe Name: {recipe.Name}");

            double totalCalories = 0;

            recipeDetails.AppendLine("\n\tIngredients:");
            for (int i = 0; i < recipe.Ingredients.Count; i++)
            {
                var ingredient = recipe.Ingredients[i];
                int ingredientTotalCalories = (int)(ingredient.Quantity * ingredient.Calories);
                totalCalories += ingredientTotalCalories;

                recipeDetails.AppendLine($"\t\t {ingredient.Quantity} {ingredient.UnitOfMeasure} of {ingredient.Name}, {ingredientTotalCalories} Calories, [Food Group: {ingredient.FoodGroup}]");
            }

            recipeDetails.AppendLine("\n\tSteps:");
           
            for (int i = 0; i < recipe.Steps.Count; i++)
            {
                recipeDetails.AppendLine($"\t\tStep {i + 1}: {recipe.Steps[i]}");
            }

            recipeDetails.AppendLine($"\nTotal Calories: {totalCalories}\n");
            if (totalCalories > 300)
            {
                recipeDetails.AppendLine("Warning: Total calories exceed 300!");
            }

            string CalorieMessage;

            if (totalCalories <= 300)
            {
                CalorieMessage = "This recipe is low in calories. It's suitable for a light meal or snack.";
            }
            else if (totalCalories <= 600)
            {
                CalorieMessage = "This recipe has a moderate calorie content. It's good for a balanced meal.";
            }
            else if (totalCalories <= 1000)
            {
                CalorieMessage = "This recipe is high in calories. It can provide a substantial amount of energy.";
            }
            else
            {
                CalorieMessage = "This recipe is very high in calories. Consume in smaller portions or by those with high energy needs.";
            }
            recipeDetails.AppendLine(CalorieMessage);

            tbRecipeDetails.Text = recipeDetails.ToString();
        }

        // Handles the event when the Scale button is clicked
        private void Scale_Click(object sender, RoutedEventArgs e)
        {
            if (originalRecipe == null)
            {
                MessageBox.Show("Please select a recipe first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (cbScalingFactor.SelectedItem is ComboBoxItem selectedItem && selectedItem.Content is string content)
            {
                if (double.TryParse(content, out double scaleFactor))
                {
                    foreach (var ingredient in originalRecipe.Ingredients)
                    {
                        ingredient.Quantity *= scaleFactor;
                    }               
                    DisplayRecipeDetails(originalRecipe);
                }
            }
            else
            {
                MessageBox.Show("Please select a scaling factor.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Handles the event when the Reset button is clicked
        private void ResetRecipe_Click(object sender, RoutedEventArgs e)
        {
            if (originalRecipe == null)
            {
                MessageBox.Show("Please select a recipe first.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            for (int i = 0; i < originalRecipe.Ingredients.Count; i++)
            {
                originalRecipe.Ingredients[i].ResetToOriginal();
            }

            DisplayRecipeDetails(originalRecipe);
            MessageBox.Show("Recipe reset successfully.", "Reset Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Handles the event when the Delete button is clicked
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (cbRecipes.SelectedItem is Recipe selectedRecipe)
            {
                MessageBoxResult result = MessageBox.Show($"Are you sure you want to delete the recipe: {selectedRecipe.Name}?",
                                                          "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    recipes.Remove(selectedRecipe);
                    tbRecipeDetails.Text = string.Empty;

                    cbRecipes.ItemsSource = null;
                    cbRecipes.ItemsSource = recipes;
                    cbRecipes.DisplayMemberPath = "Name";

                    MessageBox.Show("Recipe deleted successfully.", "Delete Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a recipe to delete.", "No Recipe Selected", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Handles the event when the Back button is clicked
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        } 
    }
}
// ST10281011 Akhilesh Parshotam