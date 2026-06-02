using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XHavaDurumu
{
    [DesignerCategory("Form")]
    public partial class Form1 : Form
    {
        private const string PlaceholderText = "\u015eehir ad\u0131 yaz\u0131n...";
        private readonly WeatherService weatherService = new WeatherService();
        private bool isDarkTheme;
        private string currentBackgroundKey = "partly-cloudy";
        private int currentBackgroundVariant;
        private string currentBackgroundPhotoName;
        private Bitmap currentBackgroundImage;
        private WeatherViewModel currentWeather;

        public Form1()
        {
            InitializeComponent();
            AutoScaleMode = AutoScaleMode.None;
            LoadMetricIcons();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            ApplyPlaceholder();
            ApplyTheme(false);
            RenderDesignPreview();

            if (IsInDesignMode())
            {
                return;
            }

            await LoadWeatherAsync("\u0130stanbul");
        }

        private void TxtSehir_Enter(object sender, EventArgs e)
        {
            if (txtSehir.Text == PlaceholderText)
            {
                txtSehir.Text = string.Empty;
                txtSehir.ForeColor = GetPrimaryTextColor();
            }
        }

        private void TxtSehir_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSehir.Text))
            {
                ApplyPlaceholder();
            }
        }

        private async void BtnGetir_Click(object sender, EventArgs e)
        {
            await SearchRequestedWeatherAsync();
        }

        private void BtnTema_Click(object sender, EventArgs e)
        {
            ApplyTheme(!isDarkTheme);
        }

        private async void TxtSehir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;
            await SearchRequestedWeatherAsync();
        }

        private void BtnGrafikGoster_Click(object sender, EventArgs e)
        {
            if (currentWeather == null || currentWeather.HourlyPoints == null || currentWeather.HourlyPoints.Count == 0)
            {
                SetStatus("Grafik için önce geçerli bir şehir sorgulayın.");
                return;
            }

            using (Form2 chartForm = new Form2(currentWeather, isDarkTheme))
            {
                chartForm.ShowDialog(this);
            }
        }

        private async Task SearchRequestedWeatherAsync()
        {
            string city = txtSehir.Text.Trim();

            if (string.IsNullOrWhiteSpace(city) || city == PlaceholderText)
            {
                SetStatus("L\u00fctfen bir \u015fehir ad\u0131 girin.");
                txtSehir.Focus();
                return;
            }

            await LoadWeatherAsync(city);
        }

        private async Task LoadWeatherAsync(string city)
        {
            ToggleLoadingState(true, city);

            try
            {
                WeatherViewModel weather = await weatherService.GetWeatherAsync(city);
                currentWeather = weather;
                ApplyWeatherToUi(weather);
                SetStatus(weather.StatusMessage);
            }
            catch (Exception ex)
            {
                SetStatus(ex.Message);
            }
            finally
            {
                ToggleLoadingState(false, city);
            }
        }

        private void ApplyWeatherToUi(WeatherViewModel weather)
        {
            lblCity.Text = weather.CityDisplayName;
            lblTemperature.Text = weather.TemperatureText;
            lblCondition.Text = weather.ConditionText;
            lblWeatherIcon.Text = weather.WeatherIcon;
            lblHumidityValue.Text = weather.HumidityText;
            lblWindValue.Text = weather.WindSpeedText;
            lblFeelsLikeValue.Text = weather.FeelsLikeText;
            lblUpdatedAt.Text = "G\u00fcncellendi: " + weather.UpdatedAtText;

            UpdateMainCardLayout();
            UpdateWeatherBackground(weather);
            RenderForecastCards(weather);
        }

        private void RenderForecastCards(WeatherViewModel weather)
        {
            flowForecast.SuspendLayout();
            flowForecast.Controls.Clear();

            foreach (ForecastDayViewModel day in weather.ForecastDays)
            {
                flowForecast.Controls.Add(CreateForecastCard(day));
            }

            flowForecast.ResumeLayout();
        }

        private Control CreateForecastCard(ForecastDayViewModel day)
        {
            TransparanPanel card = new TransparanPanel
            {
                Size = new Size(146, 92),
                Margin = new Padding(0, 0, 10, 0),
                CornerRadius = 16,
                PanelColor = GetPanelColor(),
                BorderColor = GetBorderColor(),
                BackColor = Color.Transparent
            };

            Label title = new Label
            {
                AutoSize = false,
                Text = day.DayLabel,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                ForeColor = GetPrimaryTextColor(),
                BackColor = Color.Transparent,
                Location = new Point(10, 10),
                Size = new Size(126, 18)
            };

            Label icon = new Label
            {
                AutoSize = false,
                Text = day.Icon,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Emoji", 18F),
                ForeColor = GetPrimaryTextColor(),
                BackColor = Color.Transparent,
                Location = new Point(28, 28),
                Size = new Size(90, 26)
            };

            Label temp = new Label
            {
                AutoSize = false,
                Text = day.TemperatureRange,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = GetSecondaryTextColor(),
                BackColor = Color.Transparent,
                Location = new Point(10, 66),
                Size = new Size(126, 18)
            };

            card.Controls.Add(title);
            card.Controls.Add(icon);
            card.Controls.Add(temp);
            return card;
        }

        private void RenderDesignPreview()
        {
            lblCity.Text = "\u0130stanbul, TR";
            lblTemperature.Text = "24\u00b0C";
            lblCondition.Text = "Par\u00e7al\u0131 bulutlu";
            lblWeatherIcon.Text = "\u2601";
            lblHumidityValue.Text = "65%";
            lblWindValue.Text = "12 km/sa";
            lblFeelsLikeValue.Text = "20\u00b0C";
            lblUpdatedAt.Text = "G\u00fcncellendi: y\u00fckleniyor...";
            lblWeatherIcon.Visible = true;

            UpdateMainCardLayout();
            SetDynamicBackground("partly-cloudy", 1, "cloudy.jpg");
            SetStatus("\u0130stanbul i\u00e7in \u00f6rnek g\u00f6r\u00fcn\u00fcm haz\u0131rlan\u0131yor...");
        }

        private void ToggleLoadingState(bool isLoading, string city)
        {
            btnGetir.Enabled = !isLoading;
            btnGetir.Text = isLoading ? "Y\u00fckleniyor..." : "Sorgula";

            if (isLoading)
            {
                SetStatus(city + " i\u00e7in hava durumu getiriliyor...");
            }
        }

        private void ApplyPlaceholder()
        {
            txtSehir.Text = PlaceholderText;
            txtSehir.ForeColor = Color.FromArgb(130, 138, 145);
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        private void UpdateWeatherBackground(WeatherViewModel weather)
        {
            SetDynamicBackground(
                string.IsNullOrWhiteSpace(weather.BackgroundKey) ? "cloudy" : weather.BackgroundKey,
                weather.BackgroundVariant,
                weather.BackgroundPhotoName);
        }

        private void UpdateMainCardLayout()
        {
            FitLabelFont(lblCity, 21f, 15f);
            FitLabelFont(lblCondition, 16f, 11f);

            Size citySize = TextRenderer.MeasureText(
                lblCity.Text,
                lblCity.Font,
                new Size(lblCity.Width, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

            lblCity.Height = Math.Max(30, Math.Min(citySize.Height, 72));

            int nextTop = lblCity.Bottom + 8;
            lblTemperature.Location = new Point(lblTemperature.Left, nextTop);

            int conditionTop = lblTemperature.Bottom + 4;
            lblCondition.Location = new Point(lblCondition.Left, conditionTop);

            int updatedTop = lblCondition.Bottom + 10;
            lblUpdatedAt.Location = new Point(lblUpdatedAt.Left, updatedTop);
        }

        private static void FitLabelFont(Label label, float maxSize, float minSize)
        {
            for (float fontSize = maxSize; fontSize >= minSize; fontSize -= 0.5f)
            {
                Font trialFont = new Font(label.Font.FontFamily, fontSize, label.Font.Style);
                Size textSize = TextRenderer.MeasureText(
                    label.Text,
                    trialFont,
                    new Size(label.Width, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

                if (textSize.Width <= label.Width && textSize.Height <= 72)
                {
                    label.Font = trialFont;
                    return;
                }

                trialFont.Dispose();
            }
        }

        private void ApplyTheme(bool darkTheme)
        {
            isDarkTheme = darkTheme;

            btnTema.Text = darkTheme ? "A\u00e7\u0131k Tema" : "Koyu Tema";
            btnTema.BackColor = darkTheme ? Color.FromArgb(38, 48, 62) : Color.FromArgb(239, 244, 250);
            btnTema.ForeColor = darkTheme ? Color.White : Color.FromArgb(24, 43, 73);

            btnGrafikGoster.BackColor = darkTheme ? Color.FromArgb(24, 34, 48) : Color.FromArgb(226, 236, 247);
            btnGrafikGoster.ForeColor = darkTheme ? Color.White : Color.FromArgb(24, 43, 73);

            btnGetir.BackColor = darkTheme ? Color.FromArgb(232, 240, 250) : Color.FromArgb(18, 37, 63);
            btnGetir.ForeColor = darkTheme ? Color.FromArgb(18, 37, 63) : Color.White;

            txtSehir.BackColor = darkTheme ? Color.FromArgb(20, 27, 38) : Color.White;
            if (txtSehir.Text != PlaceholderText)
            {
                txtSehir.ForeColor = GetPrimaryTextColor();
            }

            ApplyPanelStyle(pnlSearch);
            ApplyPanelStyle(pnlMainCard);
            ApplyPanelStyle(pnlHumidity);
            ApplyPanelStyle(pnlWind);
            ApplyPanelStyle(pnlFeelsLike);

            lblSearchTitle.ForeColor = GetPrimaryTextColor();
            lblSearchHint.ForeColor = GetSecondaryTextColor();
            lblTodayBadge.ForeColor = GetSecondaryTextColor();
            lblCity.ForeColor = GetPrimaryTextColor();
            lblTemperature.ForeColor = GetPrimaryTextColor();
            lblCondition.ForeColor = GetPrimaryTextColor();
            lblWeatherIcon.ForeColor = GetPrimaryTextColor();
            lblHumidityValue.ForeColor = GetPrimaryTextColor();
            lblWindValue.ForeColor = GetPrimaryTextColor();
            lblFeelsLikeValue.ForeColor = GetPrimaryTextColor();
            lblHumidityIcon.ForeColor = GetPrimaryTextColor();

            lblUpdatedAt.ForeColor = GetSecondaryTextColor();
            lblHumidityTitle.ForeColor = GetSecondaryTextColor();
            lblWindTitle.ForeColor = GetSecondaryTextColor();
            lblFeelsLikeTitle.ForeColor = GetSecondaryTextColor();
            lblStatus.ForeColor = darkTheme ? Color.FromArgb(225, 231, 239) : Color.FromArgb(241, 245, 249);
            lblHighlightsTitle.ForeColor = darkTheme ? Color.White : Color.WhiteSmoke;
            lblForecastTitle.ForeColor = darkTheme ? Color.White : Color.WhiteSmoke;
            LoadMetricIcons();

            SetDynamicBackground(currentBackgroundKey, currentBackgroundVariant, currentBackgroundPhotoName);

            if (currentWeather != null)
            {
                RenderForecastCards(currentWeather);
            }
        }

        private void ApplyPanelStyle(TransparanPanel panel)
        {
            panel.PanelColor = GetPanelColor();
            panel.BorderColor = GetBorderColor();
        }

        private Color GetPanelColor()
        {
            return isDarkTheme ? Color.FromArgb(188, 11, 18, 28) : Color.FromArgb(220, 255, 255, 255);
        }

        private Color GetBorderColor()
        {
            return isDarkTheme ? Color.FromArgb(90, 255, 255, 255) : Color.FromArgb(65, 33, 56, 90);
        }

        private Color GetPrimaryTextColor()
        {
            return isDarkTheme ? Color.White : Color.FromArgb(24, 43, 73);
        }

        private Color GetSecondaryTextColor()
        {
            return isDarkTheme ? Color.FromArgb(200, 212, 224) : Color.FromArgb(96, 105, 118);
        }

        private void LoadMetricIcons()
        {
            LoadIconIntoPictureBox(picWindIcon, "wind-modern.png", GetIconTintColor());
            LoadIconIntoPictureBox(picFeelsLikeIcon, "thermometer-modern.png", GetIconTintColor());
        }

        private static void LoadIconIntoPictureBox(PictureBox pictureBox, string fileName, Color iconColor)
        {
            if (pictureBox == null || pictureBox.Width <= 0 || pictureBox.Height <= 0)
            {
                return;
            }

            string iconPath = FindAssetPath(fileName);
            if (string.IsNullOrWhiteSpace(iconPath) || !File.Exists(iconPath))
            {
                return;
            }

            using (Image source = Image.FromFile(iconPath))
            {
                Bitmap bitmap = new Bitmap(pictureBox.Width, pictureBox.Height);

                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    graphics.Clear(Color.Transparent);
                    graphics.DrawImage(source, new Rectangle(0, 0, pictureBox.Width, pictureBox.Height));
                }

                for (int x = 0; x < bitmap.Width; x++)
                {
                    for (int y = 0; y < bitmap.Height; y++)
                    {
                        Color pixel = bitmap.GetPixel(x, y);
                        if (pixel.A == 0)
                        {
                            continue;
                        }

                        bitmap.SetPixel(x, y, Color.FromArgb(pixel.A, iconColor.R, iconColor.G, iconColor.B));
                    }
                }

                if (pictureBox.Image != null)
                {
                    pictureBox.Image.Dispose();
                }

                pictureBox.Image = bitmap;
            }
        }

        private static string FindAssetPath(string fileName)
        {
            string current = AppDomain.CurrentDomain.BaseDirectory;

            for (int i = 0; i < 6 && !string.IsNullOrWhiteSpace(current); i++)
            {
                string candidate = Path.Combine(current, "Assets", fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                DirectoryInfo parent = Directory.GetParent(current);
                current = parent == null ? null : parent.FullName;
            }

            return null;
        }

        private Color GetIconTintColor()
        {
            return isDarkTheme ? Color.White : Color.FromArgb(24, 43, 73);
        }

        private void SetDynamicBackground(string backgroundKey, int backgroundVariant, string backgroundPhotoName)
        {
            currentBackgroundKey = string.IsNullOrWhiteSpace(backgroundKey) ? "cloudy" : backgroundKey;
            currentBackgroundVariant = Math.Max(0, Math.Min(backgroundVariant, 2));
            currentBackgroundPhotoName = backgroundPhotoName;
            Bitmap newBackground = TryCreatePhotoBackground(
                Math.Max(ClientSize.Width, 1),
                Math.Max(ClientSize.Height, 1),
                currentBackgroundKey,
                currentBackgroundVariant,
                isDarkTheme,
                currentBackgroundPhotoName)
                ?? CreateWeatherBackground(
                    Math.Max(ClientSize.Width, 1),
                    Math.Max(ClientSize.Height, 1),
                    currentBackgroundKey,
                    currentBackgroundVariant,
                    isDarkTheme);

            Image oldBackground = BackgroundImage;
            currentBackgroundImage = newBackground;
            BackgroundImage = currentBackgroundImage;

            if (oldBackground != null && !ReferenceEquals(oldBackground, currentBackgroundImage))
            {
                oldBackground.Dispose();
            }
        }

        private static Bitmap CreateWeatherBackground(int width, int height, string backgroundKey, int backgroundVariant, bool darkTheme)
        {
            Bitmap bitmap = new Bitmap(width, height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                Color topColor;
                Color bottomColor;
                int variant = Math.Max(0, Math.Min(backgroundVariant, 2));

                switch (backgroundKey)
                {
                    case "sunny":
                        topColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(35, 32, 21) : Color.FromArgb(255, 195, 85))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(42, 35, 18) : Color.FromArgb(255, 171, 92))
                                : (darkTheme ? Color.FromArgb(48, 36, 20) : Color.FromArgb(255, 212, 110));
                        bottomColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(12, 12, 12) : Color.FromArgb(255, 242, 210))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(14, 14, 16) : Color.FromArgb(255, 231, 196))
                                : (darkTheme ? Color.FromArgb(16, 15, 14) : Color.FromArgb(255, 246, 224));
                        break;
                    case "clear-night":
                        topColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(4, 8, 16) : Color.FromArgb(26, 44, 70))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(7, 10, 22) : Color.FromArgb(32, 51, 84))
                                : (darkTheme ? Color.FromArgb(12, 10, 24) : Color.FromArgb(45, 55, 96));
                        bottomColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(10, 12, 20) : Color.FromArgb(68, 92, 118))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(13, 15, 24) : Color.FromArgb(73, 84, 124))
                                : (darkTheme ? Color.FromArgb(18, 16, 28) : Color.FromArgb(84, 90, 136));
                        break;
                    case "drizzle":
                        topColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(22, 31, 42) : Color.FromArgb(120, 148, 171))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(26, 32, 40) : Color.FromArgb(110, 139, 165))
                                : (darkTheme ? Color.FromArgb(30, 34, 44) : Color.FromArgb(132, 156, 176));
                        bottomColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(8, 12, 18) : Color.FromArgb(204, 218, 227))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(10, 13, 18) : Color.FromArgb(194, 209, 221))
                                : (darkTheme ? Color.FromArgb(12, 15, 20) : Color.FromArgb(216, 226, 234));
                        break;
                    case "night":
                        topColor = darkTheme ? Color.FromArgb(5, 10, 18) : Color.FromArgb(44, 62, 80);
                        bottomColor = darkTheme ? Color.FromArgb(18, 20, 30) : Color.FromArgb(99, 116, 138);
                        break;
                    case "windy":
                        topColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(24, 34, 42) : Color.FromArgb(123, 166, 188))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(22, 30, 40) : Color.FromArgb(111, 160, 182))
                                : (darkTheme ? Color.FromArgb(28, 37, 46) : Color.FromArgb(137, 176, 196));
                        bottomColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(10, 14, 18) : Color.FromArgb(221, 232, 238))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(12, 15, 20) : Color.FromArgb(213, 226, 233))
                                : (darkTheme ? Color.FromArgb(14, 18, 22) : Color.FromArgb(228, 236, 241));
                        break;
                    case "rain":
                        topColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(20, 28, 38) : Color.FromArgb(98, 125, 149))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(17, 25, 35) : Color.FromArgb(88, 117, 142))
                                : (darkTheme ? Color.FromArgb(24, 30, 42) : Color.FromArgb(108, 132, 154));
                        bottomColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(7, 10, 15) : Color.FromArgb(187, 205, 219))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(9, 12, 17) : Color.FromArgb(180, 199, 214))
                                : (darkTheme ? Color.FromArgb(12, 14, 18) : Color.FromArgb(194, 210, 223));
                        break;
                    case "overcast":
                        topColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(28, 31, 36) : Color.FromArgb(145, 156, 170))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(30, 33, 37) : Color.FromArgb(136, 148, 163))
                                : (darkTheme ? Color.FromArgb(33, 35, 40) : Color.FromArgb(155, 165, 176));
                        bottomColor = variant == 0
                            ? (darkTheme ? Color.FromArgb(12, 12, 14) : Color.FromArgb(225, 231, 236))
                            : variant == 1
                                ? (darkTheme ? Color.FromArgb(14, 14, 16) : Color.FromArgb(219, 225, 231))
                                : (darkTheme ? Color.FromArgb(16, 16, 18) : Color.FromArgb(231, 236, 240));
                        break;
                    case "storm":
                        topColor = darkTheme ? Color.FromArgb(6, 6, 8) : Color.FromArgb(68, 84, 99);
                        bottomColor = darkTheme ? Color.FromArgb(20, 22, 24) : Color.FromArgb(139, 152, 164);
                        break;
                    case "snow":
                        topColor = darkTheme ? Color.FromArgb(39, 44, 53) : Color.FromArgb(225, 235, 246);
                        bottomColor = darkTheme ? Color.FromArgb(12, 14, 18) : Color.FromArgb(252, 254, 255);
                        break;
                    case "fog":
                        topColor = darkTheme ? Color.FromArgb(37, 39, 42) : Color.FromArgb(189, 195, 199);
                        bottomColor = darkTheme ? Color.FromArgb(12, 12, 14) : Color.FromArgb(232, 236, 240);
                        break;
                    case "partly-cloudy":
                        topColor = darkTheme ? Color.FromArgb(24, 35, 48) : Color.FromArgb(115, 170, 235);
                        bottomColor = darkTheme ? Color.FromArgb(8, 12, 18) : Color.FromArgb(239, 247, 255);
                        break;
                    default:
                        topColor = darkTheme ? Color.FromArgb(24, 28, 34) : Color.FromArgb(136, 153, 166);
                        bottomColor = darkTheme ? Color.FromArgb(8, 10, 12) : Color.FromArgb(231, 237, 241);
                        break;
                }

                using (LinearGradientBrush brush = new LinearGradientBrush(
                    new Rectangle(0, 0, width, height),
                    topColor,
                    bottomColor,
                    LinearGradientMode.Vertical))
                {
                    graphics.FillRectangle(brush, 0, 0, width, height);
                }

            }

            return bitmap;
        }

        private static Bitmap TryCreatePhotoBackground(int width, int height, string backgroundKey, int backgroundVariant, bool darkTheme, string preferredPhotoName)
        {
            string photoPath = FindBackgroundPhotoPath(preferredPhotoName)
                ?? FindBackgroundPhotoPath(GetBackgroundPhotoFileName(backgroundKey));
            if (string.IsNullOrWhiteSpace(photoPath) || !File.Exists(photoPath))
            {
                return null;
            }

            Bitmap bitmap = new Bitmap(width, height);

            using (Image source = Image.FromFile(photoPath))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                Rectangle target = new Rectangle(0, 0, width, height);
                RectangleF sourceRect = CalculateCoverSourceRectangle(
                    source.Width,
                    source.Height,
                    width,
                    height,
                    backgroundVariant);
                graphics.DrawImage(source, target, sourceRect, GraphicsUnit.Pixel);

                using (LinearGradientBrush overlay = new LinearGradientBrush(
                    target,
                    GetVariantOverlayStart(backgroundKey, backgroundVariant, darkTheme),
                    GetVariantOverlayEnd(backgroundKey, backgroundVariant, darkTheme),
                    LinearGradientMode.Vertical))
                {
                    graphics.FillRectangle(overlay, target);
                }

                ApplyPhotoVariantFinish(graphics, target, backgroundKey, backgroundVariant, darkTheme);

            }

            return bitmap;
        }

        private static void ApplyPhotoVariantFinish(Graphics graphics, Rectangle target, string backgroundKey, int backgroundVariant, bool darkTheme)
        {
            int variant = Math.Max(0, Math.Min(backgroundVariant, 2));

            if (variant == 1)
            {
                using (LinearGradientBrush sideLight = new LinearGradientBrush(
                    target,
                    Color.FromArgb(darkTheme ? 26 : 34, 255, 255, 255),
                    Color.FromArgb(0, 255, 255, 255),
                    LinearGradientMode.Horizontal))
                {
                    graphics.FillRectangle(sideLight, target);
                }
            }

            if (variant == 2)
            {
                using (LinearGradientBrush horizonGlow = new LinearGradientBrush(
                    new Rectangle(target.X, target.Y + (target.Height / 2), target.Width, target.Height / 2),
                    Color.FromArgb(darkTheme ? 22 : 38, 255, 244, 218),
                    Color.FromArgb(0, 255, 244, 218),
                    LinearGradientMode.Vertical))
                {
                    graphics.FillRectangle(horizonGlow, target);
                }
            }

            if (backgroundKey == "snow" && variant != 0)
            {
                using (SolidBrush frost = new SolidBrush(Color.FromArgb(darkTheme ? 24 : 36, 255, 255, 255)))
                {
                    graphics.FillRectangle(frost, 0, 0, target.Width, target.Height);
                }
            }

            if ((backgroundKey == "rain" || backgroundKey == "drizzle" || backgroundKey == "storm") && variant == 2)
            {
                using (SolidBrush mist = new SolidBrush(Color.FromArgb(darkTheme ? 18 : 28, 210, 224, 235)))
                {
                    graphics.FillRectangle(mist, 0, target.Height / 3, target.Width, target.Height / 2);
                }
            }
        }

        private static Color GetVariantOverlayStart(string backgroundKey, int backgroundVariant, bool darkTheme)
        {
            int variant = Math.Max(0, Math.Min(backgroundVariant, 2));

            if (darkTheme)
            {
                return variant == 0
                    ? Color.FromArgb(130, 0, 0, 0)
                    : variant == 1
                        ? Color.FromArgb(112, 8, 10, 18)
                        : Color.FromArgb(136, 12, 12, 24);
            }

            if (backgroundKey == "sunny")
            {
                return variant == 0
                    ? Color.FromArgb(70, 8, 15, 28)
                    : variant == 1
                        ? Color.FromArgb(64, 72, 48, 16)
                        : Color.FromArgb(82, 78, 40, 18);
            }

            if (backgroundKey == "clear-night" || backgroundKey == "night")
            {
                return variant == 0
                    ? Color.FromArgb(72, 8, 15, 28)
                    : variant == 1
                        ? Color.FromArgb(76, 12, 18, 38)
                        : Color.FromArgb(84, 22, 18, 44);
            }

            return variant == 0
                ? Color.FromArgb(74, 8, 15, 28)
                : variant == 1
                    ? Color.FromArgb(82, 14, 20, 34)
                    : Color.FromArgb(70, 6, 24, 28);
        }

        private static Color GetVariantOverlayEnd(string backgroundKey, int backgroundVariant, bool darkTheme)
        {
            int variant = Math.Max(0, Math.Min(backgroundVariant, 2));

            if (darkTheme)
            {
                return variant == 0
                    ? Color.FromArgb(176, 0, 0, 0)
                    : variant == 1
                        ? Color.FromArgb(162, 2, 4, 10)
                        : Color.FromArgb(184, 0, 0, 0);
            }

            if (backgroundKey == "sunny")
            {
                return variant == 0
                    ? Color.FromArgb(116, 8, 15, 28)
                    : variant == 1
                        ? Color.FromArgb(110, 86, 60, 24)
                        : Color.FromArgb(122, 94, 66, 28);
            }

            if (backgroundKey == "clear-night" || backgroundKey == "night")
            {
                return variant == 0
                    ? Color.FromArgb(112, 8, 15, 28)
                    : variant == 1
                        ? Color.FromArgb(124, 10, 16, 36)
                        : Color.FromArgb(132, 20, 18, 42);
            }

            return variant == 0
                ? Color.FromArgb(116, 8, 15, 28)
                : variant == 1
                    ? Color.FromArgb(124, 18, 24, 40)
                    : Color.FromArgb(112, 8, 30, 34);
        }

        private static RectangleF CalculateCoverSourceRectangle(int imageWidth, int imageHeight, int targetWidth, int targetHeight, int backgroundVariant)
        {
            float imageRatio = (float)imageWidth / imageHeight;
            float targetRatio = (float)targetWidth / targetHeight;
            int variant = Math.Max(0, Math.Min(backgroundVariant, 2));

            if (imageRatio > targetRatio)
            {
                float scaledWidth = imageHeight * targetRatio;
                float maxX = Math.Max(imageWidth - scaledWidth, 0f);
                float x = variant == 0
                    ? 0f
                    : variant == 1
                        ? maxX / 2f
                        : maxX;
                return new RectangleF(x, 0, scaledWidth, imageHeight);
            }

            float scaledHeight = imageWidth / targetRatio;
            float maxY = Math.Max(imageHeight - scaledHeight, 0f);
            float y = variant == 0
                ? 0f
                : variant == 1
                    ? maxY / 2f
                    : maxY;
            return new RectangleF(0, y, imageWidth, scaledHeight);
        }

        private static string GetBackgroundPhotoFileName(string backgroundKey)
        {
            switch (backgroundKey)
            {
                case "sunny":
                    return "sunny.jpg";
                case "drizzle":
                    return "rain.jpg";
                case "overcast":
                    return "cloudy.jpg";
                case "partly-cloudy":
                case "cloudy":
                case "windy":
                    return "cloudy.jpg";
                case "clear-night":
                    return "night.jpg";
                case "rain":
                    return "rain.jpg";
                case "storm":
                    return "storm.jpg";
                case "snow":
                    return "snow.jpg";
                case "fog":
                    return "fog.jpg";
                case "night":
                    return "night.jpg";
                default:
                    return "cloudy.jpg";
            }
        }

        private static string FindBackgroundPhotoPath(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return null;
            }

            string current = AppDomain.CurrentDomain.BaseDirectory;

            for (int i = 0; i < 6 && !string.IsNullOrWhiteSpace(current); i++)
            {
                string candidate = Path.Combine(current, "Backgrounds", fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                candidate = Path.Combine(current, "Resources", fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                DirectoryInfo parent = Directory.GetParent(current);
                current = parent == null ? null : parent.FullName;
            }

            return null;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            UpdateMainCardLayout();

            if (!IsDisposed && ClientSize.Width > 0 && ClientSize.Height > 0)
            {
                SetDynamicBackground(currentBackgroundKey, currentBackgroundVariant, currentBackgroundPhotoName);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (currentBackgroundImage != null)
            {
                currentBackgroundImage.Dispose();
                currentBackgroundImage = null;
            }

            base.OnFormClosed(e);
        }

        private bool IsInDesignMode()
        {
            return LicenseManager.UsageMode == LicenseUsageMode.Designtime
                || DesignMode
                || (Site != null && Site.DesignMode);
        }
    }
}
