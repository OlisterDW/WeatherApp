using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherApp
{
    public static class WeatherInfoStorage
    {
        public static List<DayForecastModel> GetWeeklyWeatherInfo()
        {
            var weeklyWeatherInfo = new List<DayForecastModel>();
            Random rnd = new();
            for (int i = -3; i <= 3; i++)
            {
                var data = new DayForecastModel()
                {
                    Date = DateTime.Now.AddDays(i),
                    MaxTemperature = rnd.Next(1, 30),
                    MinTemperature = rnd.Next(-10, 0),
                    Weather = (WeatherCodes)rnd.Next(0, 8),
                    WindDirection = (WindDirection)rnd.Next(0, 4),
                    WindSpeed = rnd.Next(0, 15),
                    hourlyForecasts = GetHourlyForecasts(i)
                };
                weeklyWeatherInfo.Add(data);
            }
            return weeklyWeatherInfo;
        }

        public static List<HourlyForecastModel> GetHourlyForecasts(int day)
        {
            Random rnd = new();
            var hourlyForecasts = new List<HourlyForecastModel>();
            for (int i = 0; i <=24; i++)
            {
                var data = new HourlyForecastModel()
                {
                    Time = DateTime.Now.AddDays(day).AddHours(i),
                    Temperature = rnd.Next(20, 25),
                    ApparentTemperature = rnd.Next(20, 25),
                    RelativeHumidity = rnd.Next(80, 100),
                    SurfasePressure = rnd.Next(744,765),
                    WindSpeed = rnd.Next(0, 16),
                    WindDirection = (WindDirection) rnd.Next(0, 4),
                    Weather = (WeatherCodes)rnd.Next(0,8)
                };
                hourlyForecasts.Add(data);
            }
            return hourlyForecasts;
        }
        
    };
}
