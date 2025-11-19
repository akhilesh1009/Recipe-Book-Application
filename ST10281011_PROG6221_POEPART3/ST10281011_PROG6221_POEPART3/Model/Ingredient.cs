//ST10281011 Akhilesh Parshotam

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ST10281011_PROG6221_POEPART3.Model
{
    public class Ingredient
    {
        public string Name { get; set; }
        public double Quantity { get; set; }
        public string UnitOfMeasure { get; set; }
        public double Calories { get; set; }
        public string FoodGroup { get; set; }

        public double OriginalValue;

        // Constructor to initialize the Ingredient object
        public Ingredient(string Name, double Quantity, string UnitOfMeasure, double Calories, string FoodGroup)
        {
            this.Name = Name;
            this.Quantity = Quantity;
            this.UnitOfMeasure = UnitOfMeasure;
            this.Calories = Calories;
            this.FoodGroup = FoodGroup;
            OriginalValue = Quantity;
        }

        public void ResetToOriginal()
        {
            Quantity = OriginalValue;
        }
    }
}
//ST10281011 Akhilesh Parshotam