using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wetter_WinForms.Modul
{
    public class WeatherResponse
    {
        [JsonProperty("name")]
        public string City { get; set; }
        [JsonProperty("timezone")]
        public int Timezone { get; set; }
        [JsonProperty("main")]
        public MainInfo MainInfo { get; set; }
    }
}
