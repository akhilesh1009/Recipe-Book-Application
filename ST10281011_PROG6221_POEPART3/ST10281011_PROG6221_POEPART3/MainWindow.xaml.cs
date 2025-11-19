//ST10281011 Akhilesh Parshotam

using Microsoft.VisualBasic;
using ST10281011_PROG6221_POEPART3.Model;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ST10281011_PROG6221_POEPART3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static List<Recipe> Recipes { get; set; } = new List<Recipe>();

        public MainWindow()
        {
            InitializeComponent();
            
        }

        // Allow the user to add a new recipe
        private void AddRecipe_Click(object sender, RoutedEventArgs e)
        {
            AddRecipeWindow addRecipeWindow = new AddRecipeWindow();
            addRecipeWindow.ShowDialog();
        }

        // Opens the DisplayRecipeWindow to display the list of recipes
        private void DisplayRecipes_Click(object sender, RoutedEventArgs e)
        {
            DisplayRecipeWindow displayRecipesWindow = new DisplayRecipeWindow(Recipes);
            displayRecipesWindow.ShowDialog();
        }

        // Opens the SearchRecipeWindow to search for specific recipes
        private void SearchRecipe_Click(object sender, RoutedEventArgs e)
        {
            SearchRecipeWindow searchRecipeWindow = new SearchRecipeWindow(Recipes);
            searchRecipeWindow.ShowDialog();
        }

        // Closes the application
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }      
    }
}
//ST10281011 Akhilesh Parshotam