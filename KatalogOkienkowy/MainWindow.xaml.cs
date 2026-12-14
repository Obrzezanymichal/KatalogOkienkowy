using KatalogOkienkowy;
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

namespace KatalogOkienkowy
{

    public partial class MainWindow : Window
    {
        private List<Produkt> produkty;
        public MainWindow()
        {
            InitializeComponent();


            produkty = new List<Produkt>
            {
                new Produkt("Procesor Intel Core i9", 1500.00, "Procesory", 10),
                new Produkt("Karta graficzna NVIDIA GeForce RTX 3080", 4000.00, "Karty graficzne", 5),
                new Produkt("Płyta główna ASUS ROG Strix Z590-E", 1200.00, "Płyty główne", 8),
                new Produkt("Pamięć RAM Corsair Vengeance LPX 16GB", 400.00, "Pamięci RAM", 20),
                new Produkt("Dysk SSD Samsung 970 EVO Plus 1TB", 600.00, "Dyski SSD", 15)
            };

            
            AktualizujStatystyki();
            PrzyciskDodaj.IsEnabled = false; 
        }
        private void AktualizujStatystyki()
        {
            EtykietaLiczbaProduktow.Text = produkty.Count.ToString();
            EtykietaWartoscMagazynu.Text = $"{Produkt.ObliczWartoscMagazynu(produkty):f2} zł";
            PrzyciskUsun.IsEnabled = produkty.Count > 0; 
        }
        private void OdswiezStatystyki(object sender, RoutedEventArgs e)
        {
            AktualizujStatystyki();      //tu jest przycisk odswiez wiecej nie zdazylem
        }
        private void ZamknijOkno(object sender, RoutedEventArgs e)
        {
            Close();
        }
        private void UsunProdukt(object sender, RoutedEventArgs e)
        {
            if (produkty.Count == 0)
            {
                MessageBox.Show("Brak produktów do usunięcia.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (produkty.Count > 0)
            {
               
                MessageBoxResult result = MessageBox.Show($"Czy na pewno chcesz usunąć produkt '{produkty[produkty.Count - 1].Nazwa}'?",
                                                          "Usuwanie produktu",
                                                          MessageBoxButton.YesNo,
                                                          MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    produkty.RemoveAt(produkty.Count - 1); 
                    AktualizujStatystyki(); 
                }
            }

            if (produkty.Count == 0)
            {
                PrzyciskUsun.IsEnabled = false; 
            }
        }

        private void ZamykanieOkna(object sender, System.ComponentModel.CancelEventArgs e)
        {
            
            
            MessageBoxResult result = MessageBox.Show("Zamknąć katalog?",
                                                    "Zamykanie",
                                                    MessageBoxButton.YesNo,
                                                    MessageBoxImage.Question);
            
            if (result == MessageBoxResult.No)
            {
                e.Cancel = true; 
            }
        }

        private void NowyProduktZmianaKategorii(object sender, SelectionChangedEventArgs e)
        {
            
            if (ComboBoxKategoriaProduktu.SelectedItem is ComboBoxItem wybranaPozycja)
            {
                string wybranaKategoria = wybranaPozycja.Content.ToString() ?? "Bez kategorii";
                GenerujPodglad();
            }
        }

        private void ZmianaDostepnosci(object sender, RoutedEventArgs e)
        {
            if (CheckBoxDostepnoscProduktu.IsChecked == true)
            {
                CheckBoxDostepnoscProduktu.Content = "Produkt dostępny";
            }
            else
            {
                CheckBoxDostepnoscProduktu.Content = "Produkt niedostępny";
            }
            GenerujPodglad();
        }

        private void ZmianaTekstu(object sender, TextChangedEventArgs e)
        {
           
            TextBox pole = (TextBox)sender;

            if (pole == TextBoxNazwaProduktu)
            {
        
                bool poprawneDane = !string.IsNullOrWhiteSpace(pole.Text);
              
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;

            }

            if (pole == TextBoxCenaProduktu || pole == TextBoxIloscProduktu)
            {
                
                bool poprawneDane = true;
               
                if (pole.Text == "")
                {
                    poprawneDane = false;
                }
                if (double.TryParse(pole.Text, out double wynik))
                {
                    if (wynik < 0)
                    {
                        poprawneDane = false; 
                    }
                }
                else
                {
                    poprawneDane = false; 
                }
               
                pole.Background = poprawneDane ? Brushes.White : Brushes.MistyRose;

            }
            if (TextBoxNazwaProduktu.Background == Brushes.White &&
               TextBoxCenaProduktu.Background == Brushes.White &&
               TextBoxIloscProduktu.Background == Brushes.White)
            {
                PrzyciskDodaj.IsEnabled = true; 
            }
            else
            {
                PrzyciskDodaj.IsEnabled = false; 
            }
            GenerujPodglad();
        }
        public void GenerujPodglad()
        {
            string podgladProduktu = string.Empty;
            podgladProduktu += $"Nazwa: {TextBoxNazwaProduktu.Text},\n";
            podgladProduktu += $"Cena: {TextBoxCenaProduktu.Text},\n";
            podgladProduktu += $"Ilość: {TextBoxIloscProduktu.Text},\n";
            podgladProduktu += $"Kategoria: {(ComboBoxKategoriaProduktu.SelectedItem as ComboBoxItem)?.Content},\n";
            podgladProduktu += $"Dostępność: {(CheckBoxDostepnoscProduktu.IsChecked == true ? "Dostępny" : "Niedostępny")}";
            EtykietaPodglad.Text = podgladProduktu;
        }
        private void DodajProdukt(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBoxNazwaProduktu.Text))
            {
                MessageBox.Show("Nazwa produktu nie może być pusta.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            string nazwa = TextBoxNazwaProduktu.Text;
            
            if (double.TryParse(TextBoxCenaProduktu.Text, out double cena) == false || cena < 0)
            {
                MessageBox.Show("Cena produktu musi być liczbą nieujemną.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            if (int.TryParse(TextBoxIloscProduktu.Text, out int ilosc) == false || ilosc < 0)
            {
                MessageBox.Show("Ilość produktu musi być liczbą całkowitą nieujemną.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            if (ComboBoxKategoriaProduktu.SelectedItem is not ComboBoxItem wybranaPozycja)
            {
                MessageBox.Show("Nie wybrano kategorii produktu.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            string kategoria = wybranaPozycja.Content.ToString() ?? "Brak kategorii";
            
            bool dostepny = CheckBoxDostepnoscProduktu.IsChecked == true;
           
            Produkt nowyProdukt = new Produkt(nazwa, cena, kategoria, ilosc);
            
            produkty.Add(nowyProdukt);
        }
    }
}