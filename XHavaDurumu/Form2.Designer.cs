namespace XHavaDurumu
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.pnlContainer = new XHavaDurumu.TransparanPanel();
            this.flowForecastDays = new System.Windows.Forms.FlowLayoutPanel();
            this.chartForecast = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnRuzgar = new System.Windows.Forms.Button();
            this.btnYagis = new System.Windows.Forms.Button();
            this.btnSicaklik = new System.Windows.Forms.Button();
            this.btnHarita = new System.Windows.Forms.Button();
            this.pnlInsightTertiary = new XHavaDurumu.TransparanPanel();
            this.lblInsightTertiaryMeta = new System.Windows.Forms.Label();
            this.lblInsightTertiaryValue = new System.Windows.Forms.Label();
            this.lblInsightTertiaryTitle = new System.Windows.Forms.Label();
            this.pnlInsightSecondary = new XHavaDurumu.TransparanPanel();
            this.lblInsightSecondaryMeta = new System.Windows.Forms.Label();
            this.lblInsightSecondaryValue = new System.Windows.Forms.Label();
            this.lblInsightSecondaryTitle = new System.Windows.Forms.Label();
            this.pnlInsightPrimary = new XHavaDurumu.TransparanPanel();
            this.lblInsightPrimaryMeta = new System.Windows.Forms.Label();
            this.lblInsightPrimaryValue = new System.Windows.Forms.Label();
            this.lblInsightPrimaryTitle = new System.Windows.Forms.Label();
            this.btnTemaDegistir = new System.Windows.Forms.Button();
            this.lblInsightSubtitle = new System.Windows.Forms.Label();
            this.lblInsightTitle = new System.Windows.Forms.Label();
            this.lblChartCaption = new System.Windows.Forms.Label();
            this.lblCondition = new System.Windows.Forms.Label();
            this.lblHeaderMeta = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblMetricInfo = new System.Windows.Forms.Label();
            this.lblBigTemp = new System.Windows.Forms.Label();
            this.lblWeatherIcon = new System.Windows.Forms.Label();
            this.lblCity = new System.Windows.Forms.Label();
            this.pnlContainer.SuspendLayout();
            this.pnlInsightTertiary.SuspendLayout();
            this.pnlInsightSecondary.SuspendLayout();
            this.pnlInsightPrimary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartForecast)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlContainer
            // 
            this.pnlContainer.BackColor = System.Drawing.Color.Transparent;
            this.pnlContainer.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(96)))));
            this.pnlContainer.Controls.Add(this.flowForecastDays);
            this.pnlContainer.Controls.Add(this.chartForecast);
            this.pnlContainer.Controls.Add(this.btnRuzgar);
            this.pnlContainer.Controls.Add(this.btnYagis);
            this.pnlContainer.Controls.Add(this.btnSicaklik);
            this.pnlContainer.Controls.Add(this.btnHarita);
            this.pnlContainer.Controls.Add(this.pnlInsightTertiary);
            this.pnlContainer.Controls.Add(this.pnlInsightSecondary);
            this.pnlContainer.Controls.Add(this.pnlInsightPrimary);
            this.pnlContainer.Controls.Add(this.btnTemaDegistir);
            this.pnlContainer.Controls.Add(this.lblInsightSubtitle);
            this.pnlContainer.Controls.Add(this.lblInsightTitle);
            this.pnlContainer.Controls.Add(this.lblChartCaption);
            this.pnlContainer.Controls.Add(this.lblCondition);
            this.pnlContainer.Controls.Add(this.lblHeaderMeta);
            this.pnlContainer.Controls.Add(this.lblHeaderTitle);
            this.pnlContainer.Controls.Add(this.lblMetricInfo);
            this.pnlContainer.Controls.Add(this.lblBigTemp);
            this.pnlContainer.Controls.Add(this.lblWeatherIcon);
            this.pnlContainer.Controls.Add(this.lblCity);
            this.pnlContainer.CornerRadius = 24;
            this.pnlContainer.Location = new System.Drawing.Point(18, 16);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.PanelColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlContainer.Size = new System.Drawing.Size(944, 690);
            this.pnlContainer.TabIndex = 0;
            // 
            // flowForecastDays
            // 
            this.flowForecastDays.BackColor = System.Drawing.Color.Transparent;
            this.flowForecastDays.Location = new System.Drawing.Point(28, 560);
            this.flowForecastDays.Name = "flowForecastDays";
            this.flowForecastDays.Size = new System.Drawing.Size(888, 118);
            this.flowForecastDays.TabIndex = 18;
            this.flowForecastDays.WrapContents = false;
            // 
            // chartForecast
            // 
            chartArea1.Name = "ChartArea1";
            this.chartForecast.ChartAreas.Add(chartArea1);
            this.chartForecast.Location = new System.Drawing.Point(28, 326);
            this.chartForecast.Name = "chartForecast";
            this.chartForecast.Size = new System.Drawing.Size(888, 224);
            this.chartForecast.TabIndex = 17;
            this.chartForecast.Text = "chartForecast";
            // 
            // btnRuzgar
            // 
            this.btnRuzgar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRuzgar.FlatAppearance.BorderSize = 0;
            this.btnRuzgar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRuzgar.Font = new System.Drawing.Font("Segoe UI Semibold", 10.4F);
            this.btnRuzgar.Location = new System.Drawing.Point(822, 165);
            this.btnRuzgar.Name = "btnRuzgar";
            this.btnRuzgar.Size = new System.Drawing.Size(94, 38);
            this.btnRuzgar.TabIndex = 16;
            this.btnRuzgar.Text = "R\u00fczg\u00e2r";
            this.btnRuzgar.UseVisualStyleBackColor = true;
            this.btnRuzgar.Click += new System.EventHandler(this.BtnRuzgar_Click);
            // 
            // btnYagis
            // 
            this.btnYagis.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYagis.FlatAppearance.BorderSize = 0;
            this.btnYagis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYagis.Font = new System.Drawing.Font("Segoe UI Semibold", 10.4F);
            this.btnYagis.Location = new System.Drawing.Point(718, 165);
            this.btnYagis.Name = "btnYagis";
            this.btnYagis.Size = new System.Drawing.Size(94, 38);
            this.btnYagis.TabIndex = 15;
            this.btnYagis.Text = "Ya\u011f\u0131\u015f";
            this.btnYagis.UseVisualStyleBackColor = true;
            this.btnYagis.Click += new System.EventHandler(this.BtnYagis_Click);
            // 
            // btnSicaklik
            // 
            this.btnSicaklik.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSicaklik.FlatAppearance.BorderSize = 0;
            this.btnSicaklik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSicaklik.Font = new System.Drawing.Font("Segoe UI Semibold", 10.4F);
            this.btnSicaklik.Location = new System.Drawing.Point(614, 165);
            this.btnSicaklik.Name = "btnSicaklik";
            this.btnSicaklik.Size = new System.Drawing.Size(94, 38);
            this.btnSicaklik.TabIndex = 14;
            this.btnSicaklik.Text = "S\u0131cakl\u0131k";
            this.btnSicaklik.UseVisualStyleBackColor = true;
            this.btnSicaklik.Click += new System.EventHandler(this.BtnSicaklik_Click);
            // 
            // btnHarita
            // 
            this.btnHarita.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.btnHarita.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHarita.FlatAppearance.BorderSize = 0;
            this.btnHarita.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHarita.Font = new System.Drawing.Font("Segoe UI Semibold", 9.4F, System.Drawing.FontStyle.Bold);
            this.btnHarita.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(73)))));
            this.btnHarita.Location = new System.Drawing.Point(634, 22);
            this.btnHarita.Name = "btnHarita";
            this.btnHarita.Size = new System.Drawing.Size(136, 42);
            this.btnHarita.TabIndex = 19;
            this.btnHarita.Text = "Haritayı Aç";
            this.btnHarita.UseVisualStyleBackColor = false;
            this.btnHarita.Click += new System.EventHandler(this.BtnHarita_Click);
            // 
            // pnlInsightTertiary
            // 
            this.pnlInsightTertiary.BackColor = System.Drawing.Color.Transparent;
            this.pnlInsightTertiary.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(96)))));
            this.pnlInsightTertiary.Controls.Add(this.lblInsightTertiaryMeta);
            this.pnlInsightTertiary.Controls.Add(this.lblInsightTertiaryValue);
            this.pnlInsightTertiary.Controls.Add(this.lblInsightTertiaryTitle);
            this.pnlInsightTertiary.CornerRadius = 18;
            this.pnlInsightTertiary.Location = new System.Drawing.Point(628, 222);
            this.pnlInsightTertiary.Name = "pnlInsightTertiary";
            this.pnlInsightTertiary.PanelColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))), ((int)(((byte)(255)))));
            this.pnlInsightTertiary.Size = new System.Drawing.Size(288, 86);
            this.pnlInsightTertiary.TabIndex = 13;
            // 
            // lblInsightTertiaryMeta
            // 
            this.lblInsightTertiaryMeta.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightTertiaryMeta.Font = new System.Drawing.Font("Segoe UI", 8.6F);
            this.lblInsightTertiaryMeta.Location = new System.Drawing.Point(16, 56);
            this.lblInsightTertiaryMeta.Name = "lblInsightTertiaryMeta";
            this.lblInsightTertiaryMeta.Size = new System.Drawing.Size(256, 18);
            this.lblInsightTertiaryMeta.TabIndex = 2;
            this.lblInsightTertiaryMeta.Text = "5 noktan\u0131n ortalamas\u0131";
            // 
            // lblInsightTertiaryValue
            // 
            this.lblInsightTertiaryValue.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightTertiaryValue.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblInsightTertiaryValue.Location = new System.Drawing.Point(16, 24);
            this.lblInsightTertiaryValue.Name = "lblInsightTertiaryValue";
            this.lblInsightTertiaryValue.Size = new System.Drawing.Size(256, 34);
            this.lblInsightTertiaryValue.TabIndex = 1;
            this.lblInsightTertiaryValue.Text = "18\u00b0C";
            // 
            // lblInsightTertiaryTitle
            // 
            this.lblInsightTertiaryTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightTertiaryTitle.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblInsightTertiaryTitle.Location = new System.Drawing.Point(16, 10);
            this.lblInsightTertiaryTitle.Name = "lblInsightTertiaryTitle";
            this.lblInsightTertiaryTitle.Size = new System.Drawing.Size(170, 18);
            this.lblInsightTertiaryTitle.TabIndex = 0;
            this.lblInsightTertiaryTitle.Text = "Ortalama";
            // 
            // pnlInsightSecondary
            // 
            this.pnlInsightSecondary.BackColor = System.Drawing.Color.Transparent;
            this.pnlInsightSecondary.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(96)))));
            this.pnlInsightSecondary.Controls.Add(this.lblInsightSecondaryMeta);
            this.pnlInsightSecondary.Controls.Add(this.lblInsightSecondaryValue);
            this.pnlInsightSecondary.Controls.Add(this.lblInsightSecondaryTitle);
            this.pnlInsightSecondary.CornerRadius = 18;
            this.pnlInsightSecondary.Location = new System.Drawing.Point(328, 222);
            this.pnlInsightSecondary.Name = "pnlInsightSecondary";
            this.pnlInsightSecondary.PanelColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))), ((int)(((byte)(255)))));
            this.pnlInsightSecondary.Size = new System.Drawing.Size(288, 86);
            this.pnlInsightSecondary.TabIndex = 12;
            // 
            // lblInsightSecondaryMeta
            // 
            this.lblInsightSecondaryMeta.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightSecondaryMeta.Font = new System.Drawing.Font("Segoe UI", 8.6F);
            this.lblInsightSecondaryMeta.Location = new System.Drawing.Point(16, 56);
            this.lblInsightSecondaryMeta.Name = "lblInsightSecondaryMeta";
            this.lblInsightSecondaryMeta.Size = new System.Drawing.Size(256, 18);
            this.lblInsightSecondaryMeta.TabIndex = 2;
            this.lblInsightSecondaryMeta.Text = "Cum 09:00";
            // 
            // lblInsightSecondaryValue
            // 
            this.lblInsightSecondaryValue.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightSecondaryValue.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblInsightSecondaryValue.Location = new System.Drawing.Point(16, 24);
            this.lblInsightSecondaryValue.Name = "lblInsightSecondaryValue";
            this.lblInsightSecondaryValue.Size = new System.Drawing.Size(256, 34);
            this.lblInsightSecondaryValue.TabIndex = 1;
            this.lblInsightSecondaryValue.Text = "21\u00b0C";
            // 
            // lblInsightSecondaryTitle
            // 
            this.lblInsightSecondaryTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightSecondaryTitle.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblInsightSecondaryTitle.Location = new System.Drawing.Point(16, 10);
            this.lblInsightSecondaryTitle.Name = "lblInsightSecondaryTitle";
            this.lblInsightSecondaryTitle.Size = new System.Drawing.Size(170, 18);
            this.lblInsightSecondaryTitle.TabIndex = 0;
            this.lblInsightSecondaryTitle.Text = "En y\u00fcksek";
            // 
            // pnlInsightPrimary
            // 
            this.pnlInsightPrimary.BackColor = System.Drawing.Color.Transparent;
            this.pnlInsightPrimary.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(40)))), ((int)(((byte)(64)))), ((int)(((byte)(96)))));
            this.pnlInsightPrimary.Controls.Add(this.lblInsightPrimaryMeta);
            this.pnlInsightPrimary.Controls.Add(this.lblInsightPrimaryValue);
            this.pnlInsightPrimary.Controls.Add(this.lblInsightPrimaryTitle);
            this.pnlInsightPrimary.CornerRadius = 18;
            this.pnlInsightPrimary.Location = new System.Drawing.Point(28, 222);
            this.pnlInsightPrimary.Name = "pnlInsightPrimary";
            this.pnlInsightPrimary.PanelColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))), ((int)(((byte)(255)))));
            this.pnlInsightPrimary.Size = new System.Drawing.Size(288, 86);
            this.pnlInsightPrimary.TabIndex = 11;
            // 
            // lblInsightPrimaryMeta
            // 
            this.lblInsightPrimaryMeta.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightPrimaryMeta.Font = new System.Drawing.Font("Segoe UI", 8.6F);
            this.lblInsightPrimaryMeta.Location = new System.Drawing.Point(16, 56);
            this.lblInsightPrimaryMeta.Name = "lblInsightPrimaryMeta";
            this.lblInsightPrimaryMeta.Size = new System.Drawing.Size(256, 18);
            this.lblInsightPrimaryMeta.TabIndex = 2;
            this.lblInsightPrimaryMeta.Text = "Cum 09:00";
            // 
            // lblInsightPrimaryValue
            // 
            this.lblInsightPrimaryValue.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightPrimaryValue.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblInsightPrimaryValue.Location = new System.Drawing.Point(16, 24);
            this.lblInsightPrimaryValue.Name = "lblInsightPrimaryValue";
            this.lblInsightPrimaryValue.Size = new System.Drawing.Size(256, 34);
            this.lblInsightPrimaryValue.TabIndex = 1;
            this.lblInsightPrimaryValue.Text = "16\u00b0C";
            // 
            // lblInsightPrimaryTitle
            // 
            this.lblInsightPrimaryTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightPrimaryTitle.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblInsightPrimaryTitle.Location = new System.Drawing.Point(16, 10);
            this.lblInsightPrimaryTitle.Name = "lblInsightPrimaryTitle";
            this.lblInsightPrimaryTitle.Size = new System.Drawing.Size(170, 18);
            this.lblInsightPrimaryTitle.TabIndex = 0;
            this.lblInsightPrimaryTitle.Text = "\u0130lk s\u0131cakl\u0131k";
            // 
            // btnTemaDegistir
            // 
            this.btnTemaDegistir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.btnTemaDegistir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTemaDegistir.FlatAppearance.BorderSize = 0;
            this.btnTemaDegistir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemaDegistir.Font = new System.Drawing.Font("Segoe UI Semibold", 9.4F, System.Drawing.FontStyle.Bold);
            this.btnTemaDegistir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(73)))));
            this.btnTemaDegistir.Location = new System.Drawing.Point(780, 22);
            this.btnTemaDegistir.Name = "btnTemaDegistir";
            this.btnTemaDegistir.Size = new System.Drawing.Size(136, 42);
            this.btnTemaDegistir.TabIndex = 10;
            this.btnTemaDegistir.Text = "Koyu Tema";
            this.btnTemaDegistir.UseVisualStyleBackColor = false;
            this.btnTemaDegistir.Click += new System.EventHandler(this.BtnTemaDegistir_Click);
            // 
            // lblInsightSubtitle
            // 
            this.lblInsightSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInsightSubtitle.Location = new System.Drawing.Point(28, 188);
            this.lblInsightSubtitle.Name = "lblInsightSubtitle";
            this.lblInsightSubtitle.Size = new System.Drawing.Size(460, 20);
            this.lblInsightSubtitle.TabIndex = 9;
            this.lblInsightSubtitle.Text = "Se\u00e7ilen metri\u011fin \u00f6zetini ve 5 g\u00fcnl\u00fck tahmin kartlar\u0131n\u0131 ayn\u0131 ekranda g\u00f6r.";
            // 
            // lblInsightTitle
            // 
            this.lblInsightTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblInsightTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblInsightTitle.Location = new System.Drawing.Point(28, 164);
            this.lblInsightTitle.Name = "lblInsightTitle";
            this.lblInsightTitle.Size = new System.Drawing.Size(170, 24);
            this.lblInsightTitle.TabIndex = 8;
            this.lblInsightTitle.Text = "H\u0131zl\u0131 bak\u0131\u015f";
            // 
            // lblChartCaption
            // 
            this.lblChartCaption.BackColor = System.Drawing.Color.Transparent;
            this.lblChartCaption.Font = new System.Drawing.Font("Segoe UI", 9.4F);
            this.lblChartCaption.Location = new System.Drawing.Point(28, 520);
            this.lblChartCaption.Name = "lblChartCaption";
            this.lblChartCaption.Size = new System.Drawing.Size(888, 21);
            this.lblChartCaption.TabIndex = 7;
            this.lblChartCaption.Text = "Saatlik s\u0131cakl\u0131k grafi\u011fi";
            // 
            // lblCondition
            // 
            this.lblCondition.BackColor = System.Drawing.Color.Transparent;
            this.lblCondition.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblCondition.Location = new System.Drawing.Point(620, 128);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(296, 38);
            this.lblCondition.TabIndex = 6;
            this.lblCondition.Text = "A\u00e7\u0131k";
            this.lblCondition.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblHeaderMeta
            // 
            this.lblHeaderMeta.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderMeta.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblHeaderMeta.Location = new System.Drawing.Point(620, 82);
            this.lblHeaderMeta.Name = "lblHeaderMeta";
            this.lblHeaderMeta.Size = new System.Drawing.Size(296, 46);
            this.lblHeaderMeta.TabIndex = 5;
            this.lblHeaderMeta.Text = "\u0130stanbul, TR\r\nG\u00fcncellendi: 03.04.2026 18:12";
            this.lblHeaderMeta.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.Location = new System.Drawing.Point(620, 22);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(144, 42);
            this.lblHeaderTitle.TabIndex = 4;
            this.lblHeaderTitle.Text = "Hava durumu";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblMetricInfo
            // 
            this.lblMetricInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblMetricInfo.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblMetricInfo.Location = new System.Drawing.Point(214, 52);
            this.lblMetricInfo.Name = "lblMetricInfo";
            this.lblMetricInfo.Size = new System.Drawing.Size(250, 96);
            this.lblMetricInfo.TabIndex = 3;
            this.lblMetricInfo.Text = "Ya\u011f\u0131\u015f: 0%\r\nNem: 59%\r\nR\u00fczg\u00e2r: 13 km/sa";
            // 
            // lblBigTemp
            // 
            this.lblBigTemp.BackColor = System.Drawing.Color.Transparent;
            this.lblBigTemp.Font = new System.Drawing.Font("Segoe UI Light", 40F);
            this.lblBigTemp.Location = new System.Drawing.Point(100, 42);
            this.lblBigTemp.Name = "lblBigTemp";
            this.lblBigTemp.Size = new System.Drawing.Size(116, 88);
            this.lblBigTemp.TabIndex = 2;
            this.lblBigTemp.Text = "0\u00b0";
            this.lblBigTemp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWeatherIcon
            // 
            this.lblWeatherIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblWeatherIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 34F);
            this.lblWeatherIcon.Location = new System.Drawing.Point(28, 48);
            this.lblWeatherIcon.Name = "lblWeatherIcon";
            this.lblWeatherIcon.Size = new System.Drawing.Size(68, 68);
            this.lblWeatherIcon.TabIndex = 1;
            this.lblWeatherIcon.Text = "\u2600";
            this.lblWeatherIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCity
            // 
            this.lblCity.BackColor = System.Drawing.Color.Transparent;
            this.lblCity.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblCity.Location = new System.Drawing.Point(29, 19);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(420, 25);
            this.lblCity.TabIndex = 0;
            this.lblCity.Text = "\u0130stanbul";
            // 
            // Form2
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(980, 724);
            this.Controls.Add(this.pnlContainer);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Grafik G\u00f6r\u00fcn\u00fcm\u00fc";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.pnlInsightTertiary.ResumeLayout(false);
            this.pnlInsightSecondary.ResumeLayout(false);
            this.pnlInsightPrimary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartForecast)).EndInit();
            this.ResumeLayout(false);

        }

        private XHavaDurumu.TransparanPanel pnlContainer;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.Label lblWeatherIcon;
        private System.Windows.Forms.Label lblBigTemp;
        private System.Windows.Forms.Label lblMetricInfo;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderMeta;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.Label lblChartCaption;
        private System.Windows.Forms.Button btnTemaDegistir;
        private System.Windows.Forms.Label lblInsightSubtitle;
        private System.Windows.Forms.Label lblInsightTitle;
        private System.Windows.Forms.Button btnSicaklik;
        private System.Windows.Forms.Button btnHarita;
        private System.Windows.Forms.Button btnYagis;
        private System.Windows.Forms.Button btnRuzgar;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartForecast;
        private System.Windows.Forms.FlowLayoutPanel flowForecastDays;
        private XHavaDurumu.TransparanPanel pnlInsightPrimary;
        private System.Windows.Forms.Label lblInsightPrimaryMeta;
        private System.Windows.Forms.Label lblInsightPrimaryValue;
        private System.Windows.Forms.Label lblInsightPrimaryTitle;
        private XHavaDurumu.TransparanPanel pnlInsightSecondary;
        private System.Windows.Forms.Label lblInsightSecondaryMeta;
        private System.Windows.Forms.Label lblInsightSecondaryValue;
        private System.Windows.Forms.Label lblInsightSecondaryTitle;
        private XHavaDurumu.TransparanPanel pnlInsightTertiary;
        private System.Windows.Forms.Label lblInsightTertiaryMeta;
        private System.Windows.Forms.Label lblInsightTertiaryValue;
        private System.Windows.Forms.Label lblInsightTertiaryTitle;
    }
}
