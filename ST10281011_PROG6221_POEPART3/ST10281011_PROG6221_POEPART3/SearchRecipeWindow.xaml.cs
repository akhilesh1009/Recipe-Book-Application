//  ST10281011 Akhilesh Parshotam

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
    /// Interaction logic for SearchRecipeWindow.xaml
    /// </summary>
    public partial class SearchRecipeWindow : Window
    {
        private List<Recipe> recipes; 

        public SearchRecipeWindow(List<Recipe> recipes)
        {
            InitializeComponent();
            this.recipes = recipes;
        }

        // Handles the event when the Search button is clicked
        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            string ingredientNameFilter = txtIngredientName.Text.ToLower().Trim();
            string foodGroupFilter = cbFoodGroup.SelectedItem is ComboBoxItem foodGroupItem ? foodGroupItem.Content.ToString() : null;
            string calorieRangeFilter = cbCalorieRange.SelectedItem is ComboBoxItem calorieRangeItem ? calorieRangeItem.Content.ToString() : null;

            List<Recipe> filteredRecipes = recipes.Where(recipe =>
            {
                bool matchesIngredient = string.IsNullOrEmpty(ingredientNameFilter) ||
                                          recipe.Ingredients.Any(ingredient => ingredient.Name.ToLower().Contains(ingredientNameFilter));

                bool matchesFoodGroup = string.IsNullOrEmpty(foodGroupFilter) ||
                                         recipe.Ingredients.Any(ingredient => ingredient.FoodGroup.Equals(foodGroupFilter, StringComparison.OrdinalIgnoreCase));

                bool matchesCalorieRange = true;
                if (!string.IsNullOrEmpty(calorieRangeFilter))
                {
                    int totalCalories = recipe.Ingredients.Sum(ingredient => (int)(ingredient.Quantity * ingredient.Calories));
                    string[] rangeParts = calorieRangeFilter.Split('-');
                    if (rangeParts.Length == 2 && int.TryParse(rangeParts[0].Trim(), out int minCalories) && int.TryParse(rangeParts[1].Trim(), out int maxCalories))
                    {
                        matchesCalorieRange = totalCalories >= minCalories && totalCalories <= maxCalories;
                    }
                }

                return matchesIngredient && matchesFoodGroup && matchesCalorieRange;
            }).ToList();

            if (filteredRecipes.Count == 0)
            {
                tbSearchResults.Text = "No recipes match the search criteria.";
            }
            else
            {
                DisplaySearchResults(filteredRecipes);
            }
        }

        // Displays the search results
        private void DisplaySearchResults(List<Recipe> filteredRecipes)
        {
            StringBuilder sb = new StringBuilder();
            for (int recipeIndex = 0; recipeIndex < filteredRecipes.Count; recipeIndex++)
            {
                var recipe = filteredRecipes[recipeIndex];
                sb.AppendLine($"Recipe: {recipe.Name}\n");

                double totalCalories = 0; 

                sb.AppendLine("\tIngredients:");
                for (int ingredientIndex = 0; ingredientIndex < recipe.Ingredients.Count; ingredientIndex++)
                {
                    var ingredient = recipe.Ingredients[ingredientIndex];
                    int ingredientTotalCalories = (int)(ingredient.Quantity * ingredient.Calories); 
                    totalCalories += ingredientTotalCalories; 

                    sb.AppendLine($"\t\t  {ingredient.Quantity} {ingredient.UnitOfMeasure} of {ingredient.Name}, {ingredient.Calories} Calories, [Food Group: {ingredient.FoodGroup}]");
                }
                sb.AppendLine("\tSteps:");

                for (int i = 0; i < recipe.Steps.Count; i++)
                {
                    sb.AppendLine($"\t\tStep {i + 1}: {recipe.Steps[i]}");
                }

                sb.AppendLine($"\nTotal Calories: {totalCalories}\n");
                if (totalCalories > 300)
                {
                    sb.AppendLine("Warning: Total calories exceed 300!");
                }

                string calorieMessage;

                if (totalCalories <= 300)
                {
                    calorieMessage = "This recipe is low in calories. It's suitable for a light meal or snack.";
                }
                else if (totalCalories <= 600)
                {
                    calorieMessage = "This recipe has a moderate calorie content. It's good for a balanced meal.";
                }
                else if (totalCalories <= 1000)
                {
                    calorieMessage = "This recipe is high in calories. It can provide a substantial amount of energy.";
                }
                else
                {
                    calorieMessage = "This recipe is very high in calories. Consume in smaller portions or by those with high energy needs.";
                }

                sb.AppendLine($"{calorieMessage}");
                sb.AppendLine("\n---------------------------------------------------\n");
            }

            tbSearchResults.Text = sb.ToString();
        }

        // Handles the event when the Clear Filter button is clicked
        private void BtnClearFilter_Click(object sender, RoutedEventArgs e)
        {

            txtIngredientName.Text = string.Empty;

 
            if (cbFoodGroup.Items.Count > 0)
            {
                cbFoodGroup.SelectedIndex = -1; 
            }

     
            if (cbCalorieRange.Items.Count > 0)
            {
                cbCalorieRange.SelectedIndex = -1; 
            }

            tbSearchResults.Text = string.Empty;
        }

        // Handles the event when the Back button is clicked
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
// ST10281011 Akhilesh Parshotam