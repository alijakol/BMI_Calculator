using BMI_Calculator.Models;
using BMI_Calculator.PageModels;

namespace BMI_Calculator.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}