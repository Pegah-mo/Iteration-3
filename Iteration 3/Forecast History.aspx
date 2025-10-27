<%@ Page Language="C#" AutoEventWireup="true" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <title>Weather & Wind Forecast - Forecast</title>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }

        body {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
            background: linear-gradient(135deg, #7b91a8 0%, #8fa3b8 100%);
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
        }

        .weather-container {
            background: rgba(68, 97, 125, 0.7);
            backdrop-filter: blur(20px);
            border-radius: 24px;
            padding: 32px;
            max-width: 950px;
            width: 100%;
            color: white;
            box-shadow: 0 20px 40px rgba(0, 0, 0, 0.2);
            display: flex;
            gap: 32px;
        }

        .left-panel {
            flex: 0 0 280px;
            display: flex;
            flex-direction: column;
        }

        .title { font-size: 24px; font-weight: 600; margin-bottom: 32px; }

        .weather-icon-main img {
            width: 140px; height: 140px;
            display: block; margin: 0 auto 32px;
        }

        .date-info { margin-bottom: 8px; }
        .date { font-size: 13px; opacity: 0.9; margin-bottom: 4px; }
        .day { font-size: 26px; font-weight: 600; margin-bottom: 8px; }
        .temperature { font-size: 56px; font-weight: 300; margin-bottom: 4px; }
        .condition { font-size: 15px; opacity: 0.9; margin-bottom: 24px; }

        .location-card {
            background: rgba(255, 255, 255, 0.15);
            border-radius: 16px;
            padding: 16px;
            margin-top: auto;
        }

        .location-img {
            width: 100%; height: 120px;
            border-radius: 12px; object-fit: cover; margin-bottom: 12px;
        }

        .location-name { font-size: 28px; font-weight: 600; text-align: center; }

        .right-panel { flex: 1; display: flex; flex-direction: column; }

        .top-bar {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 24px;
        }

        .time { font-size: 14px; opacity: 0.9; }
        .nav-tabs { display: flex; gap: 24px; }
        .tab { font-size: 15px; padding: 6px 0; cursor: pointer; opacity: 0.6; border-bottom: 2px solid transparent; }
        .tab.active { opacity: 1; border-bottom: 2px solid white; }

        .search-container { position: relative; margin-bottom: 24px; }
        .search-input {
            background: rgba(255, 255, 255, 0.15);
            border: none;
            border-radius: 24px;
            padding: 10px 40px 10px 18px;
            color: white;
            font-size: 13px;
            width: 100%;
            outline: none;
        }
        .search-input::placeholder { color: rgba(255, 255, 255, 0.5); }

        .search-icon {
            position: absolute;
            right: 16px;
            top: 50%;
            transform: translateY(-50%);
            opacity: 0.5;
            font-size: 14px;
        }

        .weekly-forecast {
            display: flex;
            gap: 10px;
            margin-bottom: 28px;
            flex-wrap: wrap;
        }

        .day-card {
            background: rgba(80, 105, 130, 0.7);
            border-radius: 16px;
            padding: 18px 14px;
            text-align: center;
            flex: 1;
        }

        .day-name { font-size: 15px; font-weight: 600; margin-bottom: 14px; }
        .weather-icon img { width: 56px; height: 56px; margin-bottom: 14px; }
        .day-temp { font-size: 15px; font-weight: 500; opacity: 0.9; }

        .search-history { margin-top: 20px; }
        .search-history-title { font-size: 16px; font-weight: 600; margin-bottom: 16px; }
        .history-tags { display: flex; flex-wrap: wrap; gap: 10px; }

        .history-tag {
            background: rgba(80, 105, 130, 0.7);
            border: none;
            border-radius: 20px;
            padding: 10px 16px;
            color: white;
            font-size: 14px;
            cursor: pointer;
            display: flex;
            align-items: center;
            gap: 10px;
        }

        .history-tag:hover { background: rgba(80, 105, 130, 0.9); transform: translateY(-2px); }

        .close-icon { font-size: 16px; opacity: 0.7; line-height: 1; }
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <div class="weather-container">
            <!-- Left Panel -->
            <div class="left-panel">
                <h1 class="title">Weather & Wind<br>Forecast</h1>

                <div class="weather-icon-main">
                    <img src="icons/cloudy.png" alt="Cloudy">
                </div>

                <div class="date-info">
                    <div class="date"><%= DateTime.Now.ToString("dd.MM.yyyy") %></div>
                    <div class="day"><%= DateTime.Now.ToString("dddd") %></div>
                </div>

                <div class="temperature"><%= temperature %>°C</div>
                <div class="condition">Mostly Cloudy</div>

                <div class="location-card">
                    <img src="icons/Lahti.jpg" alt="Lahti view" class="location-img">
                    <div class="location-name"><%= city %></div>
                </div>
            </div>

            <!-- Right Panel -->
            <div class="right-panel">
                <div class="top-bar">
                    <div class="nav-tabs">
                        <div class="tab">Today</div>
                        <div class="tab active">Week</div>
                    </div>
                    <div class="time"><%= DateTime.Now.ToString("HH:mm") %></div>
                </div>

                <div class="search-container">
                    <asp:TextBox ID="txtCity" runat="server" CssClass="search-input" placeholder="search city..."></asp:TextBox>
                    <asp:Button ID="btnSearch" runat="server" Text="🔍" CssClass="search-icon" OnClick="btnSearch_Click" />
                </div>

                <!-- Weekly Forecast -->
                <div class="weekly-forecast">
                    <% for (int i = 0; i < 5; i++) { %>
                        <div class="day-card">
                            <div class="day-name"><%= days[i] %></div>
                            <div class="weather-icon">
                                <img src="icons/sunny.png" alt="Sunny">
                            </div>
                            <div class="day-temp"><%= temps[i] %>°C</div>
                        </div>
                    <% } %>
                </div>

                <!-- Search History -->
                <div class="search-history">
                    <h3 class="search-history-title">Search History</h3>
                    <div class="history-tags">
                        <% foreach (string c in historyList) { %>
                            <button type="button" class="history-tag"><%= c %><span class="close-icon">×</span></button>
                        <% } %>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script runat="server">
        protected string city;
        protected int temperature;
        protected string[] days = new string[5];
        protected int[] temps = new int[5];
        protected List<string> historyList = new List<string>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                city = "Lahti";
                GenerateWeatherData();
            }
            else
            {
                historyList = (List<string>)Session["history"] ?? new List<string>();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            city = txtCity.Text;
            if (string.IsNullOrEmpty(city)) city = "Unknown City";
            GenerateWeatherData();

          
            historyList = (List<string>)Session["history"] ?? new List<string>();
            if (!historyList.Contains(city))
                historyList.Add(city);
            Session["history"] = historyList;
        }

        private void GenerateWeatherData()
        {
            Random rnd = new Random();
            temperature = rnd.Next(-5, 25);
            string[] weekDays = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            for (int i = 0; i < 5; i++)
            {
                days[i] = weekDays[((int)DateTime.Now.DayOfWeek + i) % 7];
                temps[i] = rnd.Next(-5, 25);
            }
        }
    </script>
</body>
</html>

