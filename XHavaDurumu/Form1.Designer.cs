namespace XHavaDurumu
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblHighlightsTitle = new System.Windows.Forms.Label();
            this.lblForecastTitle = new System.Windows.Forms.Label();
            this.flowForecast = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlFeelsLike = new XHavaDurumu.TransparanPanel();
            this.picFeelsLikeIcon = new System.Windows.Forms.PictureBox();
            this.lblFeelsLikeValue = new System.Windows.Forms.Label();
            this.lblFeelsLikeTitle = new System.Windows.Forms.Label();
            this.pnlWind = new XHavaDurumu.TransparanPanel();
            this.picWindIcon = new System.Windows.Forms.PictureBox();
            this.lblWindValue = new System.Windows.Forms.Label();
            this.lblWindTitle = new System.Windows.Forms.Label();
            this.pnlHumidity = new XHavaDurumu.TransparanPanel();
            this.lblHumidityIcon = new System.Windows.Forms.Label();
            this.lblHumidityValue = new System.Windows.Forms.Label();
            this.lblHumidityTitle = new System.Windows.Forms.Label();
            this.pnlMainCard = new XHavaDurumu.TransparanPanel();
            this.lblCity = new System.Windows.Forms.Label();
            this.lblTodayBadge = new System.Windows.Forms.Label();
            this.lblUpdatedAt = new System.Windows.Forms.Label();
            this.lblCondition = new System.Windows.Forms.Label();
            this.lblWeatherIcon = new System.Windows.Forms.Label();
            this.lblTemperature = new System.Windows.Forms.Label();
            this.pnlSearch = new XHavaDurumu.TransparanPanel();
            this.lblSearchHint = new System.Windows.Forms.Label();
            this.lblSearchTitle = new System.Windows.Forms.Label();
            this.btnGrafikGoster = new System.Windows.Forms.Button();
            this.btnTema = new System.Windows.Forms.Button();
            this.btnGetir = new System.Windows.Forms.Button();
            this.txtSehir = new System.Windows.Forms.TextBox();
            this.pnlFeelsLike.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFeelsLikeIcon)).BeginInit();
            this.pnlWind.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picWindIcon)).BeginInit();
            this.pnlHumidity.SuspendLayout();
            this.pnlMainCard.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblHighlightsTitle
            // 
            this.lblHighlightsTitle.AutoSize = true;
            this.lblHighlightsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHighlightsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblHighlightsTitle.ForeColor = System.Drawing.Color.White;
            this.lblHighlightsTitle.Location = new System.Drawing.Point(28, 380);
            this.lblHighlightsTitle.Name = "lblHighlightsTitle";
            this.lblHighlightsTitle.Size = new System.Drawing.Size(174, 28);
            this.lblHighlightsTitle.TabIndex = 2;
            this.lblHighlightsTitle.Text = "Öne Çıkan Bilgiler";
            // 
            // lblForecastTitle
            // 
            this.lblForecastTitle.AutoSize = true;
            this.lblForecastTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblForecastTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblForecastTitle.ForeColor = System.Drawing.Color.White;
            this.lblForecastTitle.Location = new System.Drawing.Point(28, 529);
            this.lblForecastTitle.Name = "lblForecastTitle";
            this.lblForecastTitle.Size = new System.Drawing.Size(188, 28);
            this.lblForecastTitle.TabIndex = 6;
            this.lblForecastTitle.Text = "Beş Günlük Tahmin";
            // 
            // flowForecast
            // 
            this.flowForecast.BackColor = System.Drawing.Color.Transparent;
            this.flowForecast.Location = new System.Drawing.Point(28, 565);
            this.flowForecast.Name = "flowForecast";
            this.flowForecast.Size = new System.Drawing.Size(828, 96);
            this.flowForecast.TabIndex = 7;
            this.flowForecast.WrapContents = false;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.2F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblStatus.Location = new System.Drawing.Point(28, 683);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(828, 22);
            this.lblStatus.TabIndex = 8;
            this.lblStatus.Text = "Bir şehir araması yapmaya hazırsınız.";
            // 
            // pnlFeelsLike
            // 
            this.pnlFeelsLike.BackColor = System.Drawing.Color.Transparent;
            this.pnlFeelsLike.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(33)))), ((int)(((byte)(56)))), ((int)(((byte)(90)))));
            this.pnlFeelsLike.Controls.Add(this.picFeelsLikeIcon);
            this.pnlFeelsLike.Controls.Add(this.lblFeelsLikeValue);
            this.pnlFeelsLike.Controls.Add(this.lblFeelsLikeTitle);
            this.pnlFeelsLike.CornerRadius = 18;
            this.pnlFeelsLike.Location = new System.Drawing.Point(606, 419);
            this.pnlFeelsLike.Name = "pnlFeelsLike";
            this.pnlFeelsLike.PanelColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlFeelsLike.Size = new System.Drawing.Size(250, 88);
            this.pnlFeelsLike.TabIndex = 5;
            // 
            // picFeelsLikeIcon
            // 
            this.picFeelsLikeIcon.BackColor = System.Drawing.Color.Transparent;
            this.picFeelsLikeIcon.Location = new System.Drawing.Point(186, 22);
            this.picFeelsLikeIcon.Name = "picFeelsLikeIcon";
            this.picFeelsLikeIcon.Size = new System.Drawing.Size(38, 38);
            this.picFeelsLikeIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFeelsLikeIcon.TabIndex = 2;
            this.picFeelsLikeIcon.TabStop = false;
            // 
            // lblFeelsLikeValue
            // 
            this.lblFeelsLikeValue.AutoSize = true;
            this.lblFeelsLikeValue.BackColor = System.Drawing.Color.Transparent;
            this.lblFeelsLikeValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblFeelsLikeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(54)))), ((int)(((byte)(64)))));
            this.lblFeelsLikeValue.Location = new System.Drawing.Point(20, 39);
            this.lblFeelsLikeValue.Name = "lblFeelsLikeValue";
            this.lblFeelsLikeValue.Size = new System.Drawing.Size(58, 30);
            this.lblFeelsLikeValue.TabIndex = 1;
            this.lblFeelsLikeValue.Text = "20°C";
            // 
            // lblFeelsLikeTitle
            // 
            this.lblFeelsLikeTitle.AutoSize = true;
            this.lblFeelsLikeTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblFeelsLikeTitle.Font = new System.Drawing.Font("Segoe UI", 9.8F);
            this.lblFeelsLikeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(105)))), ((int)(((byte)(118)))));
            this.lblFeelsLikeTitle.Location = new System.Drawing.Point(20, 16);
            this.lblFeelsLikeTitle.Name = "lblFeelsLikeTitle";
            this.lblFeelsLikeTitle.Size = new System.Drawing.Size(86, 23);
            this.lblFeelsLikeTitle.TabIndex = 0;
            this.lblFeelsLikeTitle.Text = "Hissedilen";
            // 
            // pnlWind
            // 
            this.pnlWind.BackColor = System.Drawing.Color.Transparent;
            this.pnlWind.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(33)))), ((int)(((byte)(56)))), ((int)(((byte)(90)))));
            this.pnlWind.Controls.Add(this.picWindIcon);
            this.pnlWind.Controls.Add(this.lblWindValue);
            this.pnlWind.Controls.Add(this.lblWindTitle);
            this.pnlWind.CornerRadius = 18;
            this.pnlWind.Location = new System.Drawing.Point(317, 419);
            this.pnlWind.Name = "pnlWind";
            this.pnlWind.PanelColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlWind.Size = new System.Drawing.Size(250, 88);
            this.pnlWind.TabIndex = 4;
            // 
            // picWindIcon
            // 
            this.picWindIcon.BackColor = System.Drawing.Color.Transparent;
            this.picWindIcon.Location = new System.Drawing.Point(176, 21);
            this.picWindIcon.Name = "picWindIcon";
            this.picWindIcon.Size = new System.Drawing.Size(42, 42);
            this.picWindIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picWindIcon.TabIndex = 2;
            this.picWindIcon.TabStop = false;
            // 
            // lblWindValue
            // 
            this.lblWindValue.AutoSize = true;
            this.lblWindValue.BackColor = System.Drawing.Color.Transparent;
            this.lblWindValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblWindValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(54)))), ((int)(((byte)(64)))));
            this.lblWindValue.Location = new System.Drawing.Point(20, 39);
            this.lblWindValue.Name = "lblWindValue";
            this.lblWindValue.Size = new System.Drawing.Size(98, 30);
            this.lblWindValue.TabIndex = 1;
            this.lblWindValue.Text = "12 km/sa";
            // 
            // lblWindTitle
            // 
            this.lblWindTitle.AutoSize = true;
            this.lblWindTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblWindTitle.Font = new System.Drawing.Font("Segoe UI", 9.8F);
            this.lblWindTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(105)))), ((int)(((byte)(118)))));
            this.lblWindTitle.Location = new System.Drawing.Point(20, 16);
            this.lblWindTitle.Name = "lblWindTitle";
            this.lblWindTitle.Size = new System.Drawing.Size(63, 23);
            this.lblWindTitle.TabIndex = 0;
            this.lblWindTitle.Text = "Rüzgâr";
            // 
            // pnlHumidity
            // 
            this.pnlHumidity.BackColor = System.Drawing.Color.Transparent;
            this.pnlHumidity.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(33)))), ((int)(((byte)(56)))), ((int)(((byte)(90)))));
            this.pnlHumidity.Controls.Add(this.lblHumidityIcon);
            this.pnlHumidity.Controls.Add(this.lblHumidityValue);
            this.pnlHumidity.Controls.Add(this.lblHumidityTitle);
            this.pnlHumidity.CornerRadius = 18;
            this.pnlHumidity.Location = new System.Drawing.Point(28, 419);
            this.pnlHumidity.Name = "pnlHumidity";
            this.pnlHumidity.PanelColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlHumidity.Size = new System.Drawing.Size(250, 88);
            this.pnlHumidity.TabIndex = 3;
            // 
            // lblHumidityIcon
            // 
            this.lblHumidityIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblHumidityIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 20F);
            this.lblHumidityIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(54)))), ((int)(((byte)(64)))));
            this.lblHumidityIcon.Location = new System.Drawing.Point(183, 21);
            this.lblHumidityIcon.Name = "lblHumidityIcon";
            this.lblHumidityIcon.Size = new System.Drawing.Size(42, 42);
            this.lblHumidityIcon.TabIndex = 2;
            this.lblHumidityIcon.Text = "💧";
            this.lblHumidityIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblHumidityValue
            // 
            this.lblHumidityValue.AutoSize = true;
            this.lblHumidityValue.BackColor = System.Drawing.Color.Transparent;
            this.lblHumidityValue.Font = new System.Drawing.Font("Segoe UI Semibold", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblHumidityValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(54)))), ((int)(((byte)(64)))));
            this.lblHumidityValue.Location = new System.Drawing.Point(20, 39);
            this.lblHumidityValue.Name = "lblHumidityValue";
            this.lblHumidityValue.Size = new System.Drawing.Size(55, 30);
            this.lblHumidityValue.TabIndex = 1;
            this.lblHumidityValue.Text = "65%";
            // 
            // lblHumidityTitle
            // 
            this.lblHumidityTitle.AutoSize = true;
            this.lblHumidityTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblHumidityTitle.Font = new System.Drawing.Font("Segoe UI", 9.8F);
            this.lblHumidityTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(105)))), ((int)(((byte)(118)))));
            this.lblHumidityTitle.Location = new System.Drawing.Point(20, 16);
            this.lblHumidityTitle.Name = "lblHumidityTitle";
            this.lblHumidityTitle.Size = new System.Drawing.Size(47, 23);
            this.lblHumidityTitle.TabIndex = 0;
            this.lblHumidityTitle.Text = "Nem";
            // 
            // pnlMainCard
            // 
            this.pnlMainCard.BackColor = System.Drawing.Color.Transparent;
            this.pnlMainCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(33)))), ((int)(((byte)(56)))), ((int)(((byte)(90)))));
            this.pnlMainCard.Controls.Add(this.lblCity);
            this.pnlMainCard.Controls.Add(this.lblTodayBadge);
            this.pnlMainCard.Controls.Add(this.lblUpdatedAt);
            this.pnlMainCard.Controls.Add(this.lblCondition);
            this.pnlMainCard.Controls.Add(this.lblWeatherIcon);
            this.pnlMainCard.Controls.Add(this.lblTemperature);
            this.pnlMainCard.CornerRadius = 24;
            this.pnlMainCard.Location = new System.Drawing.Point(28, 142);
            this.pnlMainCard.Name = "pnlMainCard";
            this.pnlMainCard.PanelColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlMainCard.Size = new System.Drawing.Size(828, 228);
            this.pnlMainCard.TabIndex = 1;
            // 
            // lblCity
            // 
            this.lblCity.AutoEllipsis = true;
            this.lblCity.BackColor = System.Drawing.Color.Transparent;
            this.lblCity.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblCity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(73)))));
            this.lblCity.Location = new System.Drawing.Point(30, 39);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(420, 34);
            this.lblCity.TabIndex = 0;
            this.lblCity.Text = "İstanbul, TR";
            // 
            // lblTodayBadge
            // 
            this.lblTodayBadge.AutoSize = true;
            this.lblTodayBadge.BackColor = System.Drawing.Color.Transparent;
            this.lblTodayBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblTodayBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(91)))), ((int)(((byte)(118)))));
            this.lblTodayBadge.Location = new System.Drawing.Point(27, 20);
            this.lblTodayBadge.Name = "lblTodayBadge";
            this.lblTodayBadge.Size = new System.Drawing.Size(111, 20);
            this.lblTodayBadge.TabIndex = 5;
            this.lblTodayBadge.Text = "Bugünün Özeti";
            // 
            // lblUpdatedAt
            // 
            this.lblUpdatedAt.AutoSize = true;
            this.lblUpdatedAt.BackColor = System.Drawing.Color.Transparent;
            this.lblUpdatedAt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUpdatedAt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(105)))), ((int)(((byte)(118)))));
            this.lblUpdatedAt.Location = new System.Drawing.Point(31, 191);
            this.lblUpdatedAt.Name = "lblUpdatedAt";
            this.lblUpdatedAt.Size = new System.Drawing.Size(90, 20);
            this.lblUpdatedAt.TabIndex = 4;
            this.lblUpdatedAt.Text = "Güncellendi:";
            // 
            // lblCondition
            // 
            this.lblCondition.AutoSize = true;
            this.lblCondition.BackColor = System.Drawing.Color.Transparent;
            this.lblCondition.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblCondition.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(61)))), ((int)(((byte)(76)))));
            this.lblCondition.Location = new System.Drawing.Point(31, 154);
            this.lblCondition.Name = "lblCondition";
            this.lblCondition.Size = new System.Drawing.Size(171, 35);
            this.lblCondition.TabIndex = 3;
            this.lblCondition.Text = "Parçalı bulutlu";
            // 
            // lblWeatherIcon
            // 
            this.lblWeatherIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblWeatherIcon.Font = new System.Drawing.Font("Segoe UI Emoji", 56F);
            this.lblWeatherIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(56)))), ((int)(((byte)(85)))));
            this.lblWeatherIcon.Location = new System.Drawing.Point(622, 50);
            this.lblWeatherIcon.Name = "lblWeatherIcon";
            this.lblWeatherIcon.Size = new System.Drawing.Size(150, 110);
            this.lblWeatherIcon.TabIndex = 2;
            this.lblWeatherIcon.Text = "☁";
            this.lblWeatherIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTemperature
            // 
            this.lblTemperature.AutoSize = true;
            this.lblTemperature.BackColor = System.Drawing.Color.Transparent;
            this.lblTemperature.Font = new System.Drawing.Font("Segoe UI Light", 41F);
            this.lblTemperature.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(73)))));
            this.lblTemperature.Location = new System.Drawing.Point(25, 68);
            this.lblTemperature.Name = "lblTemperature";
            this.lblTemperature.Size = new System.Drawing.Size(182, 92);
            this.lblTemperature.TabIndex = 1;
            this.lblTemperature.Text = "24°C";
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.Transparent;
            this.pnlSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(33)))), ((int)(((byte)(56)))), ((int)(((byte)(90)))));
            this.pnlSearch.Controls.Add(this.lblSearchHint);
            this.pnlSearch.Controls.Add(this.lblSearchTitle);
            this.pnlSearch.Controls.Add(this.btnGrafikGoster);
            this.pnlSearch.Controls.Add(this.btnTema);
            this.pnlSearch.Controls.Add(this.btnGetir);
            this.pnlSearch.Controls.Add(this.txtSehir);
            this.pnlSearch.CornerRadius = 22;
            this.pnlSearch.Location = new System.Drawing.Point(28, 24);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.PanelColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSearch.Size = new System.Drawing.Size(828, 102);
            this.pnlSearch.TabIndex = 0;
            // 
            // lblSearchHint
            // 
            this.lblSearchHint.AutoSize = true;
            this.lblSearchHint.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchHint.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            this.lblSearchHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(105)))), ((int)(((byte)(118)))));
            this.lblSearchHint.Location = new System.Drawing.Point(24, 37);
            this.lblSearchHint.Name = "lblSearchHint";
            this.lblSearchHint.Size = new System.Drawing.Size(288, 20);
            this.lblSearchHint.TabIndex = 4;
            this.lblSearchHint.Text = "Güncel hava durumu ve beş günlük tahmin";
            // 
            // lblSearchTitle
            // 
            this.lblSearchTitle.AutoSize = true;
            this.lblSearchTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSearchTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.lblSearchTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(73)))));
            this.lblSearchTitle.Location = new System.Drawing.Point(22, 10);
            this.lblSearchTitle.Name = "lblSearchTitle";
            this.lblSearchTitle.Size = new System.Drawing.Size(100, 30);
            this.lblSearchTitle.TabIndex = 3;
            this.lblSearchTitle.Text = "Şehir ara";
            // 
            // btnGrafikGoster
            // 
            this.btnGrafikGoster.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(236)))), ((int)(((byte)(247)))));
            this.btnGrafikGoster.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGrafikGoster.FlatAppearance.BorderSize = 0;
            this.btnGrafikGoster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrafikGoster.Font = new System.Drawing.Font("Segoe UI Semibold", 9.1F, System.Drawing.FontStyle.Bold);
            this.btnGrafikGoster.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(73)))));
            this.btnGrafikGoster.Location = new System.Drawing.Point(448, 56);
            this.btnGrafikGoster.Name = "btnGrafikGoster";
            this.btnGrafikGoster.Size = new System.Drawing.Size(111, 34);
            this.btnGrafikGoster.TabIndex = 2;
            this.btnGrafikGoster.Text = "Grafik Göster";
            this.btnGrafikGoster.UseVisualStyleBackColor = false;
            this.btnGrafikGoster.Click += new System.EventHandler(this.BtnGrafikGoster_Click);
            // 
            // btnTema
            // 
            this.btnTema.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(244)))), ((int)(((byte)(250)))));
            this.btnTema.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTema.FlatAppearance.BorderSize = 0;
            this.btnTema.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTema.Font = new System.Drawing.Font("Segoe UI Semibold", 9.4F, System.Drawing.FontStyle.Bold);
            this.btnTema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(43)))), ((int)(((byte)(73)))));
            this.btnTema.Location = new System.Drawing.Point(575, 56);
            this.btnTema.Name = "btnTema";
            this.btnTema.Size = new System.Drawing.Size(112, 34);
            this.btnTema.TabIndex = 3;
            this.btnTema.Text = "Koyu Tema";
            this.btnTema.UseVisualStyleBackColor = false;
            this.btnTema.Click += new System.EventHandler(this.BtnTema_Click);
            // 
            // btnGetir
            // 
            this.btnGetir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(37)))), ((int)(((byte)(63)))));
            this.btnGetir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGetir.FlatAppearance.BorderSize = 0;
            this.btnGetir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetir.Font = new System.Drawing.Font("Segoe UI Semibold", 9.8F, System.Drawing.FontStyle.Bold);
            this.btnGetir.ForeColor = System.Drawing.Color.White;
            this.btnGetir.Location = new System.Drawing.Point(701, 56);
            this.btnGetir.Name = "btnGetir";
            this.btnGetir.Size = new System.Drawing.Size(103, 34);
            this.btnGetir.TabIndex = 4;
            this.btnGetir.Text = "Sorgula";
            this.btnGetir.UseVisualStyleBackColor = false;
            this.btnGetir.Click += new System.EventHandler(this.BtnGetir_Click);
            // 
            // txtSehir
            // 
            this.txtSehir.BackColor = System.Drawing.Color.White;
            this.txtSehir.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSehir.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSehir.Location = new System.Drawing.Point(24, 58);
            this.txtSehir.Name = "txtSehir";
            this.txtSehir.Size = new System.Drawing.Size(408, 32);
            this.txtSehir.TabIndex = 1;
            this.txtSehir.Enter += new System.EventHandler(this.TxtSehir_Enter);
            this.txtSehir.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtSehir_KeyDown);
            this.txtSehir.Leave += new System.EventHandler(this.TxtSehir_Leave);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(121)))), ((int)(((byte)(155)))));
            this.ClientSize = new System.Drawing.Size(882, 712);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.flowForecast);
            this.Controls.Add(this.lblForecastTitle);
            this.Controls.Add(this.pnlFeelsLike);
            this.Controls.Add(this.pnlWind);
            this.Controls.Add(this.pnlHumidity);
            this.Controls.Add(this.lblHighlightsTitle);
            this.Controls.Add(this.pnlMainCard);
            this.Controls.Add(this.pnlSearch);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(900, 759);
            this.MinimumSize = new System.Drawing.Size(900, 759);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SkySharp";
            this.TransparencyKey = System.Drawing.Color.Lime;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlFeelsLike.ResumeLayout(false);
            this.pnlFeelsLike.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFeelsLikeIcon)).EndInit();
            this.pnlWind.ResumeLayout(false);
            this.pnlWind.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picWindIcon)).EndInit();
            this.pnlHumidity.ResumeLayout(false);
            this.pnlHumidity.PerformLayout();
            this.pnlMainCard.ResumeLayout(false);
            this.pnlMainCard.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private XHavaDurumu.TransparanPanel pnlSearch;
        private System.Windows.Forms.Label lblSearchHint;
        private System.Windows.Forms.Label lblSearchTitle;
        private System.Windows.Forms.Button btnGrafikGoster;
        private System.Windows.Forms.Button btnTema;
        private System.Windows.Forms.Button btnGetir;
        private System.Windows.Forms.TextBox txtSehir;
        private XHavaDurumu.TransparanPanel pnlMainCard;
        private System.Windows.Forms.Label lblTodayBadge;
        private System.Windows.Forms.Label lblUpdatedAt;
        private System.Windows.Forms.Label lblCondition;
        private System.Windows.Forms.Label lblWeatherIcon;
        private System.Windows.Forms.Label lblTemperature;
        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.Label lblHighlightsTitle;
        private XHavaDurumu.TransparanPanel pnlHumidity;
        private System.Windows.Forms.Label lblHumidityIcon;
        private System.Windows.Forms.Label lblHumidityValue;
        private System.Windows.Forms.Label lblHumidityTitle;
        private XHavaDurumu.TransparanPanel pnlWind;
        private System.Windows.Forms.PictureBox picWindIcon;
        private System.Windows.Forms.Label lblWindValue;
        private System.Windows.Forms.Label lblWindTitle;
        private XHavaDurumu.TransparanPanel pnlFeelsLike;
        private System.Windows.Forms.PictureBox picFeelsLikeIcon;
        private System.Windows.Forms.Label lblFeelsLikeValue;
        private System.Windows.Forms.Label lblFeelsLikeTitle;
        private System.Windows.Forms.Label lblForecastTitle;
        private System.Windows.Forms.FlowLayoutPanel flowForecast;
        private System.Windows.Forms.Label lblStatus;
    }
}
