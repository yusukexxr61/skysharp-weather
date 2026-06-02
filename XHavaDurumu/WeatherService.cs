using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization.Json;
using System.Threading.Tasks;

namespace XHavaDurumu
{
    public class WeatherService
    {
        private const string OpenWeatherApiUrl = "https://api.openweathermap.org";
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);
        private static readonly HttpClient HttpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
        private static readonly Dictionary<string, CacheEntry> Cache = new Dictionary<string, CacheEntry>(StringComparer.OrdinalIgnoreCase);
        private static readonly object CacheLock = new object();
        public async Task<WeatherViewModel> GetWeatherAsync(string city)
        {
            string normalizedCity = NormalizeCity(city);
            WeatherViewModel cachedWeather = TryGetCachedWeather(normalizedCity);

            if (cachedWeather != null)
            {
                cachedWeather.BackgroundVariant = GetBackgroundVariant(cachedWeather.BackgroundKey);
                cachedWeather.BackgroundPhotoName = GetBackgroundPhotoName(cachedWeather.BackgroundKey);
                cachedWeather.StatusMessage = cachedWeather.CityDisplayName + " i\u00e7in \u00f6nbellekteki son veriler g\u00f6steriliyor.";
                return cachedWeather;
            }

            string apiKey = GetApiKey();
            OpenWeatherLocation location = await FindLocationAsync(city, apiKey);
            OpenWeatherCurrentResponse current = await GetCurrentWeatherAsync(location, apiKey);
            OpenWeatherForecastResponse forecast = await GetForecastAsync(location, apiKey);

            if (current == null || current.Main == null || current.Weather == null || current.Weather.Count == 0)
            {
                throw new InvalidOperationException("Hava durumu verisi okunamad\u0131.");
            }

            OpenWeatherConditionInfo condition = current.Weather[0];
            WeatherPresentation presentation = MapWeather(condition.Id, condition.IconCode);
            presentation.BackgroundKey = SelectDynamicBackgroundKey(
                presentation.BackgroundKey,
                current.Wind != null ? current.Wind.Speed : 0,
                condition.Id,
                condition.IconCode);

            WeatherViewModel viewModel = new WeatherViewModel
            {
                CityDisplayName = BuildCityDisplayName(location, current),
                TemperatureText = FormatTemperature(current.Main.Temperature),
                ConditionText = ToTitleCase(condition.Description),
                WeatherIcon = presentation.Icon,
                BackgroundKey = presentation.BackgroundKey,
                BackgroundVariant = GetBackgroundVariant(presentation.BackgroundKey),
                BackgroundPhotoName = GetBackgroundPhotoName(presentation.BackgroundKey),
                Latitude = location.Latitude,
                Longitude = location.Longitude,
                HumidityText = current.Main.Humidity.ToString(CultureInfo.InvariantCulture) + "%",
                WindSpeedText = FormatWind(current.Wind != null ? current.Wind.Speed : 0),
                FeelsLikeText = FormatTemperature(current.Main.FeelsLike),
                UpdatedAtText = FormatUpdatedAt(current.Timestamp, current.TimezoneOffsetSeconds),
                StatusMessage = location.Name + " i\u00e7in OpenWeather verileri ba\u015far\u0131yla al\u0131nd\u0131.",
                TimezoneOffsetSeconds = current.TimezoneOffsetSeconds
            };

            viewModel.ForecastDays.AddRange(BuildForecastCards(forecast, current.TimezoneOffsetSeconds));
            viewModel.ExtendedForecastDays.AddRange(CloneForecastDays(viewModel.ForecastDays));
            viewModel.HourlyPoints.AddRange(BuildHourlyPoints(forecast, current.TimezoneOffsetSeconds));
            viewModel.TimelinePoints.AddRange(BuildTimelinePoints(forecast, current.TimezoneOffsetSeconds));
            viewModel.DailyDetails.AddRange(BuildDailyDetails(forecast, current.TimezoneOffsetSeconds));
            SetCachedWeather(normalizedCity, viewModel);
            return viewModel;
        }

        private static string NormalizeCity(string city)
        {
            return (city ?? string.Empty).Trim();
        }

        private static WeatherViewModel TryGetCachedWeather(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return null;
            }

