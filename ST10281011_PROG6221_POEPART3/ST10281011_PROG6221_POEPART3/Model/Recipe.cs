//ST10281011 Akhilesh Parshotam

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace ST10281011_PROG6221_POEPART3.Model
{
    public class Recipe
    {
        public string Name { get; set; }
        public List<Ingredient> Ingredients { get; set; }
        public List<string> Steps { get; set; }

        // Constructor to initialize a new recipe with a given name
        public Recipe(string recipeName)
        {
            Name = recipeName;
            Ingredients = new List<Ingredient>();
            Steps = new List<string>();
        }

        // Method to add an ingredient to the recipe
        public void AddIngredient(string ingredientName, double quantity, string unitOfMeasure, double calories, string foodGroup)
        {
            Ingredients.Add(new Ingredient(ingredientName, quantity, unitOfMeasure, calories, foodGroup));
        }

        // Method to add a step to the recipe
        public void AddStep(string step)
        {
            Steps.Add(step);
        }

        // Method to print the recipe details
        public void PrintRecipe()
        {
            Console.WriteLine($"Recipe: {Name}");

            Console.WriteLine("\nIngredients:");
            foreach (var ingredient in Ingredients)
            {
                Console.WriteLine($"- {ingredient.Name} ({ingredient.Quantity} {ingredient.UnitOfMeasure}), Calories: {ingredient.Calories}, Food Group: {ingredient.FoodGroup}");
            }

            Console.WriteLine("\nSteps:");
            for (int i = 0; i < Steps.Count; i++)
            {
                Console.WriteLine($"- Step {i + 1}: {Steps[i]}");
            }
        }
    }
}
//ST10281011 Akhilesh Parshotam
