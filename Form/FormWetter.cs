using System;
using Wetter_WinForms.BusinesLogic;
using Wetter_WinForms.Modul;
using Wetter_WinForms.DataCenter;

namespace Wetter_WinForms
{
    public partial class FormWetter : Form
    {
        private WeatherResponse response;
        ForecastResponse forecastResponse;
        public FormWetter()
        {
            InitializeComponent();
            LoadData();
            LoadComboBox(StadteRepository.Austria);
            Load3HTextBox();
            LoadComboBoxLand();
            StartTimer();
        }
        void LoadData(string ciryName = "Vienna")
        {
            response = WetterVerwaltung.GetWetterInfo(ciryName);
            forecastResponse = WetterVerwaltung.GetForecastResponseInfo(ciryName);
            this.Text = "Wetter : " + response.City;
            this.textBoxMainInfo.Text = response.MainInfo.ToString();
            this.dataGridViewInfo.DataSource = WetterVerwaltung.GetDataTable(forecastResponse);
            Load3HTextBox();
        }
        void Load3HTextBox()
        {
            richTextBox3HuInfo.Clear();

            foreach (ForecastItems item in forecastResponse.InfoList)
            {
                this.richTextBox3HuInfo.Text += item.ToString() + "\n";
            }
        }
        void LoadComboBox(List<string> stadten)
        {
            comboBoxStadt.Items.Clear();
            foreach (var stadt in stadten)
            {
                this.comboBoxStadt.Items.Add(stadt);
            }
            comboBoxStadt.SelectedIndex = 0;
        }
        void LoadComboBoxLand()
        {
            comboBoxLand.Items.Clear();
            foreach (var land in LandenRepository.Europ)
            {
                comboBoxLand.Items.Add(land);
            }
            comboBoxLand.SelectedIndex = 0;
        }
        void StartTimer()
        {
            int timezone = forecastResponse.City.Timezone;

            DateTime cityTime = DateTime.UtcNow.AddSeconds(timezone);

            labelDatum.Text = cityTime.ToString("dd.MM.yyy");
            labelDatumUhrzeit.Text = cityTime.ToString("HH:mm:ss");
            timerZeit.Start();
        }
        private void timerZeit_Tick(object sender, EventArgs e)
        {
            int timeZone = forecastResponse.City.Timezone;
            DateTime cityTime = DateTime.UtcNow.AddSeconds(timeZone);
            labelDatumUhrzeit.Text = cityTime.ToString("HH:mm:ss");
        }

        private void comboBoxStadt_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData(this.comboBoxStadt.Text);
        }

        private void comboBoxLand_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboBoxLand.SelectedIndex;
            switch (index)
            {
                case 0:
                    LoadComboBox(StadteRepository.Austria);
                    break;
                case 10:
                    LoadComboBox(StadteRepository.Germany);
                    break;
                case 41:
                    LoadComboBox(StadteRepository.Ukreine);
                    break;
                default:
                    MessageBox.Show("Achtung! Dieses Land wurdo noch nicht vertig eingesltelt! Die daten sind aus dem fueelichen Stand angezeigt", "Warining", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }
    }
}
