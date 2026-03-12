using Microsoft.Maui.Controls;
using System;

namespace PopUpToo
{
    public partial class MainPage : ContentPage
    {
        string kasutajaNimi = "";
        Random rnd = new Random();

        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await Task.Delay(500);
            KysiNimi();
        }

        async void KysiNimi()
        {
            kasutajaNimi = await DisplayPromptAsync("Tere!", "Mis on sinu nimi?");

            if (string.IsNullOrEmpty(kasutajaNimi))
                kasutajaNimi = "Kasutaja";

            TervitusLbl.Text = "Tere, " + kasutajaNimi;
        }

        async void LihtneTest(object sender, EventArgs e)
        {
            int oiged = 0;

            for (int i = 0; i < 5; i++)
            {
                int a = rnd.Next(1, 11);
                int b = rnd.Next(1, 11);

                string vastus = await DisplayPromptAsync("Küsimus", $"{a} x {b} = ?");

                if (vastus == null)
                    return;

                if (!string.IsNullOrEmpty(vastus))
                {
                    try
                    {
                        int v = int.Parse(vastus);
                        if (v == a * b)
                            oiged++;
                    }
                    catch { }
                }
            }

            await DisplayAlert("Tulemus", $"Õigeid vastuseid: {oiged}/5", "OK");

            if (oiged >= 4)
            {
                bool edasi = await DisplayAlert("Tubli!", "Kas soovid teha raske testi?", "Jah", "Ei");
                if (edasi)
                    RaskeTest(sender, e);
            }
        }

        async void RaskeTest(object sender, EventArgs e)
        {
            int oiged = 0;

            for (int i = 0; i < 5; i++)
            {
                int a = rnd.Next(10, 101);
                int b = rnd.Next(10, 101);

                string vastus = await DisplayPromptAsync("Küsimus", $"{a} x {b} = ?");

                if (vastus == null) 
                    return;

                if (!string.IsNullOrEmpty(vastus))
                {
                    try
                    {
                        int v = int.Parse(vastus);
                        if (v == a * b)
                            oiged++;
                    }
                    catch { }
                }
            }

            await DisplayAlert("Tulemus", $"Õigeid vastuseid: {oiged}/5", "OK");

            if (oiged < 4)
            {
                bool uuesti = await DisplayAlert("Harjutame veel", "Kas soovid teha lihtsa testi?", "Jah", "Ei");
                if (uuesti)
                    LihtneTest(sender, e);
            }
        }

        //3 тест
        async void MinuTest(object sender, EventArgs e)
        {
            string minStr = await DisplayPromptAsync("Vahemik", "Sisesta minimaalne number:");
            string maxStr = await DisplayPromptAsync("Vahemik", "Sisesta maksimaalne number:");

            if (minStr == null || maxStr == null)
                return;

            int min, max;

            try
            {
                min = int.Parse(minStr);
                max = int.Parse(maxStr);
            }
            catch
            {
                await DisplayAlert("Viga", "Palun sisesta numbrid", "OK");
                return;
            }

            if (min > max)
            {
                await DisplayAlert("Viga", "Min ei saa olla suurem kui Max", "OK");
                return;
            }

            string valik = await DisplayActionSheet("Vali tehe", "Loobu", null, "+", "-", "×", "÷");
            if (valik == "Loobu")
                return;

            string qStr = await DisplayPromptAsync("Küsimuste arv", "Mitu küsimust soovid?");
            if (qStr == null)
                return;

            int numQuestions;
            try
            {
                numQuestions = int.Parse(qStr);
            }
            catch
            {
                await DisplayAlert("Viga", "Palun sisesta number", "OK");
                return;
            }

            Random rnd = new Random();
            int oiged = 0;

            for (int i = 0; i < numQuestions; i++)
            {
                int a = rnd.Next(min, max + 1);
                int b = rnd.Next(min, max + 1);
                int korrektne = 0;
                string symbol = valik;

                switch (valik)
                {
                    case "+": korrektne = a + b; break;
                    case "-": korrektne = a - b; break;
                    case "×": korrektne = a * b; break;
                    case "÷": korrektne = a / b; break;
                }

                string vastus = await DisplayPromptAsync($"Küsimus {i + 1}", $"{a} {symbol} {b} = ?");
                if (vastus == null)
                    return;

                try
                {
                    int v = int.Parse(vastus);
                    if (v == korrektne)
                        oiged++;
                }
                catch { }
            }

            await DisplayAlert("Tulemus", $"Õigeid vastuseid: {oiged}/{numQuestions}", "OK");
        }


    }
}