using ScottPlot;
using System.Diagnostics;
using System.Text.Json;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SwingS
{
    public partial class Form1 : Form
    {
        private ScottPlot.Plottables.VerticalLine? _cursorVLine;
        private ScottPlot.Plottables.HorizontalLine? _cursorPerHLine;
        private ScottPlot.Plottables.HorizontalLine? _cursorPbrHLine;
        private ScottPlot.Plottables.Marker? _cursorPerMarker;
        private ScottPlot.Plottables.Marker? _cursorPbrMarker;
        private ScottPlot.Plottables.Text? _cursorInfoText;
        private double? _currentEps;
        private double? _currentBps;

        private static readonly HttpClient client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public Form1()
        {
            InitializeComponent();
            datalog.Text = "";

            // マウス移動イベントは起動時に1回だけ登録する
            formsPlot1.MouseMove += FormsPlot1_MouseMove;
        }

        private void FormsPlot1_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_cursorVLine == null || _cursorInfoText == null) return;

            Pixel mousePixel = new(e.X, e.Y);
            Coordinates mouseCoord = formsPlot1.Plot.GetCoordinates(mousePixel);
            double price = mouseCoord.X;

            var limits = formsPlot1.Plot.Axes.GetLimits();
            if (price < limits.Left || price > limits.Right)
            {
                _cursorVLine.IsVisible = false;
                if (_cursorPerHLine != null) _cursorPerHLine.IsVisible = false;
                if (_cursorPbrHLine != null) _cursorPbrHLine.IsVisible = false;
                if (_cursorPerMarker != null) _cursorPerMarker.IsVisible = false;
                if (_cursorPbrMarker != null) _cursorPbrMarker.IsVisible = false;
                _cursorInfoText.IsVisible = false;
                formsPlot1.Refresh();
                return;
            }

            _cursorVLine.IsVisible = true;
            _cursorVLine.X = price;

            string info = $"株価: {price:N0}円";

            if (_currentEps.HasValue && _currentEps.Value > 0 && _cursorPerHLine != null && _cursorPerMarker != null)
            {
                double per = price / _currentEps.Value;
                _cursorPerHLine.IsVisible = true;
                _cursorPerHLine.Y = per;

                _cursorPerMarker.IsVisible = true;
                _cursorPerMarker.Location = new Coordinates(price, per);
                info += $"\nPER: {per:F2}倍";
            }
            else
            {
                if (_cursorPerHLine != null) _cursorPerHLine.IsVisible = false;
                if (_cursorPerMarker != null) _cursorPerMarker.IsVisible = false;
            }

            if (_currentBps.HasValue && _currentBps.Value > 0 && _cursorPbrHLine != null && _cursorPbrMarker != null)
            {
                double pbr = price / _currentBps.Value;
                _cursorPbrHLine.IsVisible = true;
                _cursorPbrHLine.Y = pbr;

                _cursorPbrMarker.IsVisible = true;
                _cursorPbrMarker.Location = new Coordinates(price, pbr);
                info += $"\nPBR: {pbr:F2}倍";
            }
            else
            {
                if (_cursorPbrHLine != null) _cursorPbrHLine.IsVisible = false;
                if (_cursorPbrMarker != null) _cursorPbrMarker.IsVisible = false;
            }

            _cursorInfoText.IsVisible = true;
            _cursorInfoText.Location = new Coordinates(price, mouseCoord.Y);
            _cursorInfoText.LabelText = info;

            formsPlot1.Refresh();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            double? trailingEps = null;
            double? bps = null;

            // ==========================================
            // 1. データ取得（API または 手動入力）
            // ==========================================
            if (!isenablemanual_cal.Checked)
            {
                // --- APIから取得する場合 ---
                if (string.IsNullOrWhiteSpace(stock_code.Text))
                {
                    MessageBox.Show("銘柄コードが空のまま続行することはできません", "ValueError", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(JQurl_key.Text) || JQurl_key.Text.Trim() == "Enter your API key here")
                {
                    MessageBox.Show("J-QuantsAPIキーの設定が必要です。", "キー設定エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string symbol = stock_code.Text.Trim().ToUpper();
                if (symbol.Length == 4)
                {
                    symbol += "0"; // 4桁なら末尾に0をつけて5桁にする
                }

                button1.Enabled = false;
                try
                {
                    string resultJson = await FetchJQuantuDataAsync(symbol);
                    var summaryResponce = JsonSerializer.Deserialize<JQantusSummaryResponse>(resultJson);

                    if (summaryResponce?.Data != null && summaryResponce.Data.Count > 0)
                    {
                        var sortedList = summaryResponce.Data
                            .OrderByDescending(x => x.DiscDate)
                            .ThenByDescending(x => x.DiscTime)
                            .ToList();

                        var latestEpsItem = sortedList.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.EPS));
                        var latestBpsItem = sortedList.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x.BPS));

                        double JQ_eps = 0;
                        double JQ_bps = 0;

                        if (latestEpsItem != null) double.TryParse(latestEpsItem.EPS, out JQ_eps);
                        if (latestBpsItem != null) double.TryParse(latestBpsItem.BPS, out JQ_bps);

                        datalog.Text = $"J-QuantsAPIより\n最新EPS：{JQ_eps}\n開示日：{latestEpsItem?.DiscDate}\n最新BPS：{JQ_bps}\n開示日：{latestBpsItem?.DiscDate}";

                        trailingEps = JQ_eps;
                        bps = JQ_bps;
                    }
                    else
                    {
                        MessageBox.Show($"銘柄「{symbol}」のデータが見つかりませんでした。", "取得エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                catch (HttpRequestException ex)
                {
                    MessageBox.Show($"通信エラーが発生しました。\n詳細：{ex.Message}", "ConnectionError", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                catch (TaskCanceledException)
                {
                    MessageBox.Show("タイムアウトが発生しました。", "TimeOut", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                catch (JsonException ex)
                {
                    MessageBox.Show($"データの解析に失敗しました。\n詳細：{ex.Message}", "TypeError", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"予期せぬエラーが発生しました。\n詳細：{ex.Message}", "UnknownError", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                finally
                {
                    button1.Enabled = true;
                }
            }
            else
            {

                if (string.IsNullOrWhiteSpace(eps_cal.Text) || string.IsNullOrWhiteSpace(bps_cal.Text))
                {
                    MessageBox.Show("手動入力が有効な場合、(EPS BPS)のいずれかが空のまま続行することはできません", "ValueError", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (double.TryParse(eps_cal.Text, out double result_eps) && double.TryParse(bps_cal.Text, out double result_bps))
                {
                    trailingEps = result_eps;
                    bps = result_bps;
                    datalog.Text = $"手動入力より\nEPS：{trailingEps}\nBPS：{bps}";
                }
                else
                {
                    MessageBox.Show("入力が有効な値ではありません。", "ValueError", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }


            bool hasValidEps = trailingEps.HasValue && trailingEps.Value > 0;
            bool hasValidBps = bps.HasValue && bps.Value > 0;

            if (!hasValidEps && !hasValidBps)
            {
                MessageBox.Show("EPS・BPSがともに0以下のため（赤字など）、グラフを描画できません。", "描画エラー", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            formsPlot1.Plot.Clear();
            double maxPrice = 5000;
            if (hasValidEps)
                maxPrice = trailingEps!.Value * 25;
            else if (hasValidBps)
                maxPrice = bps!.Value * 2.0;

            if (hasValidEps)
            {
                double epsVal = trailingEps!.Value;
                var perLine = formsPlot1.Plot.Add.Function(x => x / epsVal);
                perLine.LegendText = "実績PER (倍)";
                perLine.LineStyle.Color = ScottPlot.Colors.DodgerBlue;
                perLine.LineStyle.Width = 2;
                perLine.Axes.YAxis = formsPlot1.Plot.Axes.Left;
            }
            if (hasValidBps)
            {
                double bpsVal = bps!.Value;
                var pbrLine = formsPlot1.Plot.Add.Function(x => x / bpsVal);
                pbrLine.LegendText = "PBR(倍)";
                pbrLine.LineColor = ScottPlot.Colors.SeaGreen;
                pbrLine.LineStyle.Width = 2;
                pbrLine.Axes.YAxis = formsPlot1.Plot.Axes.Right;
            }

            var perBaseLine = formsPlot1.Plot.Add.HorizontalLine(15.0);
            perBaseLine.Axes.YAxis = formsPlot1.Plot.Axes.Left;
            perBaseLine.Color = ScottPlot.Colors.DodgerBlue.WithAlpha(0.6);
            perBaseLine.LineWidth = 1.5f;
            perBaseLine.LinePattern = ScottPlot.LinePattern.Dashed;

            var pbrBaseLine = formsPlot1.Plot.Add.HorizontalLine(1.0);
            pbrBaseLine.Axes.YAxis = formsPlot1.Plot.Axes.Right;
            pbrBaseLine.Color = ScottPlot.Colors.SeaGreen.WithAlpha(0.6);
            pbrBaseLine.LineWidth = 1.5f;
            pbrBaseLine.LinePattern = ScottPlot.LinePattern.Dashed;

            if (hasValidEps)
            {
                double epsVal = trailingEps!.Value;
                double targetPer = 15.0;
                double crossPricePer = epsVal * targetPer;

                var perMarker = formsPlot1.Plot.Add.Marker(crossPricePer, targetPer);
                perMarker.Axes.YAxis = formsPlot1.Plot.Axes.Left;
                perMarker.Color = ScottPlot.Colors.DodgerBlue;
                perMarker.Size = 10;

                var perText = formsPlot1.Plot.Add.Text($" {crossPricePer:N0}円", crossPricePer, targetPer);
                perText.Axes.YAxis = formsPlot1.Plot.Axes.Left;
                perText.LabelFontName = "Kiwi Maru";
                perText.LabelFontColor = ScottPlot.Colors.Red;
                perText.LabelFontSize = 13;
                perText.LabelBold = true;
                perText.LabelAlignment = ScottPlot.Alignment.LowerLeft;
                perText.LabelBackgroundColor = ScottPlot.Colors.White.WithAlpha(0.85);
                perText.LabelPadding = 4;
                perText.OffsetX = 6;
                perText.OffsetY = -6;
            }

            if (hasValidBps)
            {
                double bpsVal = bps!.Value;
                double targetPbr = 1.0;
                double crossPricePbr = bpsVal * targetPbr;

                var pbrMarker = formsPlot1.Plot.Add.Marker(crossPricePbr, targetPbr);
                pbrMarker.Axes.YAxis = formsPlot1.Plot.Axes.Right;
                pbrMarker.Color = ScottPlot.Colors.SeaGreen;
                pbrMarker.Size = 10;

                var pbrText = formsPlot1.Plot.Add.Text($" {crossPricePbr:N0}円", crossPricePbr, targetPbr);
                pbrText.Axes.YAxis = formsPlot1.Plot.Axes.Right;
                pbrText.LabelFontName = "Kiwi Maru";
                pbrText.LabelFontColor = ScottPlot.Colors.Red;
                pbrText.LabelFontSize = 13;
                pbrText.LabelBold = true;
                pbrText.LabelAlignment = ScottPlot.Alignment.LowerLeft;
                pbrText.LabelBackgroundColor = ScottPlot.Colors.White.WithAlpha(0.85);
                pbrText.LabelPadding = 4;
                pbrText.OffsetX = 6;
                pbrText.OffsetY = -6;
            }

            formsPlot1.Plot.XLabel("株価(円)");
            formsPlot1.Plot.Axes.Left.Label.Text = "実績PER (倍)";
            formsPlot1.Plot.Axes.Left.Label.ForeColor = ScottPlot.Colors.DodgerBlue;

            formsPlot1.Plot.Axes.Right.Label.Text = "PBR (倍)";
            formsPlot1.Plot.Axes.Right.Label.ForeColor = ScottPlot.Colors.SeaGreen;

            formsPlot1.Plot.Axes.SetLimitsX(0, maxPrice);
            formsPlot1.Plot.Axes.SetLimitsY(0, 30, formsPlot1.Plot.Axes.Left);
            formsPlot1.Plot.Axes.SetLimitsY(0, 3, formsPlot1.Plot.Axes.Right);

            _currentEps = trailingEps;
            _currentBps = bps;

            _cursorVLine = formsPlot1.Plot.Add.VerticalLine(0);
            _cursorVLine.IsVisible = false;
            _cursorVLine.Color = ScottPlot.Colors.Gray.WithAlpha(0.7);
            _cursorVLine.LinePattern = ScottPlot.LinePattern.Dotted;

            _cursorPerHLine = formsPlot1.Plot.Add.HorizontalLine(0);
            _cursorPerHLine.Axes.YAxis = formsPlot1.Plot.Axes.Left;
            _cursorPerHLine.IsVisible = false;
            _cursorPerHLine.Color = ScottPlot.Colors.DodgerBlue.WithAlpha(0.5);
            _cursorPerHLine.LinePattern = ScottPlot.LinePattern.Dotted;

            _cursorPerMarker = formsPlot1.Plot.Add.Marker(0, 0);
            _cursorPerMarker.Axes.YAxis = formsPlot1.Plot.Axes.Left;
            _cursorPerMarker.IsVisible = false;
            _cursorPerMarker.Color = ScottPlot.Colors.DodgerBlue;
            _cursorPerMarker.Shape = ScottPlot.MarkerShape.OpenCircle;
            _cursorPerMarker.Size = 10;

            _cursorPbrHLine = formsPlot1.Plot.Add.HorizontalLine(0);
            _cursorPbrHLine.Axes.YAxis = formsPlot1.Plot.Axes.Right;
            _cursorPbrHLine.IsVisible = false;
            _cursorPbrHLine.Color = ScottPlot.Colors.SeaGreen.WithAlpha(0.5);
            _cursorPbrHLine.LinePattern = ScottPlot.LinePattern.Dotted;

            _cursorPbrMarker = formsPlot1.Plot.Add.Marker(0, 0);
            _cursorPbrMarker.Axes.YAxis = formsPlot1.Plot.Axes.Right;
            _cursorPbrMarker.IsVisible = false;
            _cursorPbrMarker.Color = ScottPlot.Colors.SeaGreen;
            _cursorPbrMarker.Shape = ScottPlot.MarkerShape.OpenCircle;
            _cursorPbrMarker.Size = 10;

            _cursorInfoText = formsPlot1.Plot.Add.Text("", 0, 0);
            _cursorInfoText.Axes.YAxis = formsPlot1.Plot.Axes.Left;
            _cursorInfoText.IsVisible = false;
            _cursorInfoText.LabelFontName = "Kiwi Maru";
            _cursorInfoText.LabelFontSize = 12;
            _cursorInfoText.LabelBackgroundColor = ScottPlot.Colors.White.WithAlpha(0.9);
            _cursorInfoText.LabelBorderColor = ScottPlot.Colors.Gray;
            _cursorInfoText.LabelBorderWidth = 1;
            _cursorInfoText.LabelPadding = 5;
            _cursorInfoText.OffsetX = 10;
            _cursorInfoText.OffsetY = -10;

            formsPlot1.Plot.Font.Set("Kiwi Maru");
            formsPlot1.Plot.ShowLegend();
            formsPlot1.Refresh();
        }

        private async Task<string> FetchJQuantuDataAsync(string symbol)
        {
            string apiKey = JQurl_key.Text.Trim();
            string url = $"https://api.jquants.com/v2/fins/summary?code={symbol}";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("x-api-key", apiKey);

            using HttpResponseMessage response = await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                string errorBody = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"HTTPステータス {(int)response.StatusCode} ({response.StatusCode})\nサーバー応答: {errorBody}");
            }

            string jsonString = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(jsonString);

            return JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ShowJQantsDialog();
        }

        private void ShowJQantsDialog()
        {
            var openSiteButton = new TaskDialogCommandLinkButton("JQuants_Site");

            var page = new TaskDialogPage
            {
                Caption = "JQuantsAPI",
                Heading = "JQuantsAPIについて",
                Text = "JQuantsAPIキーを入力することで高精度なデータでも分析ができます。",
                Icon = TaskDialogIcon.Information,
                Buttons = { openSiteButton, TaskDialogButton.Close }
            };
            TaskDialogButton result = TaskDialog.ShowDialog(this, page);
            if (result == openSiteButton)
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://jpx-jquants.com/ja",
                    UseShellExecute = true
                });
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            JQurl_key.Text = Properties.Settings.Default.JQApiKey;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.JQApiKey = JQurl_key.Text;
            Properties.Settings.Default.Save();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }

    public class JQantusSummaryResponse
    {
        [JsonPropertyName("data")]
        public List<FinancialSummaryItem> Data { get; set; }
    }

    public class JQuantsDailyQuotesResponse
    {
        [JsonPropertyName("data")]
        public List<DailyQuoteItem> Data { get; set; }
    }

    public class DailyQuoteItem
    {
        [JsonPropertyName("Date")]
        public string Date { get; set; }

        [JsonPropertyName("C")]
        public double? Close { get; set; }
    }

    public class FinancialSummaryItem
    {
        [JsonPropertyName("EPS")]
        public string EPS { get; set; }

        [JsonPropertyName("FEPS")]
        public string FEPS { get; set; }

        [JsonPropertyName("BPS")]
        public string BPS { get; set; }

        [JsonPropertyName("DiscDate")]
        public string DiscDate { get; set; }

        [JsonPropertyName("DiscTime")]
        public string DiscTime { get; set; }
    }
}