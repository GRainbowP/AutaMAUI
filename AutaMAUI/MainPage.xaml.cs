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
            auto.felgi = selectedItem;
            zdjAuta.Source = $"{selectedItem}.png";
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
            if (lakier != "szary") wiadomosc += $"&#10; Lakier : {CENA_LAKIER} PLN";
            if (felgi == "aluminiowe") wiadomosc += $"&#10; Felgi aluminiowe : {CENA_FELGI} PLN";
            if (dodatkowe_wyposazenie[0]) wiadomosc += $"&#10; Czujniki parkowania : {CENA_CZUJNIKI} PLN";
            if (dodatkowe_wyposazenie[1]) wiadomosc += $"&#10; Climatronic : {CENA_CLIMATRONIC} PLN";
            if (dodatkowe_wyposazenie[2]) wiadomosc += $"&#10; Nawigacja : {CENA_NAWIGACJA} PLN";

            wiadomosc += $"&#10;&#10; RAZEM: {obliczCene()} PLN";

            return wiadomosc;   
        }
    }
}
