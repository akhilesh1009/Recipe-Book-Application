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
    /// Interaction logic for AddIngridents.xaml
    /// </summary>
    public partial class AddIngridentsWindow : Window
    {


        public AddIngridentsWindow()
        {
            InitializeComponent();
        }

        // Handles the event when the Add Ingredient button is clicked
        private void BtnAddIngredient_Click(object sender, RoutedEventArgs e)
        {          
            string ingredientName = txtIngredientName.Text.Trim();
            if (string.IsNullOrEmpty(ingredientName))
            {
                MessageBox.Show("Please enter ingredient name.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(txtQuantity.Text.Trim(), out double quantity))
            {
                MessageBox.Show("Please enter a valid quantity.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ComboBoxItem selectedUnit = cbUnit.SelectedItem as ComboBoxItem;
            string unit = selectedUnit?.Content.ToString();
            if (string.IsNullOrEmpty(unit))
            {
                MessageBox.Show("Please select a unit.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            ComboBoxItem selectedFoodGroup = cbFoodGroup.SelectedItem as ComboBoxItem;
            string foodGroup = selectedFoodGroup?.Content.ToString();
            if (string.IsNullOrEmpty(foodGroup))
            {
                MessageBox.Show("Please select a food group.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!double.TryParse(txtCalories.Text.Trim(), out double calories))
            {
                MessageBox.Show("Please enter valid calories.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Ingredient newIngredient = new Ingredient(ingredientName, quantity, unit, calories, foodGroup);
            ((AddRecipeWindow)this.Owner).NewRecipe.AddIngredient(ingredientName, quantity, unit, calories, foodGroup);

            MessageBox.Show("Ingredient successfully Added.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }

        // Handles the event when the Cancel button is clicked
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();

        }
    }
}
// ST10281011 Akhilesh Parshotam