namespace zadaniemaui;

public partial class MainPage : ContentPage

{

    private const string NazwaPliku = "dane_uzytkownika.txt";

    public MainPage()

    {

        InitializeComponent();

    }

  

    private async void OnZapiszDane(object sender, EventArgs e)

    {

        string tekstDoZapisu = Poletekstowe.Text ?? string.Empty;

     

        if (string.IsNullOrWhiteSpace(tekstDoZapisu))

        {

            await DisplayAlert("Informacja", "Wpisz jakiś tekst, aby go zapisać.", "OK");

            return;

        }

       

        string sciezkaPliku = Path.Combine(FileSystem.AppDataDirectory, NazwaPliku);

        try

        {

         

            await File.WriteAllTextAsync(sciezkaPliku, tekstDoZapisu);


            await DisplayAlert(

                "Sukces",

                $"Dane zapisane pomyślnie w:\n{sciezkaPliku}",

                "OK");

        }


        catch (Exception ex)

        {


            await DisplayAlert(

                "Błąd Zapisu",

                $"Wystąpił problem podczas zapisywania danych. Szczegóły: {ex.Message}",

                "OK");

        }

    }

}
