using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Wetter_WinForms.Modul;

namespace Wetter_WinForms.BusinesLogic
{
    public static class WetterVerwaltung
    {
        public static string api = $"196d4623b54a2b509a506e3669d795ba";
        public static WeatherResponse GetWetterInfo(string cityName = "Vienna")
        {
            string url = $"https://api.openweathermap.org/data/2.5/weather?q={cityName}&appid={api}&units=metric";

            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                using HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                using StreamReader reader = new StreamReader(response.GetResponseStream());
                string json = reader.ReadToEnd();

                WeatherResponse weatherResponse = JsonConvert.DeserializeObject<WeatherResponse>(json);
                return weatherResponse;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler: " + ex.Message);
                return null;
            }
        }
        public static ForecastResponse GetForecastResponseInfo(string cityName = "Vienna")
        {
            string url = $"https://api.openweathermap.org/data/2.5/forecast?q={cityName}&appid={api}&units=metric";
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            string json = "";
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                json = reader.ReadToEnd();
            }
            ForecastResponse ret = JsonConvert.DeserializeObject<ForecastResponse>(json);
            return ret;
        }
        public static DataTable GetDataTable(ForecastResponse forecast)
        {
            DataTable dt = new DataTable();

            if (forecast?.InfoList == null)
                return dt;

            dt.Columns.Add("Date", typeof(string));
            dt.Columns.Add("Zeit", typeof(string));
            dt.Columns.Add("Temperatur (°C)", typeof(string));

            foreach (var item in forecast.InfoList)
            {
                string[] dateInfo = item.DateText.Split(' ');
                string date = dateInfo[0];
                string time = dateInfo[1];
                string temp = item.MainInfo.Temp.ToString("F1");

                dt.Rows.Add(date, time, temp);
            }

            return dt;
        }

    }
}
