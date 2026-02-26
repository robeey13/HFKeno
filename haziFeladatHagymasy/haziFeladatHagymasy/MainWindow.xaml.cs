using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Collections.Generic;

namespace KenoGUI
{
    public partial class MainWindow : Window
    {
        private Random rnd = new Random();
        private List<int> sorsoltSzamok = new List<int>();
        private bool szelvenyekBetoltve = false;

        public MainWindow()
        {
            InitializeComponent();
            InicializalGrid();
            btnSorsolas.Click += btnSorsolas_Click;
            lbSzelvenyek.SelectionChanged += lbSzelvenyek_SelectionChanged;
        }

        private void InicializalGrid()
        {
            gridSzamok.Children.Clear();
            for (int i = 1; i <= 80; i++)
            {
                Button btn = new Button();
                btn.Content = i;
                btn.Background = Brushes.LightGreen;
                btn.FontSize = 12;
                btn.Margin = new Thickness(1);
                gridSzamok.Children.Add(btn);
            }
        }

        private void btnBetoltes_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.FileName = "szelvenyek.txt";
            dlg.Filter = "Szöveges fájlok (*.txt)|*.txt";

            bool sikeres = false;
            if (dlg.ShowDialog() == true)
            {
                try
                {
                    lbSzelvenyek.Items.Clear();
                    string[] sorok = File.ReadAllLines(dlg.FileName);
                    foreach (string sor in sorok)
                    {
                        if (!string.IsNullOrWhiteSpace(sor))
                            lbSzelvenyek.Items.Add(sor);
                    }
                    sikeres = true;
                }
                catch { }
            }

            if (!sikeres)
            {
                try
                {
                    lbSzelvenyek.Items.Clear();
                    string[] sorok = File.ReadAllLines("szelvenyek.txt");
                    foreach (string sor in sorok)
                    {
                        if (!string.IsNullOrWhiteSpace(sor))
                            lbSzelvenyek.Items.Add(sor);
                    }
                    sikeres = true;
                }
                catch { }
            }

            szelvenyekBetoltve = sikeres;
        }

        private void lbSzelvenyek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbSzelvenyek.SelectedItem == null || !szelvenyekBetoltve) return;

            TorolSzelveny();
            string sor = (string)lbSzelvenyek.SelectedItem;

            try
            {
                string[] reszek = sor.Split('!');
                string fejlec = reszek[0];
                string[] fejlecReszek = fejlec.Split(',');
                int tet = int.Parse(fejlecReszek[1]);

                List<int> tippek = new List<int>();
                if (reszek.Length > 1)
                {
                    string[] szamokStr = reszek[1].Split(',');
                    foreach (string szamStr in szamokStr)
                    {
                        if (int.TryParse(szamStr.Trim(), out int szam))
                        {
                            if (szam >= 1 && szam <= 80)
                            {
                                tippek.Add(szam);
                            }
                        }
                    }
                }

                JelolSzelvenyTippek(tippek);
                lblSzorzo.Content = tet;
                FrissitNyeremeny(tippek, tet);
            }
            catch
            {
                lblSzorzo.Content = "0";
                lblNyeremeny.Content = "0 Ft";
            }
        }

        private void JelolSzelvenyTippek(List<int> tippek)
        {
            foreach (int szam in tippek)
            {
                Button btn = (Button)gridSzamok.Children[szam - 1];

                if (sorsoltSzamok.Contains(szam))
                {
                    btn.Background = Brushes.Yellow;  
                }
                else
                {
                    btn.Background = Brushes.LightGray; 
                }
            }
        }

        private void TorolSzelveny()
        {
            for (int i = 0; i < gridSzamok.Children.Count; i++)
            {
                if (gridSzamok.Children[i] is Button btn)
                {
                    btn.Background = Brushes.LightGreen;
                }
            }
        }

        private void btnSorsolas_Click(object sender, RoutedEventArgs e)
        {
            lbSorsolt.Items.Clear();
            sorsoltSzamok.Clear();

            List<int> osszesSzam = new List<int>();
            for (int i = 1; i <= 80; i++) osszesSzam.Add(i);

            while (sorsoltSzamok.Count < 20)
            {
                int index = rnd.Next(osszesSzam.Count);
                int sorsolt = osszesSzam[index];
                if (!sorsoltSzamok.Contains(sorsolt))
                {
                    sorsoltSzamok.Add(sorsolt);
                    osszesSzam.RemoveAt(index);
                }
            }

            sorsoltSzamok.Sort();
            foreach (int szam in sorsoltSzamok)
            {
                lbSorsolt.Items.Add(szam);
            }

            FrissitSorsolasUtaniNyeremenyeket();
        }

        private void FrissitSorsolasUtaniNyeremenyeket()
        {
            if (lbSzelvenyek.SelectedItem != null && szelvenyekBetoltve)
            {
                string sor = (string)lbSzelvenyek.SelectedItem;
                string[] reszek = sor.Split('!');
                string fejlec = reszek[0];
                string[] fejlecReszek = fejlec.Split(',');
                int tet = int.Parse(fejlecReszek[1]);

                List<int> tippek = new List<int>();
                if (reszek.Length > 1)
                {
                    string[] szamokStr = reszek[1].Split(',');
                    foreach (string szamStr in szamokStr)
                    {
                        if (int.TryParse(szamStr.Trim(), out int szam) && szam >= 1 && szam <= 80)
                        {
                            tippek.Add(szam);
                        }
                    }
                }

                JelolSzelvenyTippek(tippek);
                FrissitNyeremeny(tippek, tet);
            }
        }

        private void FrissitNyeremeny(List<int> tippek, int tet)
        {
            if (tippek.Count == 0 || sorsoltSzamok.Count == 0)
            {
                lblNyeremeny.Content = "0 Ft";
                return;
            }

            int szorzo = Szorzo(sorsoltSzamok, tippek);
            int nyeremeny = szorzo * tet * 200;
            lblNyeremeny.Content = nyeremeny.ToString() + " Ft";
        }

        private int Szorzo(List<int> kenoSzamai, List<int> tippek)
        {
            Dictionary<string, int> nyeroParok = new Dictionary<string, int>()
            {
                {"10-10",1000000}, {"10-9",8000}, {"10-8",350}, {"10-7",30}, {"10-6",3}, {"10-5",1}, {"10-0",2},
                {"9-9",100000}, {"9-8",1200}, {"9-7",100}, {"9-6",12}, {"9-5",3}, {"9-0",1},
                {"8-8",20000}, {"8-7",350}, {"8-6",25}, {"8-5",5}, {"8-0",1},
                {"7-7",5000}, {"7-6",60}, {"7-5",6}, {"7-4",1}, {"7-0",1},
                {"6-6",500}, {"6-5",20}, {"6-4",3}, {"6-0",1},
                {"5-5",200}, {"5-4",10}, {"5-3",2},
                {"4-4",100}, {"4-3",2},
                {"3-3",15}, {"3-2",1},
                {"2-2",6},
                {"1-1",2}
            };

            int jatekTipus = tippek.Count;
            int talalatok = 0;

            foreach (int tipp in tippek)
            {
                if (kenoSzamai.Contains(tipp))
                    talalatok++;
            }

            string kulcs = jatekTipus + "-" + talalatok;

            if (nyeroParok.ContainsKey(kulcs))
                return nyeroParok[kulcs];

            return 0;
        }
    }
}