            lock (CacheLock)
            {
                CacheEntry entry;
                if (!Cache.TryGetValue(city, out entry))
                {
                    return null;
                }

                if (entry.ExpiresAtUtc <= DateTime.UtcNow)
                {
                    Cache.Remove(city);
                    return null;
                }

                return CloneWeatherViewModel(entry.ViewModel);
            }
        }

        private static void SetCachedWeather(string city, WeatherViewModel weather)
        {
            if (string.IsNullOrWhiteSpace(city) || weather == null)
            {
                return;
            }

            lock (CacheLock)
            {
                Cache[city] = new CacheEntry
                {
                    ExpiresAtUtc = DateTime.UtcNow.Add(CacheDuration),
                    ViewModel = CloneWeatherViewModel(weather)
                };
            }
        }

        private static int GetBackgroundVariant(string backgroundKey)
        {
            switch (backgroundKey ?? string.Empty)
            {
                case "sunny":
                    return 1;
                case "clear-night":
                case "night":
                    return 2;
                case "partly-cloudy":
                    return 1;
                case "drizzle":
                case "rain":
                case "storm":
                    return 2;
                case "snow":
                case "fog":
                case "cloudy":
                case "overcast":
                case "windy":
                default:
                    return 0;
            }
        }

        private static string GetBackgroundPhotoName(string backgroundKey)
        {
            switch (backgroundKey ?? string.Empty)
            {
                case "sunny":
                    return "sunny.jpg";
                case "drizzle":
                case "rain":
                    return "rain.jpg";
                case "storm":
                    return "storm.jpg";
                case "snow":
                    return "snow.jpg";
                case "fog":
                    return "fog.jpg";
                case "clear-night":
                case "night":
                    return "night.jpg";
                case "partly-cloudy":
                case "cloudy":
                case "overcast":
                case "windy":
                    return "cloudy.jpg";
                default:
                    return "cloudy.jpg";
            }
        }

        private static WeatherViewModel CloneWeatherViewModel(WeatherViewModel source)
        {
            WeatherViewModel clone = new WeatherViewModel
            {
                CityDisplayName = source.CityDisplayName,
                TemperatureText = source.TemperatureText,
                ConditionText = source.ConditionText,
                WeatherIcon = source.WeatherIcon,
                BackgroundKey = source.BackgroundKey,
                BackgroundVariant = source.BackgroundVariant,
                BackgroundPhotoName = source.BackgroundPhotoName,
                Latitude = source.Latitude,
                Longitude = source.Longitude,
                HumidityText = source.HumidityText,
                WindSpeedText = source.WindSpeedText,
                FeelsLikeText = source.FeelsLikeText,
                UpdatedAtText = source.UpdatedAtText,
                StatusMessage = source.StatusMessage,
                TimezoneOffsetSeconds = source.TimezoneOffsetSeconds
            };

            foreach (ForecastDayViewModel day in source.ForecastDays)
            {
                clone.ForecastDays.Add(new ForecastDayViewModel
                {
                    DayLabel = day.DayLabel,
                    Icon = day.Icon,
                    TemperatureRange = day.TemperatureRange
                });
            }

            foreach (ForecastDayViewModel day in source.ExtendedForecastDays)
            {
                clone.ExtendedForecastDays.Add(new ForecastDayViewModel
                {
                    DayLabel = day.DayLabel,
                    Icon = day.Icon,
                    TemperatureRange = day.TemperatureRange
                });
            }

            foreach (HourlyWeatherPointViewModel point in source.HourlyPoints)
            {
                clone.HourlyPoints.Add(new HourlyWeatherPointViewModel
                {
                    DayLabel = point.DayLabel,
                    TimeLabel = point.TimeLabel,
                    PeriodLabel = point.PeriodLabel,
                    Temperature = point.Temperature,
                    WindSpeedKilometersPerHour = point.WindSpeedKilometersPerHour,
                    PrecipitationPercent = point.PrecipitationPercent,
                    ForecastUnixTime = point.ForecastUnixTime,
                    FullLabel = point.FullLabel
                });
            }

            foreach (HourlyWeatherPointViewModel point in source.TimelinePoints)
            {
                clone.TimelinePoints.Add(new HourlyWeatherPointViewModel
                {
                    DayLabel = point.DayLabel,
                    TimeLabel = point.TimeLabel,
                    PeriodLabel = point.PeriodLabel,
                    Temperature = point.Temperature,
                    WindSpeedKilometersPerHour = point.WindSpeedKilometersPerHour,
                    PrecipitationPercent = point.PrecipitationPercent,
                    ForecastUnixTime = point.ForecastUnixTime,
                    FullLabel = point.FullLabel
                });
            }

            foreach (DailyForecastDetailViewModel detail in source.DailyDetails)
            {
                clone.DailyDetails.Add(new DailyForecastDetailViewModel
                {
                    DayLabel = detail.DayLabel,
                    Icon = detail.Icon,
                    TemperatureRange = detail.TemperatureRange,
                    MorningSummary = detail.MorningSummary,
                    EveningSummary = detail.EveningSummary
                });
            }

            return clone;
        }

        private static string GetApiKey()
        {
            string apiKey = ConfigurationManager.AppSettings["OpenWeatherApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "BURAYA_OPENWEATHER_API_ANAHTARI")
            {
                throw new InvalidOperationException("OpenWeather API anahtar\u0131 eksik. App.config i\u00e7indeki OpenWeatherApiKey de\u011ferini doldurun.");
            }

            return apiKey.Trim();
        }

        private static async Task<OpenWeatherLocation> FindLocationAsync(string city, string apiKey)
        {
            string requestUrl = OpenWeatherApiUrl + "/geo/1.0/direct?q=" +
                Uri.EscapeDataString(city) +
                "&limit=1&appid=" + Uri.EscapeDataString(apiKey);

            List<OpenWeatherLocation> locations = await GetJsonAsync<List<OpenWeatherLocation>>(requestUrl);

            if (locations == null || locations.Count == 0)
            {
                throw new InvalidOperationException("\u015eehir bulunamad\u0131. L\u00fctfen farkl\u0131 bir \u015fehir ad\u0131 deneyin.");
            }

            return locations[0];
        }

        private static Task<OpenWeatherCurrentResponse> GetCurrentWeatherAsync(OpenWeatherLocation location, string apiKey)
        {
            string requestUrl = OpenWeatherApiUrl + "/data/2.5/weather?lat=" +
                location.Latitude.ToString(CultureInfo.InvariantCulture) +
                "&lon=" + location.Longitude.ToString(CultureInfo.InvariantCulture) +
                "&appid=" + Uri.EscapeDataString(apiKey) +
                "&units=metric&lang=tr";

            return GetJsonAsync<OpenWeatherCurrentResponse>(requestUrl);
        }

        private static Task<OpenWeatherForecastResponse> GetForecastAsync(OpenWeatherLocation location, string apiKey)
        {
            string requestUrl = OpenWeatherApiUrl + "/data/2.5/forecast?lat=" +
                location.Latitude.ToString(CultureInfo.InvariantCulture) +
                "&lon=" + location.Longitude.ToString(CultureInfo.InvariantCulture) +
                "&appid=" + Uri.EscapeDataString(apiKey) +
                "&units=metric&lang=tr";

            return GetJsonAsync<OpenWeatherForecastResponse>(requestUrl);
        }

        private static async Task<T> GetJsonAsync<T>(string requestUrl)
        {
            using (HttpResponseMessage response = await HttpClient.GetAsync(requestUrl))
            {
                if (!response.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException(BuildServiceErrorMessage(response.StatusCode));
                }

                using (Stream stream = await response.Content.ReadAsStreamAsync())
                {
                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(T));
                    return (T)serializer.ReadObject(stream);
                }
            }
        }

        private static string BuildServiceErrorMessage(HttpStatusCode statusCode)
        {
            switch (statusCode)
            {
                case HttpStatusCode.Unauthorized:
                    return "OpenWeather API anahtar\u0131 ge\u00e7ersiz g\u00f6r\u00fcn\u00fcyor.";
                case HttpStatusCode.NotFound:
                    return "Hava durumu servisi yan\u0131t vermedi.";
                case (HttpStatusCode)429:
                    return "OpenWeather sorgu limiti doldu. Biraz sonra tekrar deneyin.";
                default:
                    return "Hava durumu servisine ula\u015f\u0131lamad\u0131.";
            }
        }

        private static string BuildCityDisplayName(OpenWeatherLocation location, OpenWeatherCurrentResponse current)
        {
            string country = current != null && current.System != null && !string.IsNullOrWhiteSpace(current.System.Country)
                ? current.System.Country
                : location.Country;

            if (string.IsNullOrWhiteSpace(country))
            {
                return location.Name;
            }

            return location.Name + ", " + country;
        }

        private static IEnumerable<ForecastDayViewModel> BuildForecastCards(OpenWeatherForecastResponse forecast, int timezoneOffsetSeconds)
        {
            List<ForecastDayViewModel> items = new List<ForecastDayViewModel>();
            if (forecast == null || forecast.Items == null || forecast.Items.Count == 0)
            {
                return items;
            }

            List<IGrouping<DateTime, OpenWeatherForecastItem>> groups = forecast.Items
                .Where(item => item != null && item.Main != null)
                .GroupBy(item => UnixTimeToLocalDateTime(item.Timestamp, timezoneOffsetSeconds).Date)
                .OrderBy(group => group.Key)
                .Skip(1)
                .Take(5)
                .ToList();

            foreach (IGrouping<DateTime, OpenWeatherForecastItem> group in groups)
            {
                OpenWeatherForecastItem representative = group
                    .OrderBy(item => Math.Abs(UnixTimeToLocalDateTime(item.Timestamp, timezoneOffsetSeconds).Hour - 12))
                    .First();

                OpenWeatherConditionInfo representativeCondition =
                    representative.Weather != null && representative.Weather.Count > 0
                        ? representative.Weather[0]
                        : new OpenWeatherConditionInfo { Id = 801, IconCode = "03d" };

                WeatherPresentation presentation = MapWeather(representativeCondition.Id, representativeCondition.IconCode);

                items.Add(new ForecastDayViewModel
                {
                    DayLabel = FirstCharToUpper(group.Key.ToString("ddd", new CultureInfo("tr-TR"))),
                    Icon = presentation.Icon,
                    TemperatureRange = FormatForecastRange(
                        group.Min(item => item.Main.TemperatureMin),
                        group.Max(item => item.Main.TemperatureMax))
                });
            }

            return items;
        }

        private static IEnumerable<HourlyWeatherPointViewModel> BuildHourlyPoints(OpenWeatherForecastResponse forecast, int timezoneOffsetSeconds)
        {
            List<HourlyWeatherPointViewModel> items = new List<HourlyWeatherPointViewModel>();
            if (forecast == null || forecast.Items == null || forecast.Items.Count == 0)
            {
                return items;
            }

            foreach (IGrouping<DateTime, OpenWeatherForecastItem> group in GetDailyForecastGroups(forecast, timezoneOffsetSeconds))
            {
                DateTime day = group.Key;
                OpenWeatherForecastItem morningItem = SelectClosestForecastItem(group, 9, timezoneOffsetSeconds);
                OpenWeatherForecastItem eveningItem = SelectClosestForecastItem(group, 21, timezoneOffsetSeconds);

                items.Add(CreateHourlyPoint(day, morningItem, timezoneOffsetSeconds, "Sabah"));
                items.Add(CreateHourlyPoint(day, eveningItem, timezoneOffsetSeconds, "Ak\u015fam"));
            }

            return items;
        }

        private static IEnumerable<HourlyWeatherPointViewModel> BuildTimelinePoints(OpenWeatherForecastResponse forecast, int timezoneOffsetSeconds)
        {
            List<HourlyWeatherPointViewModel> items = new List<HourlyWeatherPointViewModel>();
            if (forecast == null || forecast.Items == null || forecast.Items.Count == 0)
            {
                return items;
            }

            foreach (OpenWeatherForecastItem item in forecast.Items
                .Where(forecastItem => forecastItem != null && forecastItem.Main != null)
                .OrderBy(forecastItem => forecastItem.Timestamp)
                .Take(32))
            {
                items.Add(CreateTimelinePoint(item, timezoneOffsetSeconds));
            }

            return items;
        }

        private static IEnumerable<DailyForecastDetailViewModel> BuildDailyDetails(OpenWeatherForecastResponse forecast, int timezoneOffsetSeconds)
        {
            List<DailyForecastDetailViewModel> items = new List<DailyForecastDetailViewModel>();
            if (forecast == null || forecast.Items == null || forecast.Items.Count == 0)
            {
                return items;
            }

            foreach (IGrouping<DateTime, OpenWeatherForecastItem> group in GetDailyForecastGroups(forecast, timezoneOffsetSeconds))
            {
                OpenWeatherForecastItem morningItem = SelectClosestForecastItem(group, 9, timezoneOffsetSeconds);
                OpenWeatherForecastItem eveningItem = SelectClosestForecastItem(group, 21, timezoneOffsetSeconds);
                OpenWeatherForecastItem representative = SelectClosestForecastItem(group, 12, timezoneOffsetSeconds);
                OpenWeatherConditionInfo representativeCondition =
                    representative != null && representative.Weather != null && representative.Weather.Count > 0
                        ? representative.Weather[0]
                        : new OpenWeatherConditionInfo { Id = 801, IconCode = "03d" };
                WeatherPresentation presentation = MapWeather(representativeCondition.Id, representativeCondition.IconCode);

                items.Add(new DailyForecastDetailViewModel
                {
                    DayLabel = FirstCharToUpper(group.Key.ToString("ddd", new CultureInfo("tr-TR"))),
                    Icon = presentation.Icon,
                    TemperatureRange = FormatForecastRange(
                        group.Min(item => item.Main.TemperatureMin),
                        group.Max(item => item.Main.TemperatureMax)),
                    MorningSummary = BuildPeriodSummary(morningItem, timezoneOffsetSeconds, "Sabah"),
                    EveningSummary = BuildPeriodSummary(eveningItem, timezoneOffsetSeconds, "Ak\u015fam")
                });
            }

            return items;
        }

        private static string FormatForecastRange(double minValue, double maxValue)
        {
            return Math.Round(maxValue).ToString(CultureInfo.InvariantCulture) +
                "\u00b0 / " +
                Math.Round(minValue).ToString(CultureInfo.InvariantCulture) +
                "\u00b0";
        }

        private static IEnumerable<ForecastDayViewModel> CloneForecastDays(IEnumerable<ForecastDayViewModel> source)
        {
            List<ForecastDayViewModel> items = new List<ForecastDayViewModel>();
            if (source == null)
            {
                return items;
            }

            foreach (ForecastDayViewModel day in source)
            {
                items.Add(new ForecastDayViewModel
                {
                    DayLabel = day.DayLabel,
                    Icon = day.Icon,
                    TemperatureRange = day.TemperatureRange
                });
            }

            return items;
        }

        private static IEnumerable<IGrouping<DateTime, OpenWeatherForecastItem>> GetDailyForecastGroups(OpenWeatherForecastResponse forecast, int timezoneOffsetSeconds)
        {
            return forecast.Items
                .Where(item => item != null && item.Main != null)
                .GroupBy(item => UnixTimeToLocalDateTime(item.Timestamp, timezoneOffsetSeconds).Date)
                .OrderBy(group => group.Key)
                .Skip(1)
                .Take(5)
                .ToList();
        }

        private static OpenWeatherForecastItem SelectClosestForecastItem(IEnumerable<OpenWeatherForecastItem> items, int targetHour, int timezoneOffsetSeconds)
        {
            return items
                .OrderBy(item => Math.Abs(UnixTimeToLocalDateTime(item.Timestamp, timezoneOffsetSeconds).Hour - targetHour))
                .ThenBy(item => item.Timestamp)
                .FirstOrDefault();
        }

        private static HourlyWeatherPointViewModel CreateHourlyPoint(DateTime day, OpenWeatherForecastItem item, int timezoneOffsetSeconds, string periodLabel)
        {
            DateTime localTime = item != null
                ? UnixTimeToLocalDateTime(item.Timestamp, timezoneOffsetSeconds)
                : day;

            return new HourlyWeatherPointViewModel
            {
                DayLabel = FirstCharToUpper(day.ToString("ddd", new CultureInfo("tr-TR"))),
                TimeLabel = item != null ? localTime.ToString("HH:mm", new CultureInfo("tr-TR")) : "--:--",
                PeriodLabel = periodLabel,
                Temperature = item != null && item.Main != null ? Math.Round(item.Main.Temperature, 1) : 0,
                WindSpeedKilometersPerHour = item != null ? Math.Round((item.Wind != null ? item.Wind.Speed : 0d) * 3.6d, 1) : 0,
                PrecipitationPercent = item != null ? Math.Round(item.PrecipitationProbability * 100d, 1) : 0,
                ForecastUnixTime = item != null ? item.Timestamp : 0,
                FullLabel = item != null
                    ? FirstCharToUpper(localTime.ToString("ddd dd MMM HH:mm", new CultureInfo("tr-TR")))
                    : FirstCharToUpper(day.ToString("ddd dd MMM HH:mm", new CultureInfo("tr-TR")))
            };
        }

        private static HourlyWeatherPointViewModel CreateTimelinePoint(OpenWeatherForecastItem item, int timezoneOffsetSeconds)
        {
            DateTime localTime = UnixTimeToLocalDateTime(item.Timestamp, timezoneOffsetSeconds);

            return new HourlyWeatherPointViewModel
            {
                DayLabel = FirstCharToUpper(localTime.ToString("ddd", new CultureInfo("tr-TR"))),
                TimeLabel = localTime.ToString("HH:mm", new CultureInfo("tr-TR")),
                PeriodLabel = BuildPeriodOfDayLabel(localTime.Hour),
                Temperature = Math.Round(item.Main.Temperature, 1),
                WindSpeedKilometersPerHour = Math.Round((item.Wind != null ? item.Wind.Speed : 0d) * 3.6d, 1),
                PrecipitationPercent = Math.Round(item.PrecipitationProbability * 100d, 1),
                ForecastUnixTime = item.Timestamp,
                FullLabel = FirstCharToUpper(localTime.ToString("ddd dd MMM HH:mm", new CultureInfo("tr-TR")))
            };
        }

        private static string BuildPeriodOfDayLabel(int hour)
        {
            if (hour < 6)
            {
                return "Gece";
            }

            if (hour < 12)
            {
                return "Sabah";
            }

            if (hour < 18)
            {
                return "Oglen";
            }

            return "Aksam";
        }

        private static string BuildPeriodSummary(OpenWeatherForecastItem item, int timezoneOffsetSeconds, string periodLabel)
        {
            if (item == null || item.Main == null)
            {
                return periodLabel + ": veri yok";
            }

            double windSpeedKilometersPerHour = (item.Wind != null ? item.Wind.Speed : 0d) * 3.6d;
            DateTime localTime = UnixTimeToLocalDateTime(item.Timestamp, timezoneOffsetSeconds);
            return string.Format(
                CultureInfo.GetCultureInfo("tr-TR"),
                "{0} {1}  {2:N0}\u00b0  Ya\u011f\u0131\u015f %{3:N0}  R\u00fczg\u00e2r {4:N0} km/sa",
                periodLabel,
                localTime.ToString("HH:mm", new CultureInfo("tr-TR")),
                Math.Round(item.Main.Temperature),
                Math.Round(item.PrecipitationProbability * 100d),
                Math.Round(windSpeedKilometersPerHour));
        }

        private static string FormatTemperature(double value)
        {
            return Math.Round(value).ToString(CultureInfo.InvariantCulture) + "\u00b0C";
        }

        private static string FormatWind(double metersPerSecond)
        {
            double kilometersPerHour = metersPerSecond * 3.6d;
            return Math.Round(kilometersPerHour).ToString(CultureInfo.InvariantCulture) + " km/sa";
        }

        private static string FormatUpdatedAt(long unixTimestamp, int timezoneOffsetSeconds)
        {
            return UnixTimeToLocalDateTime(unixTimestamp, timezoneOffsetSeconds)
                .ToString("dd.MM.yyyy HH:mm", new CultureInfo("tr-TR"));
        }

        private static DateTime UnixTimeToLocalDateTime(long unixTimestamp, int timezoneOffsetSeconds)
        {
            return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                .AddSeconds(unixTimestamp + timezoneOffsetSeconds);
        }

        private static string FirstCharToUpper(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            return char.ToUpper(value[0], new CultureInfo("tr-TR")) + value.Substring(1);
        }

        private static string ToTitleCase(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "Bilinmiyor";
            }

            TextInfo textInfo = new CultureInfo("tr-TR").TextInfo;
            return textInfo.ToTitleCase(value.Trim());
        }

        private static string SelectDynamicBackgroundKey(string baseKey, double windSpeed, int weatherId, string iconCode)
        {
            bool isNight = !string.IsNullOrWhiteSpace(iconCode) && iconCode.EndsWith("n", StringComparison.OrdinalIgnoreCase);

            if (weatherId >= 300 && weatherId < 500)
            {
                return "drizzle";
            }

            if (weatherId == 800 && isNight)
            {
                return "clear-night";
            }

            if ((weatherId == 803 || weatherId == 804) && !isNight)
            {
                return "overcast";
            }

            if (windSpeed >= 10d && weatherId < 300)
            {
                return "windy";
            }

            return baseKey;
        }

        private static WeatherPresentation MapWeather(int weatherId, string iconCode)
        {
            bool isNight = !string.IsNullOrWhiteSpace(iconCode) && iconCode.EndsWith("n", StringComparison.OrdinalIgnoreCase);

            if (weatherId >= 200 && weatherId < 300)
            {
                return new WeatherPresentation { Description = "F\u0131rt\u0131nal\u0131", Icon = "\u26a1", BackgroundKey = "storm" };
            }

            if (weatherId >= 300 && weatherId < 500)
            {
                return new WeatherPresentation { Description = "Hafif Ya\u011fmurlu", Icon = "\u2602", BackgroundKey = "drizzle" };
            }

            if (weatherId >= 500 && weatherId < 600)
            {
                return new WeatherPresentation { Description = "Ya\u011fmurlu", Icon = "\u2602", BackgroundKey = "rain" };
            }

            if (weatherId >= 600 && weatherId < 700)
            {
                return new WeatherPresentation { Description = "Karl\u0131", Icon = "\u2744", BackgroundKey = "snow" };
            }

            if (weatherId >= 700 && weatherId < 800)
            {
                return new WeatherPresentation { Description = "Sisli", Icon = "\u3030", BackgroundKey = "fog" };
            }

            if (weatherId == 800)
            {
                return new WeatherPresentation
                {
                    Description = isNight ? "A\u00e7\u0131k Gece" : "A\u00e7\u0131k",
                    Icon = isNight ? "\u263e" : "\u2600",
                    BackgroundKey = isNight ? "clear-night" : "sunny"
                };
            }

            if (weatherId == 801 || weatherId == 802)
            {
                return new WeatherPresentation
                {
                    Description = "Par\u00e7al\u0131 Bulutlu",
                    Icon = isNight ? "\u2601" : "\u26c5",
                    BackgroundKey = "partly-cloudy"
                };
            }

            if (weatherId == 803 || weatherId == 804)
            {
                return new WeatherPresentation
                {
                    Description = "Kapal\u0131",
                    Icon = "\u2601",
                    BackgroundKey = isNight ? "cloudy" : "overcast"
                };
            }

            return new WeatherPresentation
            {
                Description = "Bulutlu",
                Icon = "\u2601",
                BackgroundKey = "cloudy"
            };
        }

        private static WeatherPresentation MapOpenMeteoWeather(int weatherCode)
        {
            switch (weatherCode)
            {
                case 0:
                    return new WeatherPresentation { Description = "Açık", Icon = "\u2600", BackgroundKey = "sunny" };
                case 1:
                case 2:
                    return new WeatherPresentation { Description = "Parçalı Bulutlu", Icon = "\u26c5", BackgroundKey = "partly-cloudy" };
                case 3:
                    return new WeatherPresentation { Description = "Kapalı", Icon = "\u2601", BackgroundKey = "overcast" };
                case 45:
                case 48:
                    return new WeatherPresentation { Description = "Sisli", Icon = "\u3030", BackgroundKey = "fog" };
                case 51:
                case 53:
                case 55:
                case 56:
                case 57:
                    return new WeatherPresentation { Description = "Çisenti", Icon = "\u2602", BackgroundKey = "drizzle" };
                case 61:
                case 63:
                case 65:
                case 66:
                case 67:
                case 80:
                case 81:
                case 82:
                    return new WeatherPresentation { Description = "Yağmurlu", Icon = "\u2602", BackgroundKey = "rain" };
                case 71:
                case 73:
                case 75:
                case 77:
                case 85:
                case 86:
                    return new WeatherPresentation { Description = "Karlı", Icon = "\u2744", BackgroundKey = "snow" };
                case 95:
                case 96:
                case 99:
                    return new WeatherPresentation { Description = "Fırtınalı", Icon = "\u26a1", BackgroundKey = "storm" };
                default:
                    return new WeatherPresentation { Description = "Bulutlu", Icon = "\u2601", BackgroundKey = "cloudy" };
            }
        }

        private sealed class CacheEntry
        {
            public DateTime ExpiresAtUtc { get; set; }

            public WeatherViewModel ViewModel { get; set; }
        }
    }
}
