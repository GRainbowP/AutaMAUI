namespace AutaMAUI
{
    public partial class MainPage : ContentPage
    {

        Auto auto = new Auto();
        public MainPage()
        {
            InitializeComponent();
            picker.SelectedIndex = 0;
        }

        private void picker_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedItem = picker.Items[picker.SelectedIndex];
            auto.lakier = selectedItem;

            zdjAuta.Source = $"{selectedItem}.png";
            if (selectedItem == "żółty")
                zdjAuta.Source = "zolty.png";

            handleChange();
        }

        private void RadioButton_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            auto.felgi = ((RadioButton)sender).Content.ToString().ToLower();
            handleChange();
        }

        private void czujniki_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            auto.dodatkowe_wyposazenie[0] = !auto.dodatkowe_wyposazenie[0];
            handleChange();
        }

        private void climatronic_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            auto.dodatkowe_wyposazenie[1] = !auto.dodatkowe_wyposazenie[1];
            handleChange();
        }

        private void nawigacja_CheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            auto.dodatkowe_wyposazenie[2] = !auto.dodatkowe_wyposazenie[2];
            handleChange();
        }

        private void handleChange()
        {
            cennik.Text = auto.wiadomoscCennik();
        }
    }

    class Auto
    {
        public string lakier { get; set; }
        public string felgi { get; set; }
        public bool[] dodatkowe_wyposazenie { get; set; }
        //0 - czujniki parkowania 1 - climatronic 2 - nawigacja
        private int CENA_BAZOWA = 75000;
        private int CENA_LAKIER = 9000;
        private int CENA_FELGI = 7000;
        private int CENA_CZUJNIKI = 6500;
        private int CENA_CLIMATRONIC = 8500;
        private int CENA_NAWIGACJA = 5000;

        public Auto()
        {
            lakier = "szary";
            felgi = "stalowe";
            dodatkowe_wyposazenie = [false, false, false];
        }

        public Auto(string lakier, string felgi, bool[] dodatkowe_wyposazenie)
        {
            this.lakier = lakier;
            this.felgi = felgi;
            this.dodatkowe_wyposazenie = dodatkowe_wyposazenie;
        }

        private int obliczCene()
        {
            int cena = CENA_BAZOWA;

            if (lakier != "szary") cena += CENA_LAKIER;
            if (felgi == "aluminiowe") cena += CENA_FELGI;
            if (dodatkowe_wyposazenie[0]) cena += CENA_CZUJNIKI;
            if (dodatkowe_wyposazenie[1]) cena += CENA_CLIMATRONIC;
            if (dodatkowe_wyposazenie[2]) cena += CENA_NAWIGACJA;

            return cena;
        }

        public string wiadomoscCennik()
        {
            string wiadomosc = $"Cena bazowa: {CENA_BAZOWA} PLN";
            if (lakier != "szary") wiadomosc += $"\nLakier: {CENA_LAKIER} PLN";
            if (felgi == "aluminiowe") wiadomosc += $"\nFelgi aluminiowe: {CENA_FELGI} PLN";
            if (dodatkowe_wyposazenie[0]) wiadomosc += $"\nCzujniki parkowania: {CENA_CZUJNIKI} PLN";
            if (dodatkowe_wyposazenie[1]) wiadomosc += $"\nClimatronic: {CENA_CLIMATRONIC} PLN";
            if (dodatkowe_wyposazenie[2]) wiadomosc += $"\nNawigacja: {CENA_NAWIGACJA} PLN";

            wiadomosc += $"\n\nRAZEM: {obliczCene()} PLN";

            return wiadomosc;   
        }
    }
}
