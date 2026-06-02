using System.Collections.Generic;
using System.Runtime.Serialization;

namespace XHavaDurumu
{
    [DataContract]
    public class OpenWeatherLocation
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "country")]
        public string Country { get; set; }

        [DataMember(Name = "state")]
        public string State { get; set; }

        [DataMember(Name = "lat")]
        public double Latitude { get; set; }

        [DataMember(Name = "lon")]
        public double Longitude { get; set; }
    }

    [DataContract]
    public class OpenWeatherCurrentResponse
    {
        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "dt")]
        public long Timestamp { get; set; }

        [DataMember(Name = "timezone")]
        public int TimezoneOffsetSeconds { get; set; }

        [DataMember(Name = "main")]
        public OpenWeatherMainInfo Main { get; set; }

        [DataMember(Name = "wind")]
        public OpenWeatherWindInfo Wind { get; set; }

        [DataMember(Name = "weather")]
        public List<OpenWeatherConditionInfo> Weather { get; set; }

        [DataMember(Name = "sys")]
        public OpenWeatherSystemInfo System { get; set; }
    }

    [DataContract]
    public class OpenWeatherForecastResponse
    {
        [DataMember(Name = "list")]
        public List<OpenWeatherForecastItem> Items { get; set; }
    }

    [DataContract]
    public class OpenMeteoDailyForecastResponse
    {
        [DataMember(Name = "daily")]
        public OpenMeteoDailyValues Daily { get; set; }
    }

    [DataContract]
    public class OpenMeteoDailyValues
    {
        [DataMember(Name = "time")]
        public List<string> Time { get; set; }

        [DataMember(Name = "weather_code")]
        public List<int> WeatherCodes { get; set; }

        [DataMember(Name = "temperature_2m_max")]
        public List<double> TemperatureMax { get; set; }

        [DataMember(Name = "temperature_2m_min")]
        public List<double> TemperatureMin { get; set; }
    }

    [DataContract]
    public class OpenWeatherForecastItem
    {
        [DataMember(Name = "dt")]
        public long Timestamp { get; set; }

        [DataMember(Name = "main")]
        public OpenWeatherMainInfo Main { get; set; }

        [DataMember(Name = "weather")]
        public List<OpenWeatherConditionInfo> Weather { get; set; }

        [DataMember(Name = "wind")]
        public OpenWeatherWindInfo Wind { get; set; }

        [DataMember(Name = "pop")]
        public double PrecipitationProbability { get; set; }
    }

    [DataContract]
    public class OpenWeatherMainInfo
    {
        [DataMember(Name = "temp")]
        public double Temperature { get; set; }

        [DataMember(Name = "feels_like")]
        public double FeelsLike { get; set; }

        [DataMember(Name = "humidity")]
        public int Humidity { get; set; }

        [DataMember(Name = "temp_min")]
        public double TemperatureMin { get; set; }

        [DataMember(Name = "temp_max")]
        public double TemperatureMax { get; set; }
    }

    [DataContract]
    public class OpenWeatherWindInfo
    {
        [DataMember(Name = "speed")]
        public double Speed { get; set; }
    }

    [DataContract]
    public class OpenWeatherConditionInfo
    {
        [DataMember(Name = "id")]
        public int Id { get; set; }

        [DataMember(Name = "main")]
        public string Main { get; set; }

        [DataMember(Name = "description")]
        public string Description { get; set; }

        [DataMember(Name = "icon")]
        public string IconCode { get; set; }
    }

    [DataContract]
    public class OpenWeatherSystemInfo
    {
        [DataMember(Name = "country")]
        public string Country { get; set; }
    }

    public class WeatherViewModel
    {
        public WeatherViewModel()
        {
            ForecastDays = new List<ForecastDayViewModel>();
            ExtendedForecastDays = new List<ForecastDayViewModel>();
            HourlyPoints = new List<HourlyWeatherPointViewModel>();
            TimelinePoints = new List<HourlyWeatherPointViewModel>();
            DailyDetails = new List<DailyForecastDetailViewModel>();
        }

        public string CityDisplayName { get; set; }
        public string TemperatureText { get; set; }
        public string ConditionText { get; set; }
        public string WeatherIcon { get; set; }
        public string BackgroundKey { get; set; }
        public int BackgroundVariant { get; set; }
        public string BackgroundPhotoName { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string HumidityText { get; set; }
        public string WindSpeedText { get; set; }
        public string FeelsLikeText { get; set; }
        public string UpdatedAtText { get; set; }
        public string StatusMessage { get; set; }
        public int TimezoneOffsetSeconds { get; set; }
        public List<ForecastDayViewModel> ForecastDays { get; set; }
        public List<ForecastDayViewModel> ExtendedForecastDays { get; set; }
        public List<HourlyWeatherPointViewModel> HourlyPoints { get; set; }
        public List<HourlyWeatherPointViewModel> TimelinePoints { get; set; }
        public List<DailyForecastDetailViewModel> DailyDetails { get; set; }
    }

    public class ForecastDayViewModel
    {
        public string DayLabel { get; set; }
        public string Icon { get; set; }
        public string TemperatureRange { get; set; }
    }

    public class HourlyWeatherPointViewModel
    {
        public string DayLabel { get; set; }
        public string TimeLabel { get; set; }
        public string PeriodLabel { get; set; }
        public double Temperature { get; set; }
        public double WindSpeedKilometersPerHour { get; set; }
        public double PrecipitationPercent { get; set; }
        public long ForecastUnixTime { get; set; }
        public string FullLabel { get; set; }
    }

    public class DailyForecastDetailViewModel
    {
        public string DayLabel { get; set; }
        public string Icon { get; set; }
        public string TemperatureRange { get; set; }
        public string MorningSummary { get; set; }
        public string EveningSummary { get; set; }
    }

    public class WeatherPresentation
    {
        public string Description { get; set; }
        public string Icon { get; set; }
        public string BackgroundKey { get; set; }
    }
}
