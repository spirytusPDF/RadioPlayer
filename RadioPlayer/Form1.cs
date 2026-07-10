using Newtonsoft.Json;
using RadioBrowserLibrary;
using RadioPlaybackLibrary;
using Utility;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RadioPlayer
{
    public partial class Form1 : Form
    {
        private RadioBrowser radioBrowser;

        public Form1()
        {
            InitializeComponent();
            radioBrowser = new RadioBrowser();
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            await Init();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

        }

        private void AddDummyControls()
        {
            itemsPanel.Controls.Clear();

            for (int i = 0; i < 3; i++)
            {
                var radioItemControl = new RadioItemControl()
                {
                    Station = new StationInfo()
                    {
                        Name = "Unknown station",
                        Favicon = "https://www.rockantenne.de/logos/station-rock-antenne/apple-touch-icon.png"
                    },
                    Margin = new Padding(10),
                    Size = new Size(120, 240)
                };

                itemsPanel.Controls.Add(radioItemControl);
            }
        }
        private async Task Init()
        {
            ServerInfo serverInfo = await radioBrowser.GetServerInfo();
            bool isServerRunning = serverInfo.IsRunning();
            if (isServerRunning)
            {

                List<CountryInfo> countries = await radioBrowser.GetCountries();

                foreach (var country in countries)
                {
                    comboBoxCountries.Items.Add(country);
                }
                comboBoxCountries.SelectedIndex = 0;
                List<StationInfo> stations = await radioBrowser.GetStations(countries[0].CountryCode);

            }

        }



        private async void comboBoxCountries_SelectedIndexChanged(object sender, EventArgs e)
        {
            itemsPanel.Controls.Clear();
            if (comboBoxCountries.SelectedItem is CountryInfo countryInfo)
            {
                string countryCode = countryInfo.CountryCode;
                List<StationInfo> stations = await radioBrowser.GetStations(countryCode);
                await LoadStations(stations);
            }
        }

        private Task LoadStations(List<StationInfo> stations)
        {
            foreach (var station in stations)
            {
                itemsPanel.Controls.Add(new RadioItemControl() { Station = station });
            }
            return Task.CompletedTask;
        }

        private async void buttonFavourites_ClickAsync(object sender, EventArgs e)
        {
            string data = File.ReadAllText(RadioSaveControl.Instance.pathForFavourites);
            List<string> uids = JsonHelper<List<string>>.Deserialize(data);

            List<StationInfo> stations = await radioBrowser.GetStationsByUids(uids);
            itemsPanel.Controls.Clear();
            await LoadStations(stations);
        }


        private void buttonLatest_Click(object sender, EventArgs e)
        {
            itemsPanel.Controls.Clear();
            LoadStations(RadioSaveControl.Instance.latestPlayed.ToList());
        }

        private void buttonSearchCountry_Click(object sender, EventArgs e)
        {
            GetCountryByName(textBoxCountry.Text);
            textBoxCountry.Text = string.Empty;
        }

        private void GetCountryByName(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                
                CountryInfo foundCountry = null;
                foreach (var item in comboBoxCountries.Items)
                {
                    if (item is CountryInfo country && 
                        country.Name.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        foundCountry = country;
                        break;
                    }
                }

                if (foundCountry != null)
                {
                    comboBoxCountries.SelectedItem = foundCountry;
                }
                else
                {
                    MessageBox.Show("Couldn't find the country specified");
                }
            }

        }
    }
}
