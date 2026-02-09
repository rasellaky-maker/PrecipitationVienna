using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wetter_WinForms.Modul
{
    public class ForecastResponse
    {
        [JsonProperty("list")]
        public List<ForecastItems> InfoList {  get; set; }
        [JsonProperty("city")]
        public WeatherResponse City { get; set; }
    }
}
