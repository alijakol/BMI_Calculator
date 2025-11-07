namespace BMI_Calculator;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        ResultLabel.Text = string.Empty;
        CategoryLabel.Text = string.Empty;

        if (!double.TryParse(WeightEntry.Text, out double weightKg) || weightKg <= 0)
        {
            DisplayAlert("Invalid Input", "Please enter a valid weight in kilograms.", "OK");
            return;
        }

        if (!double.TryParse(HeightEntry.Text, out double heightCm) || heightCm <= 0)
        {
            DisplayAlert("Invalid Input", "Please enter a valid height in centimeters.", "OK");
            return;
        }

        double heightM = heightCm / 100.0;
        double bmi = weightKg / (heightM * heightM);
        double bmiRounded = Math.Round(bmi, 1);

        ResultLabel.Text = $"Your BMI: {bmiRounded}";
        CategoryLabel.Text = GetBMICategory(bmi);
    }

    private string GetBMICategory(double bmi)
    {
        if (bmi < 18.5)
            return "Status: Malnourished (Underweight)";
        else if (bmi < 25.0)
            return "Status: Healthy (Normal Weight)";
        else if (bmi < 30.0)
            return "Status: Overweight";
        else
            return "Status: Obese";
    }
}
