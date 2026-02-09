using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wetter_WinForms.Modul
{
    public class ForecastItems
    {
        [JsonProperty("main")]
        public MainInfo MainInfo {  get; set; }
        [JsonProperty("dt_txt")]
        public string DateText {  get; set; }

        public override string ToString()
        {
            string[] dateInfo = DateText.Split(' ');
            return dateInfo[0].ToString() + "\t" + dateInfo[1] + "\t\t" + MainInfo.ToString();
        }

        public DateTime GetDateTime(int timezoneOffsetSeconds)
        {
            DateTime dtUtc = DateTime.Parse(DateText, CultureInfo.InvariantCulture);
            DateTime dtLocal = dtUtc.AddSeconds(timezoneOffsetSeconds);
            return dtLocal;
        }
    }
}
