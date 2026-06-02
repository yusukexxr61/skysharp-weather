using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace XHavaDurumu
{
    public sealed class WeatherMapForm : Form
    {
        private const int TileSize = 256;
        private const int DefaultZoom = 8;
        private static readonly HttpClient HttpClient = CreateHttpClient();
        private static readonly object TileCacheLock = new object();
        private static readonly Dictionary<string, Bitmap> TileCache = new Dictionary<string, Bitmap>(StringComparer.Ordinal);

        private readonly WeatherViewModel weather;
        private readonly object spatialForecastLock = new object();
        private readonly bool isDarkTheme;
        private readonly Panel headerPanel;
        private readonly PictureBox picTitleIcon;
        private readonly Label lblTitle;
        private readonly Label lblInfo;
        private readonly Button btnBrowserdaAc;
        private readonly Button btnYenile;
        private readonly Panel mapHost;
        private readonly PictureBox picMap;
        private readonly TransparanPanel pnlMetrics;
        private readonly Label lblMetricsTitle;
        private readonly Label lblTempValue;
        private readonly Label lblRainValue;
        private readonly Label lblWindValue;
        private readonly Label lblRadarValue;
        private readonly TransparanPanel pnlLegend;
        private readonly Label lblLegendTitle;
        private readonly Label lblLegendSubtitle;
        private readonly PictureBox picLegendScale;
        private readonly Label lblLegendMin;
        private readonly Label lblLegendMid;
        private readonly Label lblLegendMax;
        private readonly TransparanPanel pnlToolbar;
        private readonly Button btnTemel;
        private readonly Button btnSicaklik;
        private readonly Button btnYagis;
        private readonly Button btnRuzgar;
        private readonly Button btnRadar;
        private readonly TransparanPanel pnlTimeline;
        private readonly Button btnOynat;
        private readonly Label lblTimelineTitle;
        private readonly Label lblTimelineSelection;
        private readonly TrackBar trackTimeline;
        private readonly Label lblTimelineStart;
        private readonly Label lblTimelineMiddle;
        private readonly Label lblTimelineEnd;
        private readonly TransparanPanel pnlStatus;
        private readonly Label lblMapStatus;
        private readonly Label lblAttribution;
        private readonly System.Windows.Forms.Timer resizeDebounceTimer;
        private readonly System.Windows.Forms.Timer playbackTimer;
        private readonly List<MapTimelineSlot> timelineSlots;

        private CancellationTokenSource renderCancellation;
        private Icon mapWindowIcon;
        private int renderVersion;
        private int selectedTimelineIndex;
        private MapOverlayMode currentOverlay = MapOverlayMode.Temperature;
        private bool radarEnabled = true;
        private bool isPlaybackActive;
        private string latestRadarFrameText = "Radar: hazirlaniyor";
        private string overlaySourceText = "Kaynak: Open-Meteo uzamsal tahmin";
        private DateTime radarInfoFetchedUtc = DateTime.MinValue;
        private string radarTileRoot;
        private SpatialForecastGrid spatialForecastGrid;

        public WeatherMapForm(WeatherViewModel weather, bool isDarkTheme)
        {
            this.weather = weather ?? new WeatherViewModel();
            this.isDarkTheme = isDarkTheme;
            timelineSlots = BuildTimelineSlots();
            selectedTimelineIndex = timelineSlots.Count > 0 ? 0 : -1;

            headerPanel = new Panel();
            picTitleIcon = new PictureBox();
            lblTitle = new Label();
            lblInfo = new Label();
            btnBrowserdaAc = new Button();
            btnYenile = new Button();
            mapHost = new Panel();
            picMap = new PictureBox();
            pnlMetrics = new TransparanPanel();
            lblMetricsTitle = new Label();
            lblTempValue = new Label();
            lblRainValue = new Label();
            lblWindValue = new Label();
            lblRadarValue = new Label();
            pnlLegend = new TransparanPanel();
            lblLegendTitle = new Label();
            lblLegendSubtitle = new Label();
            picLegendScale = new PictureBox();
            lblLegendMin = new Label();
            lblLegendMid = new Label();
            lblLegendMax = new Label();
            pnlToolbar = new TransparanPanel();
            btnTemel = new Button();
            btnSicaklik = new Button();
            btnYagis = new Button();
            btnRuzgar = new Button();
            btnRadar = new Button();
            pnlTimeline = new TransparanPanel();
            btnOynat = new Button();
            lblTimelineTitle = new Label();
            lblTimelineSelection = new Label();
            trackTimeline = new TrackBar();
            lblTimelineStart = new Label();
            lblTimelineMiddle = new Label();
            lblTimelineEnd = new Label();
            pnlStatus = new TransparanPanel();
            lblMapStatus = new Label();
            lblAttribution = new Label();
            resizeDebounceTimer = new System.Windows.Forms.Timer();
            playbackTimer = new System.Windows.Forms.Timer();

            InitializeMapUi();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ConfigureTimelineState();
            PopulateMetrics();
            UpdateLegendPanel();
            UpdateTimelineLabels();
            BeginMapRender();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (renderCancellation != null)
                {
                    renderCancellation.Cancel();
                    renderCancellation.Dispose();
                    renderCancellation = null;
                }

                resizeDebounceTimer.Dispose();
                playbackTimer.Dispose();

                Image existingImage = picMap.Image;
                picMap.Image = null;
                if (existingImage != null)
                {
                    existingImage.Dispose();
                }

                Image legendImage = picLegendScale.Image;
                picLegendScale.Image = null;
                if (legendImage != null)
                {
                    legendImage.Dispose();
                }

                Image titleIconImage = picTitleIcon.Image;
                picTitleIcon.Image = null;
                if (titleIconImage != null)
                {
                    titleIconImage.Dispose();
                }

                if (mapWindowIcon != null)
                {
                    mapWindowIcon.Dispose();
                    mapWindowIcon = null;
                }
            }

            base.Dispose(disposing);
        }

        private enum MapOverlayMode
        {
            None,
            Temperature,
            Precipitation,
            Wind
        }

        private void InitializeMapUi()
        {
            SuspendLayout();

            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1040, 700);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterParent;
            Text = "\u015eehir Haritas\u0131";
            LoadMapWindowIcon();

            ApplyTheme();

            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 84;
            headerPanel.Padding = new Padding(18, 14, 18, 12);

            picTitleIcon.BackColor = Color.Transparent;
            picTitleIcon.Location = new Point(18, 10);
            picTitleIcon.Size = new Size(28, 28);
            picTitleIcon.SizeMode = PictureBoxSizeMode.Zoom;

            lblTitle.AutoSize = false;
            lblTitle.Location = new Point(54, 10);
            lblTitle.Size = new Size(524, 26);
            lblTitle.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);

            lblInfo.AutoSize = false;
            lblInfo.Location = new Point(18, 39);
            lblInfo.Size = new Size(860, 28);
            lblInfo.Font = new Font("Segoe UI", 9.3F);

            ConfigureActionButton(btnBrowserdaAc, "Tarayicida Ac", BtnBrowserdaAc_Click);
            ConfigureActionButton(btnYenile, "Yenile", BtnYenile_Click);

            mapHost.Dock = DockStyle.Fill;
            mapHost.Padding = new Padding(18, 12, 18, 18);

            picMap.Dock = DockStyle.Fill;
            picMap.BackColor = isDarkTheme ? Color.FromArgb(13, 20, 31) : Color.FromArgb(229, 238, 246);
            picMap.SizeMode = PictureBoxSizeMode.Normal;

            ConfigureMetricsPanel();
            ConfigureLegendPanel();
            ConfigureToolbarPanel();
            ConfigureTimelinePanel();
            ConfigureStatusPanel();

            lblAttribution.AutoSize = true;
            lblAttribution.BackColor = Color.Transparent;
            lblAttribution.Font = new Font("Segoe UI", 8.3F);
            lblAttribution.Text = "Kaynaklar: OpenStreetMap, OpenWeather, RainViewer";

            mapHost.Controls.Add(lblAttribution);
            mapHost.Controls.Add(pnlTimeline);
            mapHost.Controls.Add(pnlStatus);
            mapHost.Controls.Add(pnlToolbar);
            mapHost.Controls.Add(pnlLegend);
            mapHost.Controls.Add(pnlMetrics);
            mapHost.Controls.Add(picMap);

            headerPanel.Controls.Add(picTitleIcon);
            headerPanel.Controls.Add(lblTitle);
            headerPanel.Controls.Add(lblInfo);
            headerPanel.Controls.Add(btnBrowserdaAc);
            headerPanel.Controls.Add(btnYenile);

            Controls.Add(mapHost);
            Controls.Add(headerPanel);

            resizeDebounceTimer.Interval = 220;
            resizeDebounceTimer.Tick += ResizeDebounceTimer_Tick;
            playbackTimer.Interval = 850;
            playbackTimer.Tick += PlaybackTimer_Tick;

            Resize += WeatherMapForm_Resize;
            WeatherMapForm_Resize(this, EventArgs.Empty);

            ResumeLayout(false);
        }

        private void ConfigureActionButton(Button button, string text, EventHandler clickHandler)
        {
            button.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button.Size = new Size(132, 36);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.Font = new Font("Segoe UI Semibold", 9.2F, FontStyle.Bold);
            button.Text = text;
            button.UseVisualStyleBackColor = false;
            button.Click += clickHandler;
        }

        private void ConfigureMetricsPanel()
        {
            pnlMetrics.Size = new Size(286, 148);
            pnlMetrics.CornerRadius = 22;
            pnlMetrics.BackColor = Color.Transparent;

            ConfigureMetricLabel(lblMetricsTitle, new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold), new Point(16, 12), new Size(252, 22));
            ConfigureMetricLabel(lblTempValue, new Font("Segoe UI", 9.4F), new Point(16, 42), new Size(254, 22));
            ConfigureMetricLabel(lblRainValue, new Font("Segoe UI", 9.4F), new Point(16, 68), new Size(254, 22));
            ConfigureMetricLabel(lblWindValue, new Font("Segoe UI", 9.4F), new Point(16, 94), new Size(254, 22));
            ConfigureMetricLabel(lblRadarValue, new Font("Segoe UI", 8.6F), new Point(16, 120), new Size(254, 18));

            pnlMetrics.Controls.Add(lblMetricsTitle);
            pnlMetrics.Controls.Add(lblTempValue);
            pnlMetrics.Controls.Add(lblRainValue);
            pnlMetrics.Controls.Add(lblWindValue);
            pnlMetrics.Controls.Add(lblRadarValue);
        }

        private void ConfigureMetricLabel(Label label, Font font, Point location, Size size)
        {
            label.AutoSize = false;
            label.BackColor = Color.Transparent;
            label.Font = font;
            label.Location = location;
            label.Size = size;
        }

        private void ConfigureLegendPanel()
        {
            pnlLegend.Size = new Size(286, 112);
            pnlLegend.CornerRadius = 22;
            pnlLegend.BackColor = Color.Transparent;

            ConfigureMetricLabel(lblLegendTitle, new Font("Segoe UI Semibold", 10F, FontStyle.Bold), new Point(16, 12), new Size(238, 20));
            ConfigureMetricLabel(lblLegendSubtitle, new Font("Segoe UI", 8.6F), new Point(16, 34), new Size(244, 18));

            picLegendScale.Location = new Point(16, 62);
            picLegendScale.Size = new Size(252, 18);
            picLegendScale.BackColor = Color.Transparent;
            picLegendScale.SizeMode = PictureBoxSizeMode.StretchImage;

            ConfigureMetricLabel(lblLegendMin, new Font("Segoe UI", 8.2F), new Point(16, 84), new Size(84, 16));
            lblLegendMin.TextAlign = ContentAlignment.MiddleLeft;
            ConfigureMetricLabel(lblLegendMid, new Font("Segoe UI", 8.2F), new Point(100, 84), new Size(88, 16));
            lblLegendMid.TextAlign = ContentAlignment.MiddleCenter;
            ConfigureMetricLabel(lblLegendMax, new Font("Segoe UI", 8.2F), new Point(190, 84), new Size(78, 16));
            lblLegendMax.TextAlign = ContentAlignment.MiddleRight;

            pnlLegend.Controls.Add(lblLegendTitle);
            pnlLegend.Controls.Add(lblLegendSubtitle);
            pnlLegend.Controls.Add(picLegendScale);
            pnlLegend.Controls.Add(lblLegendMin);
            pnlLegend.Controls.Add(lblLegendMid);
            pnlLegend.Controls.Add(lblLegendMax);
        }

        private void ConfigureToolbarPanel()
        {
            pnlToolbar.Size = new Size(438, 56);
            pnlToolbar.CornerRadius = 20;
            pnlToolbar.BackColor = Color.Transparent;

            ConfigureLayerButton(btnTemel, "Temel", BtnTemel_Click);
            ConfigureLayerButton(btnSicaklik, "Sicaklik", BtnSicaklik_Click);
            ConfigureLayerButton(btnYagis, "Yagis", BtnYagis_Click);
            ConfigureLayerButton(btnRuzgar, "Ruzgar", BtnRuzgar_Click);
            ConfigureLayerButton(btnRadar, "Radar Acik", BtnRadar_Click);

            pnlToolbar.Controls.Add(btnTemel);
            pnlToolbar.Controls.Add(btnSicaklik);
            pnlToolbar.Controls.Add(btnYagis);
            pnlToolbar.Controls.Add(btnRuzgar);
            pnlToolbar.Controls.Add(btnRadar);
        }

        private void ConfigureTimelinePanel()
        {
            pnlTimeline.Size = new Size(708, 108);
            pnlTimeline.CornerRadius = 22;
            pnlTimeline.BackColor = Color.Transparent;

            btnOynat.Size = new Size(74, 34);
            btnOynat.Location = new Point(16, 18);
            btnOynat.FlatStyle = FlatStyle.Flat;
            btnOynat.FlatAppearance.BorderSize = 1;
            btnOynat.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnOynat.Text = "Oynat";
            btnOynat.UseVisualStyleBackColor = false;
            btnOynat.Click += BtnOynat_Click;

            ConfigureMetricLabel(lblTimelineTitle, new Font("Segoe UI Semibold", 9.6F, FontStyle.Bold), new Point(102, 12), new Size(360, 20));
            ConfigureMetricLabel(lblTimelineSelection, new Font("Segoe UI", 8.9F), new Point(102, 34), new Size(398, 18));

            trackTimeline.AutoSize = false;
            trackTimeline.Location = new Point(16, 58);
            trackTimeline.Size = new Size(676, 28);
            trackTimeline.Minimum = 0;
            trackTimeline.Maximum = 0;
            trackTimeline.TickStyle = TickStyle.None;
            trackTimeline.Scroll += TrackTimeline_Scroll;

            ConfigureMetricLabel(lblTimelineStart, new Font("Segoe UI", 8.2F), new Point(16, 82), new Size(156, 16));
            lblTimelineStart.TextAlign = ContentAlignment.MiddleLeft;
            ConfigureMetricLabel(lblTimelineMiddle, new Font("Segoe UI", 8.2F), new Point(260, 82), new Size(188, 16));
            lblTimelineMiddle.TextAlign = ContentAlignment.MiddleCenter;
            ConfigureMetricLabel(lblTimelineEnd, new Font("Segoe UI", 8.2F), new Point(520, 82), new Size(172, 16));
            lblTimelineEnd.TextAlign = ContentAlignment.MiddleRight;

            pnlTimeline.Controls.Add(btnOynat);
            pnlTimeline.Controls.Add(lblTimelineTitle);
            pnlTimeline.Controls.Add(lblTimelineSelection);
            pnlTimeline.Controls.Add(trackTimeline);
            pnlTimeline.Controls.Add(lblTimelineStart);
            pnlTimeline.Controls.Add(lblTimelineMiddle);
            pnlTimeline.Controls.Add(lblTimelineEnd);
        }

        private void ConfigureLayerButton(Button button, string text, EventHandler clickHandler)
        {
            button.Size = new Size(78, 30);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.Font = new Font("Segoe UI Semibold", 8.9F, FontStyle.Bold);
            button.Text = text;
            button.UseVisualStyleBackColor = false;
            button.Click += clickHandler;
        }

        private void ConfigureStatusPanel()
        {
            pnlStatus.Size = new Size(382, 38);
            pnlStatus.CornerRadius = 18;
            pnlStatus.BackColor = Color.Transparent;

            lblMapStatus.AutoSize = false;
            lblMapStatus.BackColor = Color.Transparent;
            lblMapStatus.Font = new Font("Segoe UI", 8.8F);
            lblMapStatus.Location = new Point(14, 8);
            lblMapStatus.Size = new Size(352, 20);
            lblMapStatus.Text = "Harita hazirlaniyor...";

            pnlStatus.Controls.Add(lblMapStatus);
        }

        private void ApplyTheme()
        {
            Color formBackColor = isDarkTheme ? Color.FromArgb(7, 12, 20) : Color.FromArgb(237, 243, 249);
            Color panelColor = isDarkTheme ? Color.FromArgb(18, 26, 39) : Color.White;
            Color titleColor = isDarkTheme ? Color.White : Color.FromArgb(24, 43, 73);
            Color infoColor = isDarkTheme ? Color.FromArgb(192, 206, 220) : Color.FromArgb(98, 110, 126);
            Color buttonBack = isDarkTheme ? Color.FromArgb(32, 46, 64) : Color.FromArgb(230, 244, 255);
            Color buttonBorder = isDarkTheme ? Color.FromArgb(90, 140, 201, 255) : Color.FromArgb(84, 64, 130, 188);
            Color overlayPanelColor = isDarkTheme ? Color.FromArgb(178, 13, 20, 31) : Color.FromArgb(218, 255, 255, 255);
            Color overlayBorderColor = isDarkTheme ? Color.FromArgb(82, 255, 255, 255) : Color.FromArgb(42, 40, 64, 96);

            BackColor = formBackColor;
            headerPanel.BackColor = panelColor;
            mapHost.BackColor = formBackColor;
            lblTitle.ForeColor = titleColor;
            lblInfo.ForeColor = infoColor;
            lblMapStatus.ForeColor = infoColor;
            lblAttribution.ForeColor = infoColor;
            lblMetricsTitle.ForeColor = titleColor;
            lblTempValue.ForeColor = infoColor;
            lblRainValue.ForeColor = infoColor;
            lblWindValue.ForeColor = infoColor;
            lblRadarValue.ForeColor = infoColor;
            lblLegendTitle.ForeColor = titleColor;
            lblLegendSubtitle.ForeColor = infoColor;
            lblLegendMin.ForeColor = infoColor;
            lblLegendMid.ForeColor = infoColor;
            lblLegendMax.ForeColor = infoColor;
            lblTimelineTitle.ForeColor = titleColor;
            lblTimelineSelection.ForeColor = infoColor;
            lblTimelineStart.ForeColor = infoColor;
            lblTimelineMiddle.ForeColor = infoColor;
            lblTimelineEnd.ForeColor = infoColor;

            ApplyFlatButtonTheme(btnBrowserdaAc, buttonBack, titleColor, buttonBorder);
            ApplyFlatButtonTheme(btnYenile, buttonBack, titleColor, buttonBorder);
            ApplyFlatButtonTheme(btnOynat, buttonBack, titleColor, buttonBorder);

            pnlMetrics.PanelColor = overlayPanelColor;
            pnlMetrics.BorderColor = overlayBorderColor;
            pnlLegend.PanelColor = overlayPanelColor;
            pnlLegend.BorderColor = overlayBorderColor;
            pnlToolbar.PanelColor = overlayPanelColor;
            pnlToolbar.BorderColor = overlayBorderColor;
            pnlTimeline.PanelColor = overlayPanelColor;
            pnlTimeline.BorderColor = overlayBorderColor;
            pnlStatus.PanelColor = overlayPanelColor;
            pnlStatus.BorderColor = overlayBorderColor;

            trackTimeline.BackColor = isDarkTheme ? Color.FromArgb(20, 30, 44) : Color.FromArgb(246, 250, 254);

            UpdateToolbarStyles();
            UpdateTitleAndInfo();
            UpdateLegendPanel();
            UpdateTimelineLabels();
        }

        private void ApplyFlatButtonTheme(Button button, Color backColor, Color foreColor, Color borderColor)
        {
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.FlatAppearance.BorderColor = borderColor;
        }

        private void PopulateMetrics()
        {
            MapTimelineSlot selectedSlot = GetSelectedTimelineSlot();

            lblMetricsTitle.Text = string.IsNullOrWhiteSpace(weather.CityDisplayName)
                ? "Secili konum"
                : weather.CityDisplayName;
            lblTempValue.Text = "Sicaklik: " + FormatTemperatureMetric(selectedSlot.Temperature, weather.TemperatureText);
            lblRainValue.Text = "Yagis: " + FormatPercent(selectedSlot.PrecipitationPercent);
            lblWindValue.Text = "Ruzgar: " + FormatWindMetric(selectedSlot.WindSpeedKilometersPerHour, BuildWindText(weather.HourlyPoints.FirstOrDefault()));
            lblRadarValue.Text = "Saat: " + selectedSlot.LongLabel + "  |  " + latestRadarFrameText;
        }

        private void UpdateTitleAndInfo()
        {
            if (!HasCoordinates())
            {
                lblTitle.Text = "\u015eehir Haritas\u0131";
                lblInfo.Text = "Harita icin koordinat bulunamadi.";
                btnBrowserdaAc.Enabled = false;
                btnYenile.Enabled = false;
                return;
            }

            lblTitle.Text = "\u015eehir Haritas\u0131";
            lblInfo.Text =
                string.Format(
                    CultureInfo.GetCultureInfo("tr-TR"),
                    "{0}  |  Merkez: {1:N4}, {2:N4}  |  Katman: {3}  |  Saat: {4}  |  Radar: {5}",
                    SafeCityName(),
                    weather.Latitude,
                    weather.Longitude,
                    GetOverlayDisplayName(),
                    GetSelectedTimelineSlot().ShortHeader,
                    radarEnabled ? "Acik" : "Kapali");

            btnBrowserdaAc.Enabled = true;
            btnYenile.Enabled = true;
        }

        private void WeatherMapForm_Resize(object sender, EventArgs e)
        {
            btnYenile.Location = new Point(ClientSize.Width - btnYenile.Width - 24, 22);
            btnBrowserdaAc.Location = new Point(btnYenile.Left - btnBrowserdaAc.Width - 10, 22);

            int hostWidth = Math.Max(0, mapHost.ClientSize.Width);
            int hostHeight = Math.Max(0, mapHost.ClientSize.Height);
            pnlMetrics.Location = new Point(28, 24);
            pnlLegend.Location = new Point(28, pnlMetrics.Bottom + 12);
            pnlToolbar.Location = new Point(Math.Max(28, hostWidth - pnlToolbar.Width - 28), 24);
            pnlStatus.Location = new Point(28, (pnlLegend.Visible ? pnlLegend.Bottom : pnlMetrics.Bottom) + 12);
            pnlTimeline.Width = Math.Max(520, Math.Min(760, hostWidth - 56));
            pnlTimeline.Location = new Point(
                Math.Max(28, (hostWidth - pnlTimeline.Width) / 2),
                Math.Max(24, hostHeight - pnlTimeline.Height - 26));
            lblAttribution.Location = new Point(
                Math.Max(28, hostWidth - lblAttribution.PreferredWidth - 28),
                Math.Max(24, hostHeight - lblAttribution.Height - 30));

            LayoutToolbarButtons();
            LayoutTimelinePanel();
            ScheduleMapRender();
        }

        private void LoadMapWindowIcon()
        {
            string iconPath = FindAssetPath("city-map.ico");
            if (string.IsNullOrWhiteSpace(iconPath) || !File.Exists(iconPath))
            {
                return;
            }

            try
            {
                mapWindowIcon = new Icon(iconPath);
                Icon = mapWindowIcon;

                using (Icon titleIcon = new Icon(iconPath, new Size(28, 28)))
                {
                    picTitleIcon.Image = titleIcon.ToBitmap();
                }
            }
            catch (ArgumentException)
            {
            }
            catch (IOException)
            {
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

        private void LayoutToolbarButtons()
        {
            int top = 12;
            btnTemel.Location = new Point(12, top);
            btnSicaklik.Location = new Point(btnTemel.Right + 6, top);
            btnYagis.Location = new Point(btnSicaklik.Right + 6, top);
            btnRuzgar.Location = new Point(btnYagis.Right + 6, top);
            btnRadar.Location = new Point(btnRuzgar.Right + 6, top);
        }

        private void LayoutTimelinePanel()
        {
            int contentWidth = Math.Max(420, pnlTimeline.Width - 32);
            trackTimeline.Width = contentWidth;
            trackTimeline.Location = new Point(16, 58);
            lblTimelineEnd.Left = pnlTimeline.Width - lblTimelineEnd.Width - 16;
            lblTimelineMiddle.Left = Math.Max(lblTimelineStart.Right + 18, (pnlTimeline.Width - lblTimelineMiddle.Width) / 2);
        }

        private void ConfigureTimelineState()
        {
            bool hasMultipleSlots = timelineSlots.Count > 1;
            trackTimeline.Minimum = 0;
            trackTimeline.Maximum = Math.Max(0, timelineSlots.Count - 1);
            trackTimeline.Value = Math.Max(0, Math.Min(trackTimeline.Maximum, selectedTimelineIndex >= 0 ? selectedTimelineIndex : 0));
            trackTimeline.Enabled = timelineSlots.Count > 0;
            btnOynat.Enabled = hasMultipleSlots;
            UpdateTimelineLabels();
        }

        private void UpdateTimelineLabels()
        {
            MapTimelineSlot selectedSlot = GetSelectedTimelineSlot();
            lblTimelineTitle.Text = currentOverlay == MapOverlayMode.None
                ? "Saatlik tahmin cizgisi"
                : GetOverlayDisplayName() + " katmani oynaticisi";
            lblTimelineSelection.Text = selectedSlot.LongLabel + "  |  " + BuildTimelineSummary(selectedSlot);

            if (timelineSlots.Count == 0)
            {
                lblTimelineStart.Text = "--";
                lblTimelineMiddle.Text = "--";
                lblTimelineEnd.Text = "--";
                return;
            }

            lblTimelineStart.Text = timelineSlots[0].ShortHeader;
            lblTimelineMiddle.Text = timelineSlots[timelineSlots.Count / 2].ShortHeader;
            lblTimelineEnd.Text = timelineSlots[timelineSlots.Count - 1].ShortHeader;
        }

        private void ScheduleMapRender()
        {
            resizeDebounceTimer.Stop();
            resizeDebounceTimer.Start();
        }

        private void ResizeDebounceTimer_Tick(object sender, EventArgs e)
        {
            resizeDebounceTimer.Stop();
            BeginMapRender();
        }

        private void BtnTemel_Click(object sender, EventArgs e)
        {
            currentOverlay = MapOverlayMode.None;
            UpdateToolbarStyles();
            UpdateTitleAndInfo();
            UpdateLegendPanel();
            UpdateTimelineLabels();
            BeginMapRender();
        }

        private void BtnSicaklik_Click(object sender, EventArgs e)
        {
            currentOverlay = MapOverlayMode.Temperature;
            UpdateToolbarStyles();
            UpdateTitleAndInfo();
            UpdateLegendPanel();
            UpdateTimelineLabels();
            BeginMapRender();
        }

        private void BtnYagis_Click(object sender, EventArgs e)
        {
            currentOverlay = MapOverlayMode.Precipitation;
            UpdateToolbarStyles();
            UpdateTitleAndInfo();
            UpdateLegendPanel();
            UpdateTimelineLabels();
            BeginMapRender();
        }

        private void BtnRuzgar_Click(object sender, EventArgs e)
        {
            currentOverlay = MapOverlayMode.Wind;
            UpdateToolbarStyles();
            UpdateTitleAndInfo();
            UpdateLegendPanel();
            UpdateTimelineLabels();
            BeginMapRender();
        }

        private void BtnRadar_Click(object sender, EventArgs e)
        {
            radarEnabled = !radarEnabled;
            UpdateToolbarStyles();
            UpdateTitleAndInfo();
            PopulateMetrics();
            BeginMapRender();
        }

        private void BtnYenile_Click(object sender, EventArgs e)
        {
            radarInfoFetchedUtc = DateTime.MinValue;
            radarTileRoot = null;
            BeginMapRender();
        }

        private void BtnBrowserdaAc_Click(object sender, EventArgs e)
        {
            if (!HasCoordinates())
            {
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(BuildBrowserMapUrl()) { UseShellExecute = true });
            }
            catch (Exception)
            {
                MessageBox.Show(
                    "Harita varsayilan tarayicida acilamadi.",
                    "Harita",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void BtnOynat_Click(object sender, EventArgs e)
        {
            if (timelineSlots.Count <= 1)
            {
                return;
            }

            isPlaybackActive = !isPlaybackActive;
            playbackTimer.Enabled = isPlaybackActive;
            btnOynat.Text = isPlaybackActive ? "Duraklat" : "Oynat";
        }

        private void TrackTimeline_Scroll(object sender, EventArgs e)
        {
            if (timelineSlots.Count == 0)
            {
                return;
            }

            selectedTimelineIndex = trackTimeline.Value;
            UpdateTitleAndInfo();
            PopulateMetrics();
            UpdateLegendPanel();
            UpdateTimelineLabels();
            ScheduleMapRender();
        }

        private void PlaybackTimer_Tick(object sender, EventArgs e)
        {
            if (timelineSlots.Count <= 1)
            {
                return;
            }

            selectedTimelineIndex = (selectedTimelineIndex + 1) % timelineSlots.Count;
            trackTimeline.Value = selectedTimelineIndex;
            UpdateTitleAndInfo();
            PopulateMetrics();
            UpdateLegendPanel();
            UpdateTimelineLabels();
            ScheduleMapRender();
        }

        private void UpdateToolbarStyles()
        {
            StyleLayerButton(btnTemel, currentOverlay == MapOverlayMode.None, Color.FromArgb(118, 132, 149));
            StyleLayerButton(btnSicaklik, currentOverlay == MapOverlayMode.Temperature, Color.FromArgb(255, 138, 61));
            StyleLayerButton(btnYagis, currentOverlay == MapOverlayMode.Precipitation, Color.FromArgb(0, 168, 255));
            StyleLayerButton(btnRuzgar, currentOverlay == MapOverlayMode.Wind, Color.FromArgb(0, 190, 165));
            StyleLayerButton(btnRadar, radarEnabled, Color.FromArgb(121, 92, 255));
            btnRadar.Text = radarEnabled ? "Radar Acik" : "Radar Kapali";
            pnlLegend.Visible = currentOverlay != MapOverlayMode.None;
        }

        private void StyleLayerButton(Button button, bool isSelected, Color accent)
        {
            Color primaryText = isDarkTheme ? Color.White : Color.FromArgb(24, 43, 73);
            Color secondaryText = isDarkTheme ? Color.FromArgb(192, 206, 220) : Color.FromArgb(98, 110, 126);

            button.BackColor = isSelected
                ? Color.FromArgb(isDarkTheme ? 86 : 60, accent.R, accent.G, accent.B)
                : (isDarkTheme ? Color.FromArgb(26, 38, 54) : Color.FromArgb(243, 247, 251));
            button.ForeColor = isSelected ? primaryText : secondaryText;
            button.FlatAppearance.BorderColor = isSelected
                ? Color.FromArgb(160, accent.R, accent.G, accent.B)
                : (isDarkTheme ? Color.FromArgb(70, 255, 255, 255) : Color.FromArgb(35, 40, 64, 96));
            button.FlatAppearance.MouseDownBackColor = button.BackColor;
            button.FlatAppearance.MouseOverBackColor = button.BackColor;
        }

        private void BeginMapRender()
        {
            if (!HasCoordinates())
            {
                SetPlaceholderState("Koordinat bulunamadigi icin harita olusturulamadi.");
                return;
            }

            if (picMap.Width < 80 || picMap.Height < 80)
            {
                return;
            }

            if (renderCancellation != null)
            {
                renderCancellation.Cancel();
                renderCancellation.Dispose();
            }

            renderCancellation = new CancellationTokenSource();
            int currentVersion = ++renderVersion;
            lblMapStatus.Text = "Harita yukleniyor...";

            CancellationToken token = renderCancellation.Token;
            Task.Run(async () =>
            {
                try
                {
                    MapRenderResult renderResult = await BuildMapBitmapAsync(picMap.Width, picMap.Height, token);
                    Bitmap bitmap = renderResult.Bitmap;
                    if (token.IsCancellationRequested || currentVersion != renderVersion)
                    {
                        bitmap.Dispose();
                        return;
                    }

                    if (IsDisposed)
                    {
                        bitmap.Dispose();
                        return;
                    }

                    BeginInvoke(new Action(() =>
                    {
                        if (IsDisposed || currentVersion != renderVersion)
                        {
                            bitmap.Dispose();
                            return;
                        }

                        Image previousImage = picMap.Image;
                        picMap.Image = bitmap;
                        if (previousImage != null)
                        {
                            previousImage.Dispose();
                        }

                        overlaySourceText = renderResult.OverlaySourceText;
                        PopulateMetrics();
                        UpdateTitleAndInfo();
                        UpdateLegendPanel();
                        UpdateTimelineLabels();
                        lblMapStatus.Text = renderResult.StatusMessage;
                    }));
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception ex)
                {
                    if (token.IsCancellationRequested || IsDisposed)
                    {
                        return;
                    }

                    BeginInvoke(new Action(() =>
                    {
                        SetPlaceholderState("Harita yuklenemedi: " + ex.Message);
                    }));
                }
            }, token);
        }

        private async Task<MapRenderResult> BuildMapBitmapAsync(int width, int height, CancellationToken cancellationToken)
        {
            int zoom = DefaultZoom;
            MapViewport viewport = CreateViewport(weather.Latitude, weather.Longitude, zoom, width, height);
            MapTimelineSlot selectedSlot = GetSelectedTimelineSlot();
            Bitmap canvas = new Bitmap(width, height);
            string statusMessage = "Harita guncel verilerle cizildi.";
            string sourceText = currentOverlay == MapOverlayMode.None
                ? "Kaynak: OpenStreetMap temel gorunumu"
                : "Kaynak: Open-Meteo uzamsal tahmin";

            using (Graphics graphics = Graphics.FromImage(canvas))
            {
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.Clear(isDarkTheme ? Color.FromArgb(10, 16, 24) : Color.FromArgb(229, 238, 246));
                await DrawTileLayerAsync(graphics, viewport, BuildBaseTileUrl, 1f, cancellationToken);

                if (currentOverlay != MapOverlayMode.None)
                {
                    DrawBaseMapDimmer(graphics, width, height);
                    OverlayLayerRenderResult overlayRender = await DrawSelectedOverlayAsync(
                        graphics,
                        viewport,
                        selectedSlot,
                        width,
                        height,
                        cancellationToken);
                    statusMessage = overlayRender.StatusMessage;
                    sourceText = overlayRender.SourceText;
                }

                if (radarEnabled)
                {
                    string radarRoot = await GetRadarTileRootAsync(cancellationToken);
                    if (!string.IsNullOrWhiteSpace(radarRoot))
                    {
                        await DrawTileLayerAsync(
                            graphics,
                            viewport,
                            function: delegate(int z, int x, int y)
                            {
                                return BuildRadarTileUrl(radarRoot, z, x, y);
                            },
                            opacity: currentOverlay == MapOverlayMode.None ? 0.46f : 0.18f,
                            cancellationToken: cancellationToken);
                    }
                }

                DrawCenterMarker(graphics, width, height);
                DrawSelectedValueChip(graphics, width, height, selectedSlot);
            }

            return new MapRenderResult
            {
                Bitmap = canvas,
                StatusMessage = statusMessage,
                OverlaySourceText = sourceText
            };
        }

        private async Task DrawTileLayerAsync(
            Graphics graphics,
            MapViewport viewport,
            Func<int, int, int, string> function,
            float opacity,
            CancellationToken cancellationToken)
        {
            List<Task<TileRenderResult>> downloadTasks = new List<Task<TileRenderResult>>();
            int worldTileCount = 1 << viewport.Zoom;

            for (int tileX = viewport.MinTileX; tileX <= viewport.MaxTileX; tileX++)
            {
                for (int tileY = viewport.MinTileY; tileY <= viewport.MaxTileY; tileY++)
                {
                    if (tileY < 0 || tileY >= worldTileCount)
                    {
                        continue;
                    }

                    int wrappedTileX = Mod(tileX, worldTileCount);
                    string url = function(viewport.Zoom, wrappedTileX, tileY);
                    Point drawPoint = new Point(
                        (tileX * TileSize) - viewport.TopLeftPixelX,
                        (tileY * TileSize) - viewport.TopLeftPixelY);

                    downloadTasks.Add(GetTileForRenderAsync(url, drawPoint, cancellationToken));
                }
            }

            TileRenderResult[] tiles = await Task.WhenAll(downloadTasks);
            int successfulTileCount = 0;

            foreach (TileRenderResult tile in tiles)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (tile.Image == null)
                {
                    continue;
                }

                successfulTileCount++;
                try
                {
                    DrawImageWithOpacity(graphics, tile.Image, tile.DrawPoint, opacity);
                }
                finally
                {
                    tile.Image.Dispose();
                }
            }

            if (successfulTileCount == 0)
            {
                throw new InvalidOperationException("Tile verisi alinamadi.");
            }
        }

        private async Task<TileRenderResult> GetTileForRenderAsync(string url, Point drawPoint, CancellationToken cancellationToken)
        {
            Bitmap tile = null;

            try
            {
                tile = await GetTileBitmapAsync(url, cancellationToken);
            }
            catch
            {
                tile = null;
            }

            return new TileRenderResult
            {
                DrawPoint = drawPoint,
                Image = tile
            };
        }

        private static void DrawImageWithOpacity(Graphics graphics, Image image, Point point, float opacity)
        {
            using (ImageAttributesScope attributes = new ImageAttributesScope(opacity))
            {
                Rectangle destination = new Rectangle(point.X, point.Y, TileSize, TileSize);
                graphics.DrawImage(
                    image,
                    destination,
                    0,
                    0,
                    image.Width,
                    image.Height,
                    GraphicsUnit.Pixel,
                    attributes.Attributes);
            }
        }

        private async Task<Bitmap> GetTileBitmapAsync(string url, CancellationToken cancellationToken)
        {
            lock (TileCacheLock)
            {
                Bitmap cachedTile;
                if (TileCache.TryGetValue(url, out cachedTile))
                {
                    return new Bitmap(cachedTile);
                }
            }

            using (HttpResponseMessage response = await HttpClient.GetAsync(url, cancellationToken))
            {
                response.EnsureSuccessStatusCode();
                byte[] bytes = await response.Content.ReadAsByteArrayAsync();

                using (MemoryStream memoryStream = new MemoryStream(bytes))
                using (Bitmap temporaryBitmap = new Bitmap(memoryStream))
                {
                    Bitmap detachedBitmap = new Bitmap(temporaryBitmap);
                    lock (TileCacheLock)
                    {
                        if (!TileCache.ContainsKey(url))
                        {
                            TileCache[url] = new Bitmap(detachedBitmap);
                        }
                    }

                    return detachedBitmap;
                }
            }
        }

        private async Task<string> GetRadarTileRootAsync(CancellationToken cancellationToken)
        {
            if (!string.IsNullOrWhiteSpace(radarTileRoot) &&
                DateTime.UtcNow - radarInfoFetchedUtc < TimeSpan.FromMinutes(5))
            {
                return radarTileRoot;
            }

            using (HttpResponseMessage response = await HttpClient.GetAsync("https://api.rainviewer.com/public/weather-maps.json", cancellationToken))
            {
                response.EnsureSuccessStatusCode();
                using (Stream stream = await response.Content.ReadAsStreamAsync())
                {
                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(RainViewerResponse));
                    RainViewerResponse result = serializer.ReadObject(stream) as RainViewerResponse;
                    RainViewerFrame latestFrame = result != null && result.Radar != null && result.Radar.Past != null
                        ? result.Radar.Past.LastOrDefault()
                        : null;

                    if (latestFrame == null || string.IsNullOrWhiteSpace(result.Host) || string.IsNullOrWhiteSpace(latestFrame.Path))
                    {
                        latestRadarFrameText = "Radar: veri alinmadi";
                        return null;
                    }

                    radarTileRoot = result.Host.TrimEnd('/') + latestFrame.Path;
                    radarInfoFetchedUtc = DateTime.UtcNow;

                    DateTime frameTimeUtc =
                        DateTimeOffset.FromUnixTimeSeconds(latestFrame.Time).UtcDateTime;
                    latestRadarFrameText =
                        "Radar: " +
                        frameTimeUtc.ToLocalTime().ToString("dd.MM HH:mm", CultureInfo.GetCultureInfo("tr-TR"));

                    return radarTileRoot;
                }
            }
        }

        private static string BuildBaseTileUrl(int zoom, int tileX, int tileY)
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "https://tile.openstreetmap.org/{0}/{1}/{2}.png",
                zoom,
                tileX,
                tileY);
        }

        private static string BuildWeatherOverlayTileUrl(MapOverlayMode overlayMode, int zoom, int tileX, int tileY, string apiKey)
        {
            string layerName;

            switch (overlayMode)
            {
                case MapOverlayMode.Precipitation:
                    layerName = "precipitation_new";
                    break;
                case MapOverlayMode.Wind:
                    layerName = "wind_new";
                    break;
                default:
                    layerName = "temp_new";
                    break;
            }

            return string.Format(
                CultureInfo.InvariantCulture,
                "https://tile.openweathermap.org/map/{0}/{1}/{2}/{3}.png?appid={4}",
                layerName,
                zoom,
                tileX,
                tileY,
                Uri.EscapeDataString(apiKey));
        }

        private static string BuildRadarTileUrl(string radarRoot, int zoom, int tileX, int tileY)
        {
            int radarZoom = Math.Min(7, zoom);
            int scaleDivider = 1 << Math.Max(0, zoom - radarZoom);
            int radarTileX = tileX / scaleDivider;
            int radarTileY = tileY / scaleDivider;

            return string.Format(
                CultureInfo.InvariantCulture,
                "{0}/256/{1}/{2}/{3}/2/1_1.png",
                radarRoot.TrimEnd('/'),
                radarZoom,
                radarTileX,
                radarTileY);
        }

        private static void DrawCenterMarker(Graphics graphics, int width, int height)
        {
            Rectangle outerCircle = new Rectangle((width / 2) - 8, (height / 2) - 8, 16, 16);
            Rectangle innerCircle = new Rectangle((width / 2) - 4, (height / 2) - 4, 8, 8);

            using (SolidBrush outerBrush = new SolidBrush(Color.FromArgb(238, 255, 255, 255)))
            using (SolidBrush innerBrush = new SolidBrush(Color.FromArgb(255, 214, 64, 82)))
            using (Pen crosshairPen = new Pen(Color.FromArgb(220, 214, 64, 82), 2f))
            {
                graphics.FillEllipse(outerBrush, outerCircle);
                graphics.FillEllipse(innerBrush, innerCircle);
                graphics.DrawLine(crosshairPen, (width / 2) - 14, height / 2, (width / 2) + 14, height / 2);
                graphics.DrawLine(crosshairPen, width / 2, (height / 2) - 14, width / 2, (height / 2) + 14);
            }
        }

        private void SetPlaceholderState(string message)
        {
            Bitmap placeholder = BuildPlaceholderBitmap(picMap.Width > 0 ? picMap.Width : 640, picMap.Height > 0 ? picMap.Height : 420, message);
            Image previousImage = picMap.Image;
            picMap.Image = placeholder;
            if (previousImage != null)
            {
                previousImage.Dispose();
            }

            lblMapStatus.Text = message;
            PopulateMetrics();
        }

        private Bitmap BuildPlaceholderBitmap(int width, int height, string message)
        {
            Bitmap bitmap = new Bitmap(width, height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (SolidBrush backgroundBrush = new SolidBrush(isDarkTheme ? Color.FromArgb(12, 18, 28) : Color.FromArgb(232, 240, 247)))
            using (SolidBrush titleBrush = new SolidBrush(isDarkTheme ? Color.White : Color.FromArgb(24, 43, 73)))
            using (SolidBrush textBrush = new SolidBrush(isDarkTheme ? Color.FromArgb(192, 206, 220) : Color.FromArgb(98, 110, 126)))
            {
                graphics.Clear(backgroundBrush.Color);

                string title = "Harita gorunumu hazir degil";
                SizeF titleSize = graphics.MeasureString(title, new Font("Segoe UI Semibold", 18F, FontStyle.Bold));
                SizeF textSize = graphics.MeasureString(message, new Font("Segoe UI", 11F));

                float centerX = width / 2f;
                float startY = (height / 2f) - ((titleSize.Height + textSize.Height + 12f) / 2f);

                graphics.DrawString(
                    title,
                    new Font("Segoe UI Semibold", 18F, FontStyle.Bold),
                    titleBrush,
                    centerX - (titleSize.Width / 2f),
                    startY);

                graphics.DrawString(
                    message,
                    new Font("Segoe UI", 11F),
                    textBrush,
                    centerX - (textSize.Width / 2f),
                    startY + titleSize.Height + 12f);
            }

            return bitmap;
        }

        private List<MapTimelineSlot> BuildTimelineSlots()
        {
            List<MapTimelineSlot> slots = new List<MapTimelineSlot>();
            List<HourlyWeatherPointViewModel> points = weather.TimelinePoints != null
                ? weather.TimelinePoints
                    .Where(point => point != null && point.ForecastUnixTime > 0)
                    .OrderBy(point => point.ForecastUnixTime)
                    .ToList()
                : new List<HourlyWeatherPointViewModel>();

            if (points.Count == 0)
            {
                slots.Add(CreateFallbackTimelineSlot());
                return slots;
            }

            for (int index = 0; index < points.Count - 1; index++)
            {
                HourlyWeatherPointViewModel current = points[index];
                HourlyWeatherPointViewModel next = points[index + 1];
                DateTimeOffset currentUtc = DateTimeOffset.FromUnixTimeSeconds(current.ForecastUnixTime);
                DateTimeOffset nextUtc = DateTimeOffset.FromUnixTimeSeconds(next.ForecastUnixTime);
                int hourSpan = Math.Max(1, (int)Math.Round((nextUtc - currentUtc).TotalHours));

                for (int hourOffset = 0; hourOffset < hourSpan; hourOffset++)
                {
                    double ratio = hourSpan <= 0 ? 0d : hourOffset / (double)hourSpan;
                    long slotUnixTime = current.ForecastUnixTime + (hourOffset * 3600L);
                    slots.Add(CreateTimelineSlot(
                        slotUnixTime,
                        Lerp(current.Temperature, next.Temperature, ratio),
                        Lerp(current.PrecipitationPercent, next.PrecipitationPercent, ratio),
                        Lerp(current.WindSpeedKilometersPerHour, next.WindSpeedKilometersPerHour, ratio)));
                }
            }

            HourlyWeatherPointViewModel lastPoint = points[points.Count - 1];
            slots.Add(CreateTimelineSlot(
                lastPoint.ForecastUnixTime,
                lastPoint.Temperature,
                lastPoint.PrecipitationPercent,
                lastPoint.WindSpeedKilometersPerHour));

            return slots;
        }

        private MapTimelineSlot CreateFallbackTimelineSlot()
        {
            long currentHourUnix = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            currentHourUnix -= currentHourUnix % 3600L;

            return CreateTimelineSlot(
                currentHourUnix,
                ParseTemperatureText(weather.TemperatureText),
                0d,
                ParseWindText(weather.WindSpeedText));
        }

        private MapTimelineSlot CreateTimelineSlot(long unixTime, double temperature, double precipitationPercent, double windSpeedKilometersPerHour)
        {
            CultureInfo culture = CultureInfo.GetCultureInfo("tr-TR");
            DateTime localTime = UnixTimeToLocalTime(unixTime);
            string shortHeader = FirstCharToUpper(localTime.ToString("ddd HH:mm", culture));
            string longLabel = FirstCharToUpper(localTime.ToString("ddd dd MMM yyyy HH:mm", culture));

            return new MapTimelineSlot
            {
                ForecastUnixTime = unixTime,
                LocalTime = localTime,
                Temperature = Math.Round(temperature, 1),
                PrecipitationPercent = Math.Round(Math.Max(0d, precipitationPercent), 1),
                WindSpeedKilometersPerHour = Math.Round(Math.Max(0d, windSpeedKilometersPerHour), 1),
                ShortHeader = shortHeader,
                LongLabel = longLabel
            };
        }

        private MapTimelineSlot GetSelectedTimelineSlot()
        {
            if (timelineSlots.Count == 0)
            {
                return CreateFallbackTimelineSlot();
            }

            int safeIndex = Math.Max(0, Math.Min(timelineSlots.Count - 1, selectedTimelineIndex));
            return timelineSlots[safeIndex];
        }

        private void UpdateLegendPanel()
        {
            if (currentOverlay == MapOverlayMode.None)
            {
                lblLegendTitle.Text = "Detayli katman kapali";
                lblLegendSubtitle.Text = "Temel gorunum acik.";
                lblLegendMin.Text = string.Empty;
                lblLegendMid.Text = string.Empty;
                lblLegendMax.Text = string.Empty;
                SetLegendImage(null);
                return;
            }

            OverlayVisualSettings settings = GetOverlayVisualSettings(currentOverlay);
            lblLegendTitle.Text = settings.LegendTitle;
            lblLegendSubtitle.Text = GetSelectedTimelineSlot().ShortHeader + "  |  " + overlaySourceText;
            lblLegendMin.Text = settings.LegendMinLabel;
            lblLegendMid.Text = settings.LegendMidLabel;
            lblLegendMax.Text = settings.LegendMaxLabel;
            SetLegendImage(BuildLegendBitmap(picLegendScale.Width, picLegendScale.Height, settings.LegendStops));
        }

        private void SetLegendImage(Bitmap bitmap)
        {
            Image previousImage = picLegendScale.Image;
            picLegendScale.Image = bitmap;
            if (previousImage != null)
            {
                previousImage.Dispose();
            }
        }

        private Bitmap BuildLegendBitmap(int width, int height, LegendColorStop[] colorStops)
        {
            if (width <= 0 || height <= 0 || colorStops == null || colorStops.Length == 0)
            {
                return null;
            }

            Bitmap bitmap = new Bitmap(width, height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (GraphicsPath path = CreateRoundedRectangle(new Rectangle(0, 0, width - 1, height - 1), Math.Min(8, height / 2)))
            using (LinearGradientBrush brush = new LinearGradientBrush(new Point(0, 0), new Point(width, 0), Color.Black, Color.Black))
            using (Pen borderPen = new Pen(isDarkTheme ? Color.FromArgb(110, 255, 255, 255) : Color.FromArgb(70, 33, 55, 84)))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;

                ColorBlend blend = new ColorBlend
                {
                    Positions = colorStops.Select(stop => stop.Position).ToArray(),
                    Colors = colorStops.Select(stop => stop.Color).ToArray()
                };
                brush.InterpolationColors = blend;

                graphics.FillPath(brush, path);
                graphics.DrawPath(borderPen, path);
            }

            return bitmap;
        }

        private async Task<OverlayLayerRenderResult> DrawSelectedOverlayAsync(
            Graphics graphics,
            MapViewport viewport,
            MapTimelineSlot selectedSlot,
            int width,
            int height,
            CancellationToken cancellationToken)
        {
            OverlayVisualSettings settings = GetOverlayVisualSettings(currentOverlay);

            try
            {
                SpatialForecastGrid spatialGrid = await GetSpatialForecastGridAsync(viewport, width, height, cancellationToken);
                DrawSpatialOverlay(graphics, viewport, spatialGrid, selectedSlot, width, height, settings);

                return new OverlayLayerRenderResult
                {
                    StatusMessage = settings.DisplayName + " katmani " + selectedSlot.ShortHeader + " icin saatlik tahmine gore guncellendi.",
                    SourceText = "Kaynak: Open-Meteo saatlik uzamsal tahmin"
                };
            }
            catch
            {
                string openWeatherApiKey = TryGetOpenWeatherApiKey();
                if (!string.IsNullOrWhiteSpace(openWeatherApiKey))
                {
                    await DrawTileLayerAsync(
                        graphics,
                        viewport,
                        function: delegate(int z, int x, int y)
                        {
                            return BuildWeatherOverlayTileUrl(currentOverlay, z, x, y, openWeatherApiKey);
                        },
                        opacity: 0.82f,
                        cancellationToken: cancellationToken);
                }

                return new OverlayLayerRenderResult
                {
                    StatusMessage = settings.DisplayName + " katmani uzamsal tahmin alinamadigi icin standart katmanla gosterildi.",
                    SourceText = "Kaynak: OpenWeather standart katmani"
                };
            }
        }

        private static string BuildForecastOverlayTileUrl(OverlayVisualSettings settings, int zoom, int tileX, int tileY, long unixTime, string apiKey)
        {
            string palette = Uri.EscapeDataString(settings.PaletteDefinition);
            return string.Format(
                CultureInfo.InvariantCulture,
                "https://maps.openweathermap.org/maps/2.0/weather/1h/{0}/{1}/{2}/{3}?date={4}&appid={5}&fill_bound=true&opacity={6}&palette={7}{8}",
                settings.MapOperationCode,
                zoom,
                tileX,
                tileY,
                unixTime,
                Uri.EscapeDataString(apiKey),
                settings.TileOpacity.ToString("0.##", CultureInfo.InvariantCulture),
                palette,
                settings.IncludeWindArrows ? "&use_norm=true&arrow_step=24" : string.Empty);
        }

        private void DrawBaseMapDimmer(Graphics graphics, int width, int height)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                new Rectangle(0, 0, width, height),
                isDarkTheme ? Color.FromArgb(92, 7, 12, 20) : Color.FromArgb(54, 246, 250, 253),
                isDarkTheme ? Color.FromArgb(46, 14, 24, 36) : Color.FromArgb(32, 230, 238, 245),
                90f))
            {
                graphics.FillRectangle(brush, 0, 0, width, height);
            }
        }

        private async Task<SpatialForecastGrid> GetSpatialForecastGridAsync(MapViewport viewport, int width, int height, CancellationToken cancellationToken)
        {
            string cacheKey = BuildSpatialForecastCacheKey(viewport, width, height);
            lock (spatialForecastLock)
            {
                if (spatialForecastGrid != null && string.Equals(spatialForecastGrid.CacheKey, cacheKey, StringComparison.Ordinal))
                {
                    return spatialForecastGrid;
                }
            }

            SpatialForecastRequestLayout requestLayout = BuildSpatialForecastRequestLayout(viewport, width, height);
            string requestUrl = BuildSpatialForecastRequestUrl(requestLayout);

            using (HttpResponseMessage response = await HttpClient.GetAsync(requestUrl, cancellationToken))
            {
                response.EnsureSuccessStatusCode();
                using (Stream stream = await response.Content.ReadAsStreamAsync())
                {
                    DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(List<OpenMeteoSpatialResponse>));
                    List<OpenMeteoSpatialResponse> result = serializer.ReadObject(stream) as List<OpenMeteoSpatialResponse>;
                    SpatialForecastGrid grid = BuildSpatialForecastGrid(requestLayout, result, cacheKey);

                    lock (spatialForecastLock)
                    {
                        spatialForecastGrid = grid;
                    }

                    return grid;
                }
            }
        }

        private string BuildSpatialForecastCacheKey(MapViewport viewport, int width, int height)
        {
            int columns = GetSpatialGridColumns(width);
            int rows = GetSpatialGridRows(height);
            GeoCoordinate northWest = ScreenToLatLong(viewport, 0, 0);
            GeoCoordinate southEast = ScreenToLatLong(viewport, width, height);

            return string.Format(
                CultureInfo.InvariantCulture,
                "{0}|{1}|{2:F3}|{3:F3}|{4:F3}|{5:F3}|{6}",
                columns,
                rows,
                northWest.Latitude,
                northWest.Longitude,
                southEast.Latitude,
                southEast.Longitude,
                Math.Max(96, timelineSlots.Count + 8));
        }

        private SpatialForecastRequestLayout BuildSpatialForecastRequestLayout(MapViewport viewport, int width, int height)
        {
            int columns = GetSpatialGridColumns(width);
            int rows = GetSpatialGridRows(height);
            int forecastHours = Math.Max(96, timelineSlots.Count + 8);
            List<GeoCoordinate> coordinates = new List<GeoCoordinate>();

            for (int row = 0; row < rows; row++)
            {
                float y = rows == 1 ? height / 2f : (row / (float)(rows - 1)) * height;
                for (int column = 0; column < columns; column++)
                {
                    float x = columns == 1 ? width / 2f : (column / (float)(columns - 1)) * width;
                    coordinates.Add(ScreenToLatLong(viewport, x, y));
                }
            }

            return new SpatialForecastRequestLayout
            {
                Columns = columns,
                Rows = rows,
                ForecastHours = forecastHours,
                Coordinates = coordinates
            };
        }

        private static int GetSpatialGridColumns(int width)
        {
            return Math.Max(8, Math.Min(12, Math.Max(8, width / 110)));
        }

        private static int GetSpatialGridRows(int height)
        {
            return Math.Max(6, Math.Min(8, Math.Max(6, height / 110)));
        }

        private static string BuildSpatialForecastRequestUrl(SpatialForecastRequestLayout layout)
        {
            string latitudes = string.Join(
                ",",
                layout.Coordinates.Select(coordinate => coordinate.Latitude.ToString("0.####", CultureInfo.InvariantCulture)));
            string longitudes = string.Join(
                ",",
                layout.Coordinates.Select(coordinate => coordinate.Longitude.ToString("0.####", CultureInfo.InvariantCulture)));

            return "https://api.open-meteo.com/v1/forecast?latitude=" +
                latitudes +
                "&longitude=" +
                longitudes +
                "&hourly=temperature_2m,precipitation_probability,wind_speed_10m,precipitation" +
                "&wind_speed_unit=kmh" +
                "&precipitation_unit=mm" +
                "&timeformat=unixtime" +
                "&timezone=auto" +
                "&forecast_hours=" +
                layout.ForecastHours.ToString(CultureInfo.InvariantCulture);
        }

        private SpatialForecastGrid BuildSpatialForecastGrid(SpatialForecastRequestLayout requestLayout, List<OpenMeteoSpatialResponse> responses, string cacheKey)
        {
            if (responses == null || responses.Count == 0)
            {
                throw new InvalidOperationException("Uzamsal tahmin verisi alinamadi.");
            }

            List<SpatialForecastSample> samples = new List<SpatialForecastSample>();
            long[] times = responses[0].Hourly != null && responses[0].Hourly.Time != null
                ? responses[0].Hourly.Time.ToArray()
                : new long[0];

            for (int index = 0; index < responses.Count; index++)
            {
                OpenMeteoSpatialResponse item = responses[index];
                if (item == null || item.Hourly == null)
                {
                    continue;
                }

                samples.Add(new SpatialForecastSample
                {
                    Latitude = item.Latitude,
                    Longitude = item.Longitude,
                    Temperature = item.Hourly.Temperature2m != null ? item.Hourly.Temperature2m.ToArray() : new double[0],
                    PrecipitationProbability = item.Hourly.PrecipitationProbability != null ? item.Hourly.PrecipitationProbability.ToArray() : new double[0],
                    Precipitation = item.Hourly.Precipitation != null ? item.Hourly.Precipitation.ToArray() : new double[0],
                    WindSpeed = item.Hourly.WindSpeed10m != null ? item.Hourly.WindSpeed10m.ToArray() : new double[0]
                });
            }

            if (samples.Count == 0 || times.Length == 0)
            {
                throw new InvalidOperationException("Uzamsal tahmin verisi okunamadi.");
            }

            return new SpatialForecastGrid
            {
                CacheKey = cacheKey,
                Columns = requestLayout.Columns,
                Rows = requestLayout.Rows,
                Times = times,
                Samples = samples
            };
        }

        private void DrawSpatialOverlay(
            Graphics graphics,
            MapViewport viewport,
            SpatialForecastGrid spatialGrid,
            MapTimelineSlot selectedSlot,
            int width,
            int height,
            OverlayVisualSettings settings)
        {
            int timeIndex = FindClosestTimeIndex(spatialGrid.Times, selectedSlot.ForecastUnixTime);
            List<SpatialOverlaySamplePoint> samples = BuildSpatialOverlaySamples(viewport, spatialGrid, timeIndex);
            if (samples.Count == 0)
            {
                return;
            }

            using (Bitmap overlayBitmap = BuildSpatialOverlayBitmap(width, height, samples, settings))
            {
                graphics.DrawImage(overlayBitmap, 0, 0, width, height);
            }

            DrawSpatialSampleLabels(graphics, samples, settings);
        }

        private static int FindClosestTimeIndex(long[] times, long targetTime)
        {
            if (times == null || times.Length == 0)
            {
                return 0;
            }

            int closestIndex = 0;
            long smallestDifference = Math.Abs(times[0] - targetTime);

            for (int index = 1; index < times.Length; index++)
            {
                long difference = Math.Abs(times[index] - targetTime);
                if (difference < smallestDifference)
                {
                    smallestDifference = difference;
                    closestIndex = index;
                }
            }

            return closestIndex;
        }

        private List<SpatialOverlaySamplePoint> BuildSpatialOverlaySamples(MapViewport viewport, SpatialForecastGrid spatialGrid, int timeIndex)
        {
            List<SpatialOverlaySamplePoint> items = new List<SpatialOverlaySamplePoint>();

            foreach (SpatialForecastSample sample in spatialGrid.Samples)
            {
                PointF point = LatLongToScreenPoint(sample.Latitude, sample.Longitude, viewport);
                items.Add(new SpatialOverlaySamplePoint
                {
                    ScreenPoint = point,
                    Value = GetOverlayValueForSample(sample, timeIndex)
                });
            }

            return items;
        }

        private double GetOverlayValueForSample(SpatialForecastSample sample, int timeIndex)
        {
            switch (currentOverlay)
            {
                case MapOverlayMode.Precipitation:
                    return GetSampleValue(sample.Precipitation, timeIndex);
                case MapOverlayMode.Wind:
                    return GetSampleValue(sample.WindSpeed, timeIndex);
                default:
                    return GetSampleValue(sample.Temperature, timeIndex);
            }
        }

        private static double GetSampleValue(double[] values, int timeIndex)
        {
            if (values == null || values.Length == 0)
            {
                return 0d;
            }

            int safeIndex = Math.Max(0, Math.Min(values.Length - 1, timeIndex));
            return values[safeIndex];
        }

        private Bitmap BuildSpatialOverlayBitmap(int width, int height, List<SpatialOverlaySamplePoint> samples, OverlayVisualSettings settings)
        {
            int overlayWidth = Math.Max(170, width / 5);
            int overlayHeight = Math.Max(120, height / 5);
            Bitmap bitmap = new Bitmap(overlayWidth, overlayHeight);
            float scaleX = overlayWidth / (float)width;
            float scaleY = overlayHeight / (float)height;

            for (int y = 0; y < overlayHeight; y++)
            {
                for (int x = 0; x < overlayWidth; x++)
                {
                    double sampleX = x / scaleX;
                    double sampleY = y / scaleY;
                    double value = ComputeWeightedValue(sampleX, sampleY, samples);
                    Color color = GetOverlayColor(settings, value);
                    bitmap.SetPixel(x, y, color);
                }
            }

            return bitmap;
        }

        private static double ComputeWeightedValue(double x, double y, List<SpatialOverlaySamplePoint> samples)
        {
            double weightedValue = 0d;
            double totalWeight = 0d;

            foreach (SpatialOverlaySamplePoint sample in samples)
            {
                double dx = x - sample.ScreenPoint.X;
                double dy = y - sample.ScreenPoint.Y;
                double distanceSquared = (dx * dx) + (dy * dy);
                double weight = 1d / Math.Max(48d, distanceSquared);
                weightedValue += sample.Value * weight;
                totalWeight += weight;
            }

            return totalWeight <= 0d ? 0d : weightedValue / totalWeight;
        }

        private Color GetOverlayColor(OverlayVisualSettings settings, double value)
        {
            LegendColorStop[] stops = settings.LegendStops;
            if (stops == null || stops.Length == 0)
            {
                return Color.Transparent;
            }

            float normalized = NormalizeOverlayValue(settings, value);
            if (normalized <= stops[0].Position)
            {
                return ApplyOverlayAlpha(stops[0].Color, settings.OverlayAlpha);
            }

            for (int index = 0; index < stops.Length - 1; index++)
            {
                LegendColorStop start = stops[index];
                LegendColorStop end = stops[index + 1];
                if (normalized <= end.Position)
                {
                    float localRatio = (normalized - start.Position) / Math.Max(0.0001f, end.Position - start.Position);
                    Color blended = BlendColors(start.Color, end.Color, localRatio);
                    return ApplyOverlayAlpha(blended, settings.OverlayAlpha);
                }
            }

            return ApplyOverlayAlpha(stops[stops.Length - 1].Color, settings.OverlayAlpha);
        }

        private static Color BlendColors(Color start, Color end, float ratio)
        {
            int red = (int)Math.Round(start.R + ((end.R - start.R) * ratio));
            int green = (int)Math.Round(start.G + ((end.G - start.G) * ratio));
            int blue = (int)Math.Round(start.B + ((end.B - start.B) * ratio));
            int alpha = (int)Math.Round(start.A + ((end.A - start.A) * ratio));
            return Color.FromArgb(alpha, red, green, blue);
        }

        private static Color ApplyOverlayAlpha(Color color, int overlayAlpha)
        {
            int alpha = (int)Math.Round((overlayAlpha / 255d) * color.A);
            return Color.FromArgb(alpha, color.R, color.G, color.B);
        }

        private static float NormalizeOverlayValue(OverlayVisualSettings settings, double value)
        {
            if (settings.ValueMax <= settings.ValueMin)
            {
                return 0f;
            }

            double clamped = Math.Max(settings.ValueMin, Math.Min(settings.ValueMax, value));
            return (float)((clamped - settings.ValueMin) / (settings.ValueMax - settings.ValueMin));
        }

        private void DrawSpatialSampleLabels(Graphics graphics, List<SpatialOverlaySamplePoint> samples, OverlayVisualSettings settings)
        {
            Font font = new Font("Segoe UI Semibold", 8.2F, FontStyle.Bold);
            SolidBrush brush = new SolidBrush(isDarkTheme ? Color.FromArgb(196, 255, 255, 255) : Color.FromArgb(172, 18, 26, 38));

            try
            {
                int stride = Math.Max(4, samples.Count / 8);
                for (int index = stride / 2; index < samples.Count; index += stride)
                {
                    SpatialOverlaySamplePoint sample = samples[index];
                    if (sample.ScreenPoint.X < 36 || sample.ScreenPoint.Y < 36)
                    {
                        continue;
                    }

                    string text = FormatOverlaySampleLabel(sample.Value, settings);
                    graphics.DrawString(text, font, brush, sample.ScreenPoint.X + 4f, sample.ScreenPoint.Y + 2f);
                }
            }
            finally
            {
                brush.Dispose();
                font.Dispose();
            }
        }

        private static string FormatOverlaySampleLabel(double value, OverlayVisualSettings settings)
        {
            if (settings.MapOperationCode == "TA2")
            {
                return Math.Round(value).ToString(CultureInfo.GetCultureInfo("tr-TR"));
            }

            if (settings.MapOperationCode == "WS10")
            {
                return Math.Round(value).ToString(CultureInfo.GetCultureInfo("tr-TR"));
            }

            return value >= 1d
                ? value.ToString("N1", CultureInfo.GetCultureInfo("tr-TR"))
                : value.ToString("N2", CultureInfo.GetCultureInfo("tr-TR"));
        }

        private void DrawSelectedValueChip(Graphics graphics, int width, int height, MapTimelineSlot selectedSlot)
        {
            string headline = currentOverlay == MapOverlayMode.None
                ? "Saatlik tahmin"
                : GetOverlayDisplayName() + " katmani";
            string valueLine;

            switch (currentOverlay)
            {
                case MapOverlayMode.Precipitation:
                    valueLine = "Yagis % " + selectedSlot.PrecipitationPercent.ToString("N0", CultureInfo.GetCultureInfo("tr-TR"));
                    break;
                case MapOverlayMode.Wind:
                    valueLine = "Ruzgar " + selectedSlot.WindSpeedKilometersPerHour.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + " km/sa";
                    break;
                case MapOverlayMode.None:
                    valueLine = BuildTimelineSummary(selectedSlot);
                    break;
                default:
                    valueLine = "Sicaklik " + selectedSlot.Temperature.ToString("N1", CultureInfo.GetCultureInfo("tr-TR")) + "°C";
                    break;
            }

            string timeLine = selectedSlot.ShortHeader;
            Font titleFont = new Font("Segoe UI Semibold", 11.4F, FontStyle.Bold);
            Font valueFont = new Font("Segoe UI", 9.3F);
            SizeF titleSize = graphics.MeasureString(headline, titleFont);
            SizeF valueSize = graphics.MeasureString(valueLine, valueFont);
            SizeF timeSize = graphics.MeasureString(timeLine, valueFont);
            int chipWidth = (int)Math.Ceiling(Math.Max(titleSize.Width, Math.Max(valueSize.Width, timeSize.Width)) + 36f);
            int chipHeight = 78;
            Rectangle bounds = new Rectangle((width - chipWidth) / 2, Math.Max(18, (height / 2) - 124), chipWidth, chipHeight);

            using (GraphicsPath path = CreateRoundedRectangle(bounds, 18))
            using (SolidBrush panelBrush = new SolidBrush(isDarkTheme ? Color.FromArgb(204, 10, 18, 28) : Color.FromArgb(218, 255, 255, 255)))
            using (Pen borderPen = new Pen(isDarkTheme ? Color.FromArgb(120, 255, 255, 255) : Color.FromArgb(72, 29, 48, 76)))
            using (SolidBrush titleBrush = new SolidBrush(isDarkTheme ? Color.White : Color.FromArgb(21, 36, 58)))
            using (SolidBrush textBrush = new SolidBrush(isDarkTheme ? Color.FromArgb(202, 216, 228) : Color.FromArgb(77, 92, 110)))
            {
                graphics.FillPath(panelBrush, path);
                graphics.DrawPath(borderPen, path);
                graphics.DrawString(headline, titleFont, titleBrush, bounds.Left + 18, bounds.Top + 12);
                graphics.DrawString(valueLine, valueFont, textBrush, bounds.Left + 18, bounds.Top + 35);
                graphics.DrawString(timeLine, valueFont, textBrush, bounds.Left + 18, bounds.Top + 54);
            }
        }

        private string BuildTimelineSummary(MapTimelineSlot selectedSlot)
        {
            return string.Format(
                CultureInfo.GetCultureInfo("tr-TR"),
                "{0:N1}°C  |  Yagis %{1:N0}  |  Ruzgar {2:N0} km/sa",
                selectedSlot.Temperature,
                selectedSlot.PrecipitationPercent,
                selectedSlot.WindSpeedKilometersPerHour);
        }

        private static string FormatTemperatureMetric(double value, string fallbackText)
        {
            if (double.IsNaN(value))
            {
                return SafeMetric(fallbackText);
            }

            return value.ToString("N1", CultureInfo.GetCultureInfo("tr-TR")) + "°C";
        }

        private static string FormatWindMetric(double value, string fallbackText)
        {
            if (double.IsNaN(value))
            {
                return SafeMetric(fallbackText);
            }

            return value.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + " km/sa";
        }

        private static double Lerp(double start, double end, double ratio)
        {
            return start + ((end - start) * ratio);
        }

        private static double ParseTemperatureText(string text)
        {
            return ParseFirstDouble(text);
        }

        private static double ParseWindText(string text)
        {
            return ParseFirstDouble(text);
        }

        private static double ParseFirstDouble(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0d;
            }

            string filtered = new string(text
                .Where(character => char.IsDigit(character) || character == '-' || character == ',' || character == '.')
                .ToArray());

            double value;
            if (double.TryParse(filtered, NumberStyles.Float, CultureInfo.GetCultureInfo("tr-TR"), out value) ||
                double.TryParse(filtered, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                return value;
            }

            return 0d;
        }

        private DateTime UnixTimeToLocalTime(long unixTime)
        {
            return DateTimeOffset
                .FromUnixTimeSeconds(unixTime)
                .ToOffset(TimeSpan.FromSeconds(weather.TimezoneOffsetSeconds))
                .DateTime;
        }

        private static string FirstCharToUpper(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            if (text.Length == 1)
            {
                return text.ToUpper(CultureInfo.GetCultureInfo("tr-TR"));
            }

            return char.ToUpper(text[0], CultureInfo.GetCultureInfo("tr-TR")) + text.Substring(1);
        }

        private static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = Math.Max(2, radius * 2);
            GraphicsPath path = new GraphicsPath();

            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        private static OverlayVisualSettings GetOverlayVisualSettings(MapOverlayMode overlayMode)
        {
            switch (overlayMode)
            {
                case MapOverlayMode.Precipitation:
                    return new OverlayVisualSettings
                    {
                        DisplayName = "Yagis",
                        MapOperationCode = "PR0",
                        TileOpacity = 0.88f,
                        IncludeWindArrows = false,
                        PaletteDefinition = "0:00000000;0.00005:B9E7FF;0.00018:67A8FF;0.00055:3E4CD7;0.00111:8B39D5;0.00222:E946B6;0.00333:FF4B4B;0.00472:FF8E2B;0.00694:FFE14A",
                        ValueMin = 0d,
                        ValueMax = 10d,
                        OverlayAlpha = 180,
                        LegendTitle = "Yagis yogunlugu (mm/sa)",
                        LegendMinLabel = "0",
                        LegendMidLabel = "3",
                        LegendMaxLabel = "10+",
                        LegendStops = new[]
                        {
                            new LegendColorStop(0f, Color.FromArgb(0, 0, 0, 0)),
                            new LegendColorStop(0.12f, ColorTranslator.FromHtml("#B9E7FF")),
                            new LegendColorStop(0.27f, ColorTranslator.FromHtml("#67A8FF")),
                            new LegendColorStop(0.43f, ColorTranslator.FromHtml("#3E4CD7")),
                            new LegendColorStop(0.58f, ColorTranslator.FromHtml("#8B39D5")),
                            new LegendColorStop(0.72f, ColorTranslator.FromHtml("#E946B6")),
                            new LegendColorStop(0.84f, ColorTranslator.FromHtml("#FF4B4B")),
                            new LegendColorStop(0.93f, ColorTranslator.FromHtml("#FF8E2B")),
                            new LegendColorStop(1f, ColorTranslator.FromHtml("#FFE14A"))
                        }
                    };
                case MapOverlayMode.Wind:
                    return new OverlayVisualSettings
                    {
                        DisplayName = "Ruzgar",
                        MapOperationCode = "WS10",
                        TileOpacity = 0.84f,
                        IncludeWindArrows = false,
                        PaletteDefinition = "0:BDE6FF;3:97D7FF;6:62C4A8;10:7FE05B;14:F2E95C;18:F7B447;24:F46C3D;30:E43A30",
                        ValueMin = 0d,
                        ValueMax = 60d,
                        OverlayAlpha = 176,
                        LegendTitle = "Ruzgar hizi (km/sa)",
                        LegendMinLabel = "0",
                        LegendMidLabel = "20",
                        LegendMaxLabel = "60+",
                        LegendStops = new[]
                        {
                            new LegendColorStop(0f, ColorTranslator.FromHtml("#BDE6FF")),
                            new LegendColorStop(0.18f, ColorTranslator.FromHtml("#97D7FF")),
                            new LegendColorStop(0.34f, ColorTranslator.FromHtml("#62C4A8")),
                            new LegendColorStop(0.5f, ColorTranslator.FromHtml("#7FE05B")),
                            new LegendColorStop(0.67f, ColorTranslator.FromHtml("#F2E95C")),
                            new LegendColorStop(0.82f, ColorTranslator.FromHtml("#F7B447")),
                            new LegendColorStop(0.93f, ColorTranslator.FromHtml("#F46C3D")),
                            new LegendColorStop(1f, ColorTranslator.FromHtml("#E43A30"))
                        }
                    };
                default:
                    return new OverlayVisualSettings
                    {
                        DisplayName = "Sicaklik",
                        MapOperationCode = "TA2",
                        TileOpacity = 0.82f,
                        IncludeWindArrows = false,
                        PaletteDefinition = "-20:6E3CF3;-10:4D6EFF;0:22C7F2;10:42DF8B;20:F2E94C;28:F8A335;35:E24A33",
                        ValueMin = -10d,
                        ValueMax = 35d,
                        OverlayAlpha = 172,
                        LegendTitle = "Sicaklik (°C)",
                        LegendMinLabel = "-10",
                        LegendMidLabel = "15",
                        LegendMaxLabel = "35+",
                        LegendStops = new[]
                        {
                            new LegendColorStop(0f, ColorTranslator.FromHtml("#6E3CF3")),
                            new LegendColorStop(0.18f, ColorTranslator.FromHtml("#4D6EFF")),
                            new LegendColorStop(0.34f, ColorTranslator.FromHtml("#22C7F2")),
                            new LegendColorStop(0.52f, ColorTranslator.FromHtml("#42DF8B")),
                            new LegendColorStop(0.7f, ColorTranslator.FromHtml("#F2E94C")),
                            new LegendColorStop(0.86f, ColorTranslator.FromHtml("#F8A335")),
                            new LegendColorStop(1f, ColorTranslator.FromHtml("#E24A33"))
                        }
                    };
            }
        }

        private bool HasCoordinates()
        {
            return weather != null && (weather.Latitude != 0d || weather.Longitude != 0d);
        }

        private string SafeCityName()
        {
            return string.IsNullOrWhiteSpace(weather.CityDisplayName) ? "Secili sehir" : weather.CityDisplayName;
        }

        private string BuildBrowserMapUrl()
        {
            return "https://www.openstreetmap.org/?mlat=" +
                weather.Latitude.ToString(CultureInfo.InvariantCulture) +
                "&mlon=" +
                weather.Longitude.ToString(CultureInfo.InvariantCulture) +
                "#map=10/" +
                weather.Latitude.ToString(CultureInfo.InvariantCulture) +
                "/" +
                weather.Longitude.ToString(CultureInfo.InvariantCulture);
        }

        private string GetOverlayDisplayName()
        {
            switch (currentOverlay)
            {
                case MapOverlayMode.Precipitation:
                    return "Yagis";
                case MapOverlayMode.Wind:
                    return "Ruzgar";
                case MapOverlayMode.None:
                    return "Temel";
                default:
                    return "Sicaklik";
            }
        }

        private static string SafeMetric(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : value;
        }

        private static string FormatPercent(double value)
        {
            return value <= 0d
                ? "%0"
                : "%" + value.ToString("N0", CultureInfo.GetCultureInfo("tr-TR"));
        }

        private string BuildWindText(HourlyWeatherPointViewModel firstPoint)
        {
            if (!string.IsNullOrWhiteSpace(weather.WindSpeedText))
            {
                return weather.WindSpeedText;
            }

            if (firstPoint != null && firstPoint.WindSpeedKilometersPerHour > 0d)
            {
                return firstPoint.WindSpeedKilometersPerHour.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) + " km/sa";
            }

            return "-";
        }

        private static string TryGetOpenWeatherApiKey()
        {
            string apiKey = ConfigurationManager.AppSettings["OpenWeatherApiKey"];
            return string.IsNullOrWhiteSpace(apiKey) ? null : apiKey.Trim();
        }

        private static HttpClient CreateHttpClient()
        {
            HttpClientHandler handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.Deflate | DecompressionMethods.GZip
            };

            HttpClient client = new HttpClient(handler);
            client.Timeout = TimeSpan.FromSeconds(15);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("XHavaDurumu/1.0");
            return client;
        }

        private static MapViewport CreateViewport(double latitude, double longitude, int zoom, int width, int height)
        {
            double worldSize = TileSize * Math.Pow(2d, zoom);
            PointF centerPixel = LatLongToPixel(latitude, longitude, worldSize);
            int topLeftPixelX = (int)Math.Round(centerPixel.X - (width / 2d));
            int topLeftPixelY = (int)Math.Round(centerPixel.Y - (height / 2d));
            int minTileX = (int)Math.Floor(topLeftPixelX / (double)TileSize);
            int minTileY = (int)Math.Floor(topLeftPixelY / (double)TileSize);
            int maxTileX = (int)Math.Floor((topLeftPixelX + width) / (double)TileSize);
            int maxTileY = (int)Math.Floor((topLeftPixelY + height) / (double)TileSize);

            return new MapViewport
            {
                Zoom = zoom,
                TopLeftPixelX = topLeftPixelX,
                TopLeftPixelY = topLeftPixelY,
                MinTileX = minTileX,
                MinTileY = minTileY,
                MaxTileX = maxTileX,
                MaxTileY = maxTileY
            };
        }

        private static PointF LatLongToPixel(double latitude, double longitude, double worldSize)
        {
            double clampedLatitude = Math.Max(-85.05112878d, Math.Min(85.05112878d, latitude));
            double x = (longitude + 180d) / 360d * worldSize;
            double sinLatitude = Math.Sin(clampedLatitude * Math.PI / 180d);
            double y = (0.5d - (Math.Log((1d + sinLatitude) / (1d - sinLatitude)) / (4d * Math.PI))) * worldSize;
            return new PointF((float)x, (float)y);
        }

        private static GeoCoordinate ScreenToLatLong(MapViewport viewport, float screenX, float screenY)
        {
            double worldSize = TileSize * Math.Pow(2d, viewport.Zoom);
            double pixelX = viewport.TopLeftPixelX + screenX;
            double pixelY = viewport.TopLeftPixelY + screenY;
            double longitude = (pixelX / worldSize * 360d) - 180d;
            double mercator = Math.PI - (2d * Math.PI * pixelY / worldSize);
            double latitude = 180d / Math.PI * Math.Atan(Math.Sinh(mercator));

            return new GeoCoordinate
            {
                Latitude = latitude,
                Longitude = longitude
            };
        }

        private static PointF LatLongToScreenPoint(double latitude, double longitude, MapViewport viewport)
        {
            double worldSize = TileSize * Math.Pow(2d, viewport.Zoom);
            PointF worldPoint = LatLongToPixel(latitude, longitude, worldSize);
            return new PointF(
                worldPoint.X - viewport.TopLeftPixelX,
                worldPoint.Y - viewport.TopLeftPixelY);
        }

        private static int Mod(int value, int modulo)
        {
            int remainder = value % modulo;
            return remainder < 0 ? remainder + modulo : remainder;
        }

        private sealed class TileRenderResult
        {
            public Point DrawPoint { get; set; }
            public Bitmap Image { get; set; }
        }

        private sealed class MapViewport
        {
            public int Zoom { get; set; }
            public int TopLeftPixelX { get; set; }
            public int TopLeftPixelY { get; set; }
            public int MinTileX { get; set; }
            public int MinTileY { get; set; }
            public int MaxTileX { get; set; }
            public int MaxTileY { get; set; }
        }

        private sealed class MapRenderResult
        {
            public Bitmap Bitmap { get; set; }
            public string StatusMessage { get; set; }
            public string OverlaySourceText { get; set; }
        }

        private sealed class OverlayLayerRenderResult
        {
            public string StatusMessage { get; set; }
            public string SourceText { get; set; }
        }

        private sealed class MapTimelineSlot
        {
            public long ForecastUnixTime { get; set; }
            public DateTime LocalTime { get; set; }
            public double Temperature { get; set; }
            public double PrecipitationPercent { get; set; }
            public double WindSpeedKilometersPerHour { get; set; }
            public string ShortHeader { get; set; }
            public string LongLabel { get; set; }
        }

        private sealed class GeoCoordinate
        {
            public double Latitude { get; set; }
            public double Longitude { get; set; }
        }

        private sealed class SpatialForecastRequestLayout
        {
            public int Columns { get; set; }
            public int Rows { get; set; }
            public int ForecastHours { get; set; }
            public List<GeoCoordinate> Coordinates { get; set; }
        }

        private sealed class SpatialForecastGrid
        {
            public string CacheKey { get; set; }
            public int Columns { get; set; }
            public int Rows { get; set; }
            public long[] Times { get; set; }
            public List<SpatialForecastSample> Samples { get; set; }
        }

        private sealed class SpatialForecastSample
        {
            public double Latitude { get; set; }
            public double Longitude { get; set; }
            public double[] Temperature { get; set; }
            public double[] PrecipitationProbability { get; set; }
            public double[] Precipitation { get; set; }
            public double[] WindSpeed { get; set; }
        }

        private sealed class SpatialOverlaySamplePoint
        {
            public PointF ScreenPoint { get; set; }
            public double Value { get; set; }
        }

        private sealed class OverlayVisualSettings
        {
            public string DisplayName { get; set; }
            public string MapOperationCode { get; set; }
            public float TileOpacity { get; set; }
            public bool IncludeWindArrows { get; set; }
            public string PaletteDefinition { get; set; }
            public double ValueMin { get; set; }
            public double ValueMax { get; set; }
            public int OverlayAlpha { get; set; }
            public string LegendTitle { get; set; }
            public string LegendMinLabel { get; set; }
            public string LegendMidLabel { get; set; }
            public string LegendMaxLabel { get; set; }
            public LegendColorStop[] LegendStops { get; set; }
        }

        private sealed class LegendColorStop
        {
            public LegendColorStop(float position, Color color)
            {
                Position = position;
                Color = color;
            }

            public float Position { get; private set; }
            public Color Color { get; private set; }
        }

        private sealed class ImageAttributesScope : IDisposable
        {
            public ImageAttributesScope(float opacity)
            {
                System.Drawing.Imaging.ColorMatrix colorMatrix = new System.Drawing.Imaging.ColorMatrix
                {
                    Matrix33 = opacity
                };

                Attributes = new System.Drawing.Imaging.ImageAttributes();
                Attributes.SetColorMatrix(colorMatrix, System.Drawing.Imaging.ColorMatrixFlag.Default, System.Drawing.Imaging.ColorAdjustType.Bitmap);
            }

            public System.Drawing.Imaging.ImageAttributes Attributes { get; private set; }

            public void Dispose()
            {
                if (Attributes != null)
                {
                    Attributes.Dispose();
                    Attributes = null;
                }
            }
        }

        [DataContract]
        private sealed class OpenMeteoSpatialResponse
        {
            [DataMember(Name = "latitude")]
            public double Latitude { get; set; }

            [DataMember(Name = "longitude")]
            public double Longitude { get; set; }

            [DataMember(Name = "hourly")]
            public OpenMeteoSpatialHourly Hourly { get; set; }
        }

        [DataContract]
        private sealed class OpenMeteoSpatialHourly
        {
            [DataMember(Name = "time")]
            public List<long> Time { get; set; }

            [DataMember(Name = "temperature_2m")]
            public List<double> Temperature2m { get; set; }

            [DataMember(Name = "precipitation_probability")]
            public List<double> PrecipitationProbability { get; set; }

            [DataMember(Name = "wind_speed_10m")]
            public List<double> WindSpeed10m { get; set; }

            [DataMember(Name = "precipitation")]
            public List<double> Precipitation { get; set; }
        }

        [DataContract]
        private sealed class RainViewerResponse
        {
            [DataMember(Name = "host")]
            public string Host { get; set; }

            [DataMember(Name = "radar")]
            public RainViewerRadar Radar { get; set; }
        }

        [DataContract]
        private sealed class RainViewerRadar
        {
            [DataMember(Name = "past")]
            public List<RainViewerFrame> Past { get; set; }
        }

        [DataContract]
        private sealed class RainViewerFrame
        {
            [DataMember(Name = "time")]
            public long Time { get; set; }

            [DataMember(Name = "path")]
            public string Path { get; set; }
        }
    }
}
