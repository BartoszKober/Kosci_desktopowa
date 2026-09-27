using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace GraWkosci8
{
    public partial class MainWindow : Window
    {
        Kosc[] kosci = new Kosc[5];
        Image[] obrazki = new Image[5];

        public MainWindow()
        {
            InitializeComponent();

            obrazki[0] = imgKosc1;
            obrazki[1] = imgKosc2;
            obrazki[2] = imgKosc3;
            obrazki[3] = imgKosc4;
            obrazki[4] = imgKosc5;

            for (int i = 0; i < 5; i++)
            {
                kosci[i] = new Kosc(0);
                obrazki[i].Tag = i;
                AktualizujObraz(i);
            }
        }

        private void btnRzut_Click(object sender, RoutedEventArgs e)
        {
            int suma = 0;

            for (int i = 0; i < 5; i++)
            {
                if (kosci[i].CzyDostepna)
                {
                    kosci[i].Rzuc();
                    AktualizujObraz(i);
                }
                suma += kosci[i].LiczbaOczek;
            }

            txtWynik.Text = suma.ToString();
        }

        private void Kosc_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Image img = sender as Image;
            int indeks = (int)img.Tag;

            if (kosci[indeks].CzyDostepna)
            {
                kosci[indeks].CzyDostepna = false;
                img.Opacity = 0.5;
            }
            else
            {
                kosci[indeks].CzyDostepna = true;
                img.Opacity = 1.0;
            }
        }

        private void AktualizujObraz(int indeks)
        {
            string nazwaPliku = "kosc" + kosci[indeks].LiczbaOczek + ".png";
            obrazki[indeks].Source = new BitmapImage(new Uri("pack://application:,,,/" + nazwaPliku));
        }
    }
}