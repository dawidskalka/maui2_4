namespace maui2_4;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (double.TryParse(heightEntry.Text, out double wzrostWCm) &&
            double.TryParse(weightEntry.Text, out double waga))
        {
            double heightInMeters = wzrostWCm / 100.0;
            double bmi = waga / (heightInMeters * heightInMeters);
            double bmiRounded = Math.Round(bmi, 2);

            resultLabel.Text = bmiRounded.ToString();

            if (bmiRounded < 18.5)
            {
                interpretationLabel.Text = "Niedowaga";
                resultLabel.TextColor = Microsoft.Maui.Graphics.Colors.Orange;
            }
            else if (bmiRounded >= 18.5 && bmiRounded <= 24.9)
            {
                interpretationLabel.Text = "Waga prawidłowa";
                resultLabel.TextColor = Microsoft.Maui.Graphics.Colors.Green;
            }
            else if (bmiRounded >= 25 && bmiRounded <= 29.9)
            {
                interpretationLabel.Text = "Nadwaga";
                resultLabel.TextColor = Microsoft.Maui.Graphics.Colors.Orange;
            }
            else
            {
                interpretationLabel.Text = "Otyłość";
                resultLabel.TextColor = Microsoft.Maui.Graphics.Colors.Red;
            }
        }
        else
        {
            interpretationLabel.Text = "Wprowadź poprawne dane numeryczne!";
            resultLabel.Text = "";
        }
    }
}