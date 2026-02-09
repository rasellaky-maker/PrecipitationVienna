using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wetter_WinForms.DataCenter
{
    public static class StadteRepository
    {
        public static List<string> Austria {  get; set; } = new List<string>()
        {
            "Vienna",
            "Graz",
            "Linz",
            "Salzburg",
            "Innsbruck",
            "Klagenfurt",
            "Villach",
            "Wels",
            "St. Pölten",
            "Dornbirn",
            "Wiener Neustadt",
            "Steyr",
            "Feldkirch",
            "Bregenz",
            "Leonding",
            "Klosterneuburg",
            "Baden",
            "Eisenstadt",
            "Schwechat",
            "Hohenems"
        };
        public static List<string> Germany { get; set; } = new List<string>
        {
            "Berlin",
            "Hamburg",
            "Munich",
            "Cologne",
            "Frankfurt",
            "Stuttgart",
            "Düsseldorf",
            "Dortmund",
            "Essen",
            "Leipzig",
            "Bremen",
            "Dresden",
            "Hanover",
            "Nuremberg",
            "Duisburg",
            "Bochum",
            "Wuppertal",
            "Bielefeld",
            "Bonn",
            "Münster"
        };
        public static List<string> Ukreine { get; set; } = new List<string>
        {
            "Kyiv",
            "Kharkiv",
            "Odesa",
            "Dnipro",
            "Donetsk",
            "Zaporizhzhia",
            "Lviv",
            "Kryvyi Rih",
            "Mykolaiv",
            "Mariupol",
            "Luhansk",
            "Vinnytsia",
            "Sevastopol",
            "Simferopol",
            "Kherson",
            "Poltava",
            "Chernihiv",
            "Cherkasy",
            "Sumy",
            "Zhytomyr"
        };
    }
}
