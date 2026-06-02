using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace XHavaDurumu
{
    public partial class Form2 : Form
    {
        private readonly WeatherViewModel weather;
        private readonly List<HourlyWeatherPointViewModel> hourlyPoints;
        private readonly List<DailyForecastDetailViewModel> dailyDetails;
        private bool isDarkTheme;
        private GraphMode currentGraphMode = GraphMode.Temperature;

        public Form2(WeatherViewModel weather, bool isDarkTheme)
        {
            this.weather = weather ?? new WeatherViewModel();
            hourlyPoints = this.weather.HourlyPoints ?? new List<HourlyWeatherPointViewModel>();
            dailyDetails = this.weather.DailyDetails ?? new List<DailyForecastDetailViewModel>();
            this.isDarkTheme = isDarkTheme;

            InitializeComponent();
            AutoScaleMode = AutoScaleMode.None;
        }

        private enum GraphMode
        {
            Temperature,
            Precipitation,
            Wind
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            ApplyTheme();
            FillHeader();
            RenderForecastCards();
            SelectGraph(GraphMode.Temperature);
        }

        private void BtnTemaDegistir_Click(object sender, EventArgs e)
        {
            isDarkTheme = !isDarkTheme;
            ApplyTheme();
            FillHeader();
            RenderForecastCards();
            PopulateChart();
        }

        private void BtnSicaklik_Click(object sender, EventArgs e)
        {
            SelectGraph(GraphMode.Temperature);
        }

        private void BtnYagis_Click(object sender, EventArgs e)
        {
            SelectGraph(GraphMode.Precipitation);
        }

        private void BtnRuzgar_Click(object sender, EventArgs e)
        {
            SelectGraph(GraphMode.Wind);
        }

        private void BtnHarita_Click(object sender, EventArgs e)
        {
            if (!HasMapCoordinates())
            {
                MessageBox.Show(
                    "Bu şehir için harita koordinatı bulunamadı.",
                    "Harita",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (WeatherMapForm mapForm = new WeatherMapForm(weather, isDarkTheme))
            {
                mapForm.ShowDialog(this);
            }
        }

        private void SelectGraph(GraphMode graphMode)
        {
            currentGraphMode = graphMode;
            ApplyGraphButtonStyles();
            PopulateChart();
        }

        private void ApplyTheme()
        {
            Color formBackColor = isDarkTheme ? Color.FromArgb(7, 12, 20) : Color.FromArgb(236, 242, 248);
            Color panelColor = isDarkTheme ? Color.FromArgb(200, 13, 19, 30) : Color.FromArgb(232, 255, 255, 255);
            Color borderColor = isDarkTheme ? Color.FromArgb(86, 255, 255, 255) : Color.FromArgb(55, 40, 64, 96);
            Color primaryText = GetPrimaryTextColor();
            Color secondaryText = GetSecondaryTextColor();

            BackColor = formBackColor;
            pnlContainer.PanelColor = panelColor;
            pnlContainer.BorderColor = borderColor;

            lblBigTemp.ForeColor = primaryText;
            lblCity.ForeColor = primaryText;
            lblHeaderTitle.ForeColor = primaryText;
            lblCondition.ForeColor = primaryText;
            lblWeatherIcon.ForeColor = primaryText;

            lblMetricInfo.ForeColor = secondaryText;
            lblHeaderMeta.ForeColor = secondaryText;
            lblChartCaption.ForeColor = secondaryText;
            lblInsightTitle.ForeColor = primaryText;
            lblInsightSubtitle.ForeColor = secondaryText;

            ApplyInsightPanelTheme(pnlInsightPrimary);
            ApplyInsightPanelTheme(pnlInsightSecondary);
            ApplyInsightPanelTheme(pnlInsightTertiary);

            btnTemaDegistir.Text = isDarkTheme ? "A\u00e7\u0131k Tema" : "Koyu Tema";
            btnTemaDegistir.BackColor = isDarkTheme ? Color.FromArgb(37, 48, 64) : Color.FromArgb(239, 244, 250);
            btnTemaDegistir.ForeColor = isDarkTheme ? Color.White : Color.FromArgb(24, 43, 73);
            btnHarita.BackColor = isDarkTheme ? Color.FromArgb(30, 43, 60) : Color.FromArgb(230, 244, 255);
            btnHarita.ForeColor = isDarkTheme ? Color.White : Color.FromArgb(24, 43, 73);
            btnHarita.FlatAppearance.BorderSize = 1;
            btnHarita.FlatAppearance.BorderColor = isDarkTheme
                ? Color.FromArgb(86, 140, 201, 255)
                : Color.FromArgb(72, 64, 130, 188);
            btnHarita.Enabled = HasMapCoordinates();
            btnHarita.Text = HasMapCoordinates() ? "Haritay\u0131 A\u00e7" : "Konum Yok";

            ApplyGraphButtonStyles();
            UpdateInsightCards();
        }

        private void FillHeader()
        {
            HourlyWeatherPointViewModel firstPoint = hourlyPoints.FirstOrDefault() ?? new HourlyWeatherPointViewModel();
            lblWeatherIcon.Text = string.IsNullOrWhiteSpace(weather.WeatherIcon) ? "\u2600" : weather.WeatherIcon;
            lblBigTemp.Text = weather.TemperatureText;
            lblMetricInfo.Text =
                "\u0130lk nokta: " + SafeText(firstPoint.DayLabel) + " " + SafeText(firstPoint.PeriodLabel) + Environment.NewLine +
                "Ya\u011f\u0131\u015f: " + firstPoint.PrecipitationPercent.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + "%" + Environment.NewLine +
                "R\u00fczg\u00e2r: " + firstPoint.WindSpeedKilometersPerHour.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + " km/sa";
            lblHeaderTitle.Text = "5 g\u00fcnl\u00fck g\u00f6r\u00fcn\u00fcm";
            lblHeaderMeta.Text = weather.CityDisplayName + Environment.NewLine + "G\u00fcncellendi: " + SafeText(weather.UpdatedAtText);
            lblCondition.Text = SafeText(weather.ConditionText);
            lblCity.Text = weather.CityDisplayName;
            lblInsightTitle.Text = "H\u0131zl\u0131 bak\u0131\u015f";
            lblInsightSubtitle.Text = "Se\u00e7ilen metri\u011fin \u00f6zetini ve 5 g\u00fcnl\u00fck tahmin kartlar\u0131n\u0131 ayn\u0131 ekranda g\u00f6r.";
            UpdateHeaderLayout();
        }

        private void PopulateChart()
        {
            chartForecast.Series.Clear();
            chartForecast.ChartAreas.Clear();
            chartForecast.Legends.Clear();
            chartForecast.Titles.Clear();

            Color chartBackColor = isDarkTheme ? Color.FromArgb(15, 22, 32) : Color.FromArgb(250, 252, 255);
            Color axisColor = isDarkTheme ? Color.FromArgb(228, 235, 244) : Color.FromArgb(78, 92, 114);
            Color gridColor = isDarkTheme ? Color.FromArgb(44, 58, 78) : Color.FromArgb(225, 232, 240);
            Color seriesColor = GetSeriesColor();

            chartForecast.BackColor = chartBackColor;
            chartForecast.BorderlineColor = Color.Transparent;
            chartForecast.Palette = ChartColorPalette.None;
            chartForecast.AntiAliasing = AntiAliasingStyles.All;
            chartForecast.TextAntiAliasingQuality = TextAntiAliasingQuality.High;

            ChartArea area = new ChartArea("AnaAlan");
            area.BackColor = chartBackColor;
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.LabelStyle.ForeColor = axisColor;
            area.AxisX.LabelStyle.Angle = -28;
            area.AxisX.LineColor = Color.Transparent;
            area.AxisX.LabelStyle.Font = new Font("Segoe UI Semibold", 8.8F, FontStyle.Bold);
            area.AxisX.IsMarginVisible = true;
            area.AxisX.MajorTickMark.LineColor = Color.Transparent;

            area.AxisY.MajorGrid.LineColor = gridColor;
            area.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            area.AxisY.LabelStyle.ForeColor = axisColor;
            area.AxisY.LineColor = Color.Transparent;
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8.8F);
            area.AxisY.MajorTickMark.LineColor = Color.Transparent;
            area.AxisY.IsStartedFromZero = false;

            chartForecast.ChartAreas.Add(area);

            Series areaSeries = CreateAreaSeries(seriesColor);
            Series lineSeries = CreateLineSeries(GetSeriesTitle(), seriesColor, GetSeriesToolTipFormat());

            foreach (HourlyWeatherPointViewModel point in hourlyPoints)
            {
                double value = GetPointValue(point);
                string axisLabel = BuildAxisLabel(point);
                string toolTip = string.Format(
                    CultureInfo.GetCultureInfo("tr-TR"),
                    GetSeriesToolTipFormat(),
                    value,
                    axisLabel);

                DataPoint areaPoint = new DataPoint();
                areaPoint.AxisLabel = axisLabel;
                areaPoint.YValues = new[] { value };
                areaPoint.ToolTip = toolTip;
                areaSeries.Points.Add(areaPoint);

                DataPoint linePoint = new DataPoint();
                linePoint.AxisLabel = axisLabel;
                linePoint.YValues = new[] { value };
                linePoint.Label = FormatPointLabel(value);
                linePoint.LabelForeColor = GetPrimaryTextColor();
                linePoint.Font = new Font("Segoe UI Semibold", 8.2F, FontStyle.Bold);
                linePoint.ToolTip = toolTip;
                lineSeries.Points.Add(linePoint);
            }

            ConfigureAxisRange(area, lineSeries.Points.Select(point => point.YValues[0]).ToList());
            chartForecast.Series.Add(areaSeries);
            chartForecast.Series.Add(lineSeries);
            lblChartCaption.Text = GetChartCaption();
            UpdateInsightCards();
        }

        private void ConfigureAxisRange(ChartArea area, List<double> values)
        {
            if (values == null || values.Count == 0)
            {
                area.AxisY.Minimum = 0;
                area.AxisY.Maximum = 10;
                return;
            }

            double min = values.Min();
            double max = values.Max();
            double padding = Math.Max((max - min) * 0.20d, 2d);

            if (currentGraphMode == GraphMode.Precipitation)
            {
                area.AxisY.Minimum = 0;
                area.AxisY.Maximum = Math.Min(100, Math.Ceiling(max + 10));
                return;
            }

            area.AxisY.Minimum = Math.Floor(min - padding);
            area.AxisY.Maximum = Math.Ceiling(max + padding);
        }

        private void RenderForecastCards()
        {
            flowForecastDays.SuspendLayout();
            flowForecastDays.Controls.Clear();

            IEnumerable<DailyForecastDetailViewModel> items = dailyDetails;
            if (!items.Any())
            {
                items = BuildFallbackDetails();
            }

            foreach (DailyForecastDetailViewModel day in items.Take(5))
            {
                flowForecastDays.Controls.Add(CreateForecastCard(day));
            }

            flowForecastDays.ResumeLayout();
        }

        private IEnumerable<DailyForecastDetailViewModel> BuildFallbackDetails()
        {
            return weather.ForecastDays.Take(5).Select(day => new DailyForecastDetailViewModel
            {
                DayLabel = day.DayLabel,
                Icon = day.Icon,
                TemperatureRange = day.TemperatureRange,
                MorningSummary = "Sabah: veri yok",
                EveningSummary = "Ak\u015fam: veri yok"
            });
        }

        private Control CreateForecastCard(DailyForecastDetailViewModel day)
        {
            TransparanPanel card = new TransparanPanel
            {
                Size = new Size(168, 118),
                Margin = new Padding(0, 0, 10, 0),
                CornerRadius = 18,
                PanelColor = isDarkTheme ? Color.FromArgb(175, 19, 28, 40) : Color.FromArgb(220, 246, 248, 252),
                BorderColor = isDarkTheme ? Color.FromArgb(80, 255, 255, 255) : Color.FromArgb(45, 40, 64, 96),
                BackColor = Color.Transparent
            };

            Label dayLabel = new Label
            {
                AutoSize = false,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 9.4F, FontStyle.Bold),
                ForeColor = GetPrimaryTextColor(),
                Text = day.DayLabel + "  " + day.Icon,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(12, 10),
                Size = new Size(144, 20)
            };

            Label tempLabel = new Label
            {
                AutoSize = false,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
                ForeColor = GetPrimaryTextColor(),
                Text = day.TemperatureRange,
                TextAlign = ContentAlignment.MiddleLeft,
                Location = new Point(12, 34),
                Size = new Size(144, 18)
            };

            Label morningLabel = new Label
            {
                AutoSize = false,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.2F),
                ForeColor = GetSecondaryTextColor(),
                Text = day.MorningSummary,
                Location = new Point(12, 58),
                Size = new Size(144, 24)
            };

            Label eveningLabel = new Label
            {
                AutoSize = false,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 8.2F),
                ForeColor = GetSecondaryTextColor(),
                Text = day.EveningSummary,
                Location = new Point(12, 86),
                Size = new Size(144, 24)
            };

            card.Controls.Add(dayLabel);
            card.Controls.Add(tempLabel);
            card.Controls.Add(morningLabel);
            card.Controls.Add(eveningLabel);
            return card;
        }

        private void ApplyGraphButtonStyles()
        {
            StyleGraphButton(btnSicaklik, GraphMode.Temperature, Color.FromArgb(255, 138, 61));
            StyleGraphButton(btnYagis, GraphMode.Precipitation, Color.FromArgb(0, 168, 255));
            StyleGraphButton(btnRuzgar, GraphMode.Wind, Color.FromArgb(0, 190, 165));
        }

        private void StyleGraphButton(Button button, GraphMode graphMode, Color accent)
        {
            bool isSelected = currentGraphMode == graphMode;
            button.BackColor = isSelected
                ? Color.FromArgb(isDarkTheme ? 82 : 58, accent.R, accent.G, accent.B)
                : (isDarkTheme ? Color.FromArgb(22, 31, 44) : Color.FromArgb(244, 247, 251));
            button.ForeColor = isSelected ? GetPrimaryTextColor() : GetSecondaryTextColor();
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = isSelected
                ? Color.FromArgb(150, accent.R, accent.G, accent.B)
                : (isDarkTheme ? Color.FromArgb(65, 255, 255, 255) : Color.FromArgb(36, 40, 64, 96));
            button.FlatAppearance.MouseDownBackColor = button.BackColor;
            button.FlatAppearance.MouseOverBackColor = button.BackColor;
            button.Font = new Font("Segoe UI Semibold", 10.4F, isSelected ? FontStyle.Bold : FontStyle.Regular);
        }

        private static Series CreateLineSeries(string name, Color color, string toolTipFormat)
        {
            Series series = new Series(name);
            series.ChartType = SeriesChartType.Spline;
            series.BorderWidth = 4;
            series.Color = color;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;
            series.MarkerColor = color;
            series.MarkerBorderColor = Color.White;
            series.MarkerBorderWidth = 2;
            series.XValueType = ChartValueType.String;
            series.YValueType = ChartValueType.Double;
            series.IsValueShownAsLabel = false;
            series.ToolTip = toolTipFormat;
            return series;
        }

        private static Series CreateAreaSeries(Color color)
        {
            Series series = new Series("Alan");
            series.ChartType = SeriesChartType.SplineArea;
            series.Color = Color.FromArgb(52, color.R, color.G, color.B);
            series.BorderWidth = 0;
            series.IsVisibleInLegend = false;
            series.XValueType = ChartValueType.String;
            series.YValueType = ChartValueType.Double;
            return series;
        }

        private Color GetSeriesColor()
        {
            switch (currentGraphMode)
            {
                case GraphMode.Precipitation:
                    return Color.FromArgb(0, 168, 255);
                case GraphMode.Wind:
                    return Color.FromArgb(0, 190, 165);
                default:
                    return Color.FromArgb(255, 138, 61);
            }
        }

        private string GetSeriesTitle()
        {
            switch (currentGraphMode)
            {
                case GraphMode.Precipitation:
                    return "Ya\u011f\u0131\u015f";
                case GraphMode.Wind:
                    return "R\u00fczg\u00e2r";
                default:
                    return "S\u0131cakl\u0131k";
            }
        }

        private string GetSeriesToolTipFormat()
        {
            switch (currentGraphMode)
            {
                case GraphMode.Precipitation:
                    return "Ya\u011f\u0131\u015f: {0:N0}%\nNokta: {1}";
                case GraphMode.Wind:
                    return "R\u00fczg\u00e2r: {0:N0} km/sa\nNokta: {1}";
                default:
                    return "S\u0131cakl\u0131k: {0:N0}\u00b0C\nNokta: {1}";
            }
        }

        private string GetChartCaption()
        {
            switch (currentGraphMode)
            {
                case GraphMode.Precipitation:
                    return "5 g\u00fcn boyunca sabah ve ak\u015fam ya\u011f\u0131\u015f olas\u0131l\u0131\u011f\u0131";
                case GraphMode.Wind:
                    return "5 g\u00fcn boyunca sabah ve ak\u015fam r\u00fczg\u00e2r h\u0131z\u0131";
                default:
                    return "5 g\u00fcn boyunca sabah ve ak\u015fam s\u0131cakl\u0131k e\u011frisi";
            }
        }

        private double GetPointValue(HourlyWeatherPointViewModel point)
        {
            switch (currentGraphMode)
            {
                case GraphMode.Precipitation:
                    return point.PrecipitationPercent;
                case GraphMode.Wind:
                    return point.WindSpeedKilometersPerHour;
                default:
                    return point.Temperature;
            }
        }

        private string FormatPointLabel(double value)
        {
            switch (currentGraphMode)
            {
                case GraphMode.Precipitation:
                    return value.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + "%";
                case GraphMode.Wind:
                    return value.ToString("N0", CultureInfo.GetCultureInfo("tr-TR"));
                default:
                    return value.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + "\u00b0";
            }
        }

        private static string BuildAxisLabel(HourlyWeatherPointViewModel point)
        {
            return SafeText(point.DayLabel) + Environment.NewLine + SafeText(point.PeriodLabel) + " " + SafeText(point.TimeLabel);
        }

        private bool HasMapCoordinates()
        {
            return weather != null && (weather.Latitude != 0d || weather.Longitude != 0d);
        }

        private Color GetPrimaryTextColor()
        {
            return isDarkTheme ? Color.White : Color.FromArgb(24, 43, 73);
        }

        private Color GetSecondaryTextColor()
        {
            return isDarkTheme ? Color.FromArgb(192, 206, 220) : Color.FromArgb(100, 110, 122);
        }

        private static string SafeText(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : value;
        }

        private void ApplyInsightPanelTheme(TransparanPanel panel)
        {
            panel.PanelColor = isDarkTheme ? Color.FromArgb(168, 18, 26, 38) : Color.FromArgb(228, 249, 251, 255);
            panel.BorderColor = isDarkTheme ? Color.FromArgb(76, 255, 255, 255) : Color.FromArgb(42, 40, 64, 96);
        }

        private void UpdateInsightCards()
        {
            List<double> values = hourlyPoints.Select(GetPointValue).ToList();
            if (values.Count == 0)
            {
                SetInsightCard(lblInsightPrimaryTitle, lblInsightPrimaryValue, lblInsightPrimaryMeta, "Ba\u015flang\u0131\u00e7", "-", "Veri bulunamad\u0131");
                SetInsightCard(lblInsightSecondaryTitle, lblInsightSecondaryValue, lblInsightSecondaryMeta, "Zirve", "-", "Veri bulunamad\u0131");
                SetInsightCard(lblInsightTertiaryTitle, lblInsightTertiaryValue, lblInsightTertiaryMeta, "Ortalama", "-", "Veri bulunamad\u0131");
                return;
            }

            HourlyWeatherPointViewModel firstPoint = hourlyPoints.First();
            HourlyWeatherPointViewModel peakPoint = hourlyPoints.OrderByDescending(GetPointValue).First();
            double average = values.Average();

            SetInsightCard(
                lblInsightPrimaryTitle,
                lblInsightPrimaryValue,
                lblInsightPrimaryMeta,
                currentGraphMode == GraphMode.Temperature ? "\u0130lk s\u0131cakl\u0131k" : currentGraphMode == GraphMode.Precipitation ? "\u0130lk ya\u011f\u0131\u015f" : "\u0130lk r\u00fczg\u00e2r",
                FormatInsightValue(GetPointValue(firstPoint)),
                BuildAxisLabel(firstPoint));

            SetInsightCard(
                lblInsightSecondaryTitle,
                lblInsightSecondaryValue,
                lblInsightSecondaryMeta,
                currentGraphMode == GraphMode.Temperature ? "En y\u00fcksek" : currentGraphMode == GraphMode.Precipitation ? "En olas\u0131" : "En g\u00fc\u00e7l\u00fc",
                FormatInsightValue(GetPointValue(peakPoint)),
                BuildAxisLabel(peakPoint));

            SetInsightCard(
                lblInsightTertiaryTitle,
                lblInsightTertiaryValue,
                lblInsightTertiaryMeta,
                "Ortalama",
                FormatInsightValue(average),
                hourlyPoints.Count.ToString(CultureInfo.InvariantCulture) + " noktan\u0131n ortalamas\u0131");
        }

        private void SetInsightCard(Label title, Label value, Label meta, string titleText, string valueText, string metaText)
        {
            title.Text = titleText;
            title.ForeColor = GetSecondaryTextColor();
            value.Text = valueText;
            value.ForeColor = GetPrimaryTextColor();
            meta.Text = metaText;
            meta.ForeColor = GetSecondaryTextColor();
        }

        private string FormatInsightValue(double value)
        {
            switch (currentGraphMode)
            {
                case GraphMode.Precipitation:
                    return value.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + "%";
                case GraphMode.Wind:
                    return value.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + " km/sa";
                default:
                    return value.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + "\u00b0C";
            }
        }

        private void UpdateHeaderLayout()
        {
            const int leftPadding = 28;
            const int rightPadding = 28;
            const int topPadding = 22;
            const int rightColumnWidth = 296;
            const int leftColumnMaxWidth = 520;
            const int cardGap = 14;

            btnTemaDegistir.Location = new Point(
                pnlContainer.Width - btnTemaDegistir.Width - rightPadding,
                topPadding);
            btnHarita.Location = new Point(btnTemaDegistir.Left - btnHarita.Width - 12, topPadding);

            int rightColumnLeft = pnlContainer.Width - rightColumnWidth - rightPadding;
            int rightColumnAvailableWidth = btnHarita.Left - 16 - rightColumnLeft;
            if (rightColumnAvailableWidth < 180)
            {
                rightColumnAvailableWidth = rightColumnWidth;
                rightColumnLeft = pnlContainer.Width - rightColumnAvailableWidth - rightPadding;
            }

            lblHeaderTitle.Location = new Point(rightColumnLeft, topPadding);
            lblHeaderTitle.Size = new Size(rightColumnAvailableWidth, 42);

            lblHeaderMeta.Location = new Point(rightColumnLeft, lblHeaderTitle.Bottom + 12);
            lblHeaderMeta.Size = new Size(rightColumnAvailableWidth, 54);

            lblCondition.Location = new Point(rightColumnLeft, lblHeaderMeta.Bottom + 4);
            lblCondition.Size = new Size(rightColumnAvailableWidth, 40);

            lblCity.Location = new Point(leftPadding, 19);
            lblCity.Size = new Size(Math.Min(leftColumnMaxWidth, rightColumnLeft - leftPadding - 28), 28);

            lblWeatherIcon.Location = new Point(leftPadding, 50);
            lblWeatherIcon.Size = new Size(68, 68);

            Size tempSize = TextRenderer.MeasureText(
                lblBigTemp.Text,
                lblBigTemp.Font,
                new Size(220, 100),
                TextFormatFlags.NoPadding);
            lblBigTemp.Location = new Point(lblWeatherIcon.Right + 6, 38);
            lblBigTemp.Size = new Size(Math.Max(120, tempSize.Width + 14), 92);

            int metricLeft = lblBigTemp.Right + 10;
            int metricWidth = Math.Max(170, rightColumnLeft - metricLeft - 28);
            lblMetricInfo.Location = new Point(metricLeft, 52);
            lblMetricInfo.Size = new Size(metricWidth, 96);

            lblInsightTitle.Location = new Point(leftPadding, 164);
            lblInsightTitle.Size = new Size(220, 24);

            lblInsightSubtitle.Location = new Point(leftPadding, 188);
            lblInsightSubtitle.Size = new Size(Math.Max(280, pnlContainer.Width - leftPadding - rightPadding - 320), 20);

            int buttonTop = 165;
            btnRuzgar.Location = new Point(pnlContainer.Width - rightPadding - btnRuzgar.Width, buttonTop);
            btnYagis.Location = new Point(btnRuzgar.Left - 10 - btnYagis.Width, buttonTop);
            btnSicaklik.Location = new Point(btnYagis.Left - 10 - btnSicaklik.Width, buttonTop);

            int cardTop = 222;
            int availableWidth = pnlContainer.Width - leftPadding - rightPadding;
            int cardWidth = (availableWidth - (cardGap * 2)) / 3;
            int cardHeight = 86;

            pnlInsightPrimary.Location = new Point(leftPadding, cardTop);
            pnlInsightPrimary.Size = new Size(cardWidth, cardHeight);
            pnlInsightSecondary.Location = new Point(pnlInsightPrimary.Right + cardGap, cardTop);
            pnlInsightSecondary.Size = new Size(cardWidth, cardHeight);
            pnlInsightTertiary.Location = new Point(pnlInsightSecondary.Right + cardGap, cardTop);
            pnlInsightTertiary.Size = new Size(cardWidth, cardHeight);

            chartForecast.Location = new Point(leftPadding, pnlInsightPrimary.Bottom + 18);
            chartForecast.Size = new Size(availableWidth, 250);

            lblChartCaption.Location = new Point(leftPadding, chartForecast.Bottom + 10);
            lblChartCaption.Size = new Size(availableWidth, 21);

            flowForecastDays.Location = new Point(leftPadding, lblChartCaption.Bottom + 12);
            flowForecastDays.Size = new Size(availableWidth, 118);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (!IsDisposed)
            {
                UpdateHeaderLayout();
            }
        }
    }
}
