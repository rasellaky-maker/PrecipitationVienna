using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wetter_WinForms.Modul
{
    public class MainInfo
    {
        [JsonProperty("temp")]
        public decimal Temp {  get; set; }
        public override string ToString()
        {
            return Temp + " °C";
        }
    }
}
