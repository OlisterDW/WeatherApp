using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp
{
    public class DayForecastModel
    {
        public DateTime Date { get; set; }
        public string WeekDay { get; set; }
        public float MaxTemperature { get; set; }
        public float MinTemperature { get; set; }
        public float Pressure { get; set; }
        public float WindSpeed { get; set; }
        public WindDirection WindDirection { get; set; }
        public WeatherCodes Weather { get; set; }
        public string Location { get; set; }
        public List<HourlyForecastModel> hourlyForecasts { get; set; }
    }

    public enum WeatherCodes
    {
        ClearSky = 0,
        Windy = 1,
        Overcast = 2,
        Fog = 3,
        SlightRain = 4,
        HeavyRain = 5,
        Snowfall = 6,
        Thunderstorm = 7
    }

    public enum WindDirection
    {
        West =  0,
        East = 1,
        Nord = 2,
        Sud = 3 
    }
}
