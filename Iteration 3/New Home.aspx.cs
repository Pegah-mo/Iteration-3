<%@ Page Language="C#" AutoEventWireup="true" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="UTF-8">
    <title>Weather & Wind Forecast</title>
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
            background: rgba(90, 115, 140, 0.4);
            backdrop-filter: blur(20px);
            border-radius: 24px;
            padding: 32px;
            max-width: 1100px;
            width: 100%;
            color: white;
            box-shadow: 0 20px 40px rgba(0, 0, 0, 0.2);
        }
        .main-content { display: grid; grid-template-columns: 340px 1fr; gap: 24px; }
        .left-panel { background: rgba(52,86,117,0.7); border-radius:20px; padding:32px; display:flex; flex-direction:column; }
        .right-panel { background: rgba(76,110,141,0.6); border-radius:20px; padding:32px; }
        .title { font-size:24px; font-weight:600; margin-bottom:32px; }
        .weather-icon-main img { width:140px; height:140px; margin:0 auto 24px; display:block; }
        .date-info { margin-bottom:16px; }
        .date { font-size:14px; opacity:0.9; }
        .day { font-size:28px; font-weight:600; margin-bottom:8px; }
        .temperature { font-size:64px; font-weight:300; margin-bottom:8px; }
        .condition { font-size:16px; opacity:0.9; margin-bottom:24px; }
        .location-card { background: rgba(255,255,255,0.15); border-radius:16px; padding:16px; margin-top:auto; }
        .location-img { width:100%; height:140px; border-radius:12px; object-fit:cover; margin-bottom:12px; }
        .location-name { font-size:28px; font-weight:600; text-align:center; }
        .search-container { position:relative; margin-bottom:24px; }
        .search-input {
            background: rgba(255,255,255,0.15); border:none; border-radius:24px;
            padding:12px 48px 12px 20px; color:white; font-size:14px; width:280px; outline:none;
        }
        .search-input::placeholder { color: rgba(255,255,255,0.6); }
        .search-icon { position:absolute; right:16px; top:50%; transform:translateY(-50%); opacity:0.6; }
        .highlights-title { font-size:18px; font-weight:600; margin-bottom:20px; }
        .highlights-grid { display:grid; grid-template-columns:repeat(2,1fr); gap:12px; }
        .highlight-card { background: rgba(72,98,124,0.6); border-radius:16px; padding:24px; text-align:center; }
        .highlight-value { font-size:36px; font-weight:600; margin-bottom:12px; }
        .highlight-label { font-size:14px; opacity:0.9; }

        /* calculation */
        .calc-section { margin-top:40px; padding:24px; border-top:2px solid rgba(255,255,255,0.3); text-align:center; }
        .calc-section input[type="submit"], .calc-section input[type="button"] {
            padding:8px 12px; border-radius:6px; border:none; margin-right:10px; font-size:15px;
        }
        .calc-section input[type="submit"] { background:white; color:#2f4f6f; font-weight:600; cursor:pointer; }
        .result-box { background: rgba(255,255,255,0.15); border-radius:10px; padding:15px; margin-top:20px; display:inline-block; }
    </style>
</head>

<body>
<form id="form1" runat="server">
    <div class="weather-container">
        <div class="main-content">
            <!-- left -->
            <div class="left-panel">
                <h1 class="title">Weather &amp; Wind<br/>Forecast</h1>
                <div class="weather-icon-main">
                    <img src="icons/cloudy.png" alt="Weather Icon" />
                </div>

                <div class="date-info">
                    <div class="date"><%= DateTime.Now.ToString("dd.MM.yyyy") %></div>
                    <div class="day"><%= DateTime.Now.ToString("dddd") %></div>
                </div>

                <div class="temperature"><%= temperature %>°C</div>
                <div class="condition">Mostly Cloudy</div>

                <div class="location-card">
                    <img src="icons/Lahti.jpg" alt="City view" class="location-img" />
                    <div class="location-name"><%= city %></div>
                </div>
            </div>

            <!-- right -->
            <div class="right-panel">
                <div class="search-container">
                    <asp:TextBox ID="txtCity" runat="server" CssClass="search-input" placeholder="search city..."></asp:TextBox>
                    <asp:Button ID="btnSearch" runat="server" Text="🔍" CssClass="search-icon" OnClick="btnSearch_Click" />
                </div>

                <h3 class="highlights-title">Today's Highlights</h3>
                <div class="highlights-grid">
                    <div class="highlight-card">
                        <div class="highlight-value"><%= humidity %>%</div>
                        <div class="highlight-label">Humidity</div>
                    </div>
                    <div class="highlight-card">
                        <div class="highlight-value"><%= airQuality %></div>
                        <div class="highlight-label">Air Quality</div>
                    </div>
                    <div class="highlight-card">
                        <div class="highlight-value"><%= feelsLike %>°C</div>
                        <div class="highlight-label">Feels Like</div>
                    </div>
                    <div class="highlight-card">
                        <div class="highlight-value"><%= windSpeed %> km/h</div>
                        <div class="highlight-label">Wind Speed</div>
                    </div>
                </div>

                <!-- Calculation area (uses current city + generated data) -->
                <div class="calc-section">
                    <h3>Calculation Section</h3>
                    <asp:Button ID="btnCalc" runat="server" Text="Calculate Not-So-Real-Feel" OnClick="btnCalc_Click" />
                    <asp:Panel ID="pnlCalcResult" runat="server" CssClass="result-box" Visible="false">
                        <asp:Literal ID="litCalcResult" runat="server" />
                    </asp:Panel>
                </div>
            </div>
        </div>
    </div>
</form>

<script runat="server">
    // fields available to markup
    protected string city;
    protected int temperature;
    protected int humidity;
    protected int airQuality;
    protected int feelsLike;
    protected int windSpeed;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            if (ViewState["temperature"] != null)
            {
                temperature = (int)ViewState["temperature"];
                humidity = (int)ViewState["humidity"];
                airQuality = (int)ViewState["airQuality"];
                feelsLike = (int)ViewState["feelsLike"];
                windSpeed = (int)ViewState["windSpeed"];
                city = ViewState["city"] as string ?? "Lahti";
            }
            else
            {
                GenerateData("Lahti");
            }
        }
        else
        {
            GenerateData("Lahti");
            txtCity.Text = "Lahti";
        }
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string newCity = txtCity.Text?.Trim();
        if (string.IsNullOrEmpty(newCity)) newCity = "Unknown City";
        GenerateData(newCity);
    }

    private void GenerateData(string forCity)
    {
        Random rnd = new Random();
        city = forCity;
        temperature = rnd.Next(-5, 25);
        humidity = rnd.Next(30, 90);
        airQuality = rnd.Next(50, 150);
        feelsLike = temperature - rnd.Next(1, 3);
        windSpeed = rnd.Next(5, 25);

        ViewState["city"] = city;
        ViewState["temperature"] = temperature;
        ViewState["humidity"] = humidity;
        ViewState["airQuality"] = airQuality;
        ViewState["feelsLike"] = feelsLike;
        ViewState["windSpeed"] = windSpeed;
    }

    protected void btnCalc_Click(object sender, EventArgs e)
    {
        if (ViewState["temperature"] != null)
        {
            temperature = (int)ViewState["temperature"];
            windSpeed = (int)ViewState["windSpeed"];
            city = ViewState["city"] as string ?? city;
        }

        double calcFeels = Math.Round(temperature - (windSpeed / 4.0), 1);

        litCalcResult.Text = $"In <b>{Server.HtmlEncode(city)}</b>, temperature: {temperature}°C, wind: {windSpeed} km/h — not so real feel: <b>{calcFeels}°C</b>";
        pnlCalcResult.Visible = true;
    }
</script>
</body>
</html>

