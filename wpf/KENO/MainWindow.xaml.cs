using Microsoft.Win32;
using System.IO;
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

namespace KENO
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            for(int i = 1; i <= 80; i++)
            {
                ComboBoxItem item = new ComboBoxItem();
                item.Content = i.ToString();
                //item.Grid.Row = (i - 1) / 10; // Sor index
                //item.Grid.Column = (i - 1) % 10; // Oszlop index
                item.Background = Brushes.LightGreen;
                Grid.SetRow(item, (i - 1) / 8);
                Grid.SetColumn(item, (i - 1) % 8);
                grdSzamok.Children.Add(item);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Multiselect = false;
            if (openFileDialog.ShowDialog() == false) return;
            
            List<string> lines = File.ReadAllLines(openFileDialog.FileName, Encoding.UTF8).ToList();

            lines.ForEach(line => {
                lbSzelvenyek.Items.Add(line);
            });



        }

        private void lbSzelvenyek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string item = lbSzelvenyek.Items[lbSzelvenyek.SelectedIndex].ToString().Substring(2);
            List<int> szamok = item.Split("!")[1].Split(",").Select(x=>int.Parse(x)).ToList();
            for (int i = 0; i < grdSzamok.Children.Count; i++)
            {
                ((ComboBoxItem)grdSzamok.Children[i]).Background = Brushes.LightGreen;
            }
            szamok.ForEach(x =>
            {
                ComboBoxItem item = (ComboBoxItem)grdSzamok.Children[x - 1];
                item.Background = Brushes.Yellow;
            });
            lblSzorzoSzam.Content = item.Split("!")[0].Split(",")[0];
            Nyeremeny();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            List<int> napi = new List<int>();
            Random rnd = new Random();
            for (int i = 0; i < 20; i++)
            {
                napi.Add(rnd.Next(1,80));
            }
            napi.Sort();
            lbSorsolas.ItemsSource = napi;
            Nyeremeny();
        }
        public void Nyeremeny()
        {
            if (lbSzelvenyek.Items[lbSzelvenyek.SelectedIndex] == null || lbSorsolas.Items.Count != 20) return;
            string item = lbSzelvenyek.Items[lbSzelvenyek.SelectedIndex].ToString().Substring(2);
            List<int> szamokList = item.Split("!")[1].Split(",").Select(x => int.Parse(x)).ToList();
            List<int> napi = new List<int>();
            for (int i = 0; i < lbSorsolas.Items.Count; i++)
            {
                napi.Add(int.Parse(lbSorsolas.Items[i].ToString()));
            }
            lblNyeremenySzam.Content = $"{int.Parse(item.Split("!")[0].Split(",")[0]) * 200 * szorzo(napi, szamokList)}";

        }
        private int szorzo(List<int> kenoSzamai, List<int> tippek)
        {
            Dictionary<String, int> nyeroParok = new Dictionary<string, int>(){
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
            int talalatokSzama = 0;
            foreach (int tipp in tippek)
            {
                if (kenoSzamai.Contains(tipp))
                {
                    talalatokSzama++;
                }
            }
            string kulcs = jatekTipus + "-" + talalatokSzama;

            if (nyeroParok.Keys.Contains(kulcs))
                return nyeroParok[kulcs];
            else
                return 0;
        }
    }
}