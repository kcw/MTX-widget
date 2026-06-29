using System;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GetMX
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);            
            Application.Run(new Form1());   // 啟動 Form1
        }
    }

    public partial class Form1 : Form
    {
        private NotifyIcon trayIcon;
        private Timer updateTimer;
        private const string Url = "https://histock.tw/index-tw/FIMTX";
        private static readonly HttpClient httpClient = new HttpClient();

        public Form1()
        {
            trayIcon = new NotifyIcon();
            trayIcon.Visible = true;
            trayIcon.Text = "資料載入中";
            
            // 強制直接去抓執行檔本體的 Icon 資源，繞過快取問題！
            try
            {
                string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                trayIcon.Icon = System.Drawing.Icon.ExtractAssociatedIcon(exePath);
            }
            catch
            {
                trayIcon.Icon = System.Drawing.SystemIcons.Application;
            }

            ContextMenuStrip contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("結束程式", null, (s, e) => ExitApp());
            trayIcon.ContextMenuStrip = contextMenu;

            updateTimer = new Timer();
            updateTimer.Interval = 60000;  // 每1分鐘更新
            updateTimer.Tick += async (s, e) => await UpdateMtxPriceAsync();
            updateTimer.Start();

            Task.Run(async () => await UpdateMtxPriceAsync());
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            this.Visible = false;
            this.ShowInTaskbar = false;
            this.WindowState = FormWindowState.Minimized;
        }

        private async Task UpdateMtxPriceAsync()
        {
            try
            {
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

                byte[] responseBytes = await httpClient.GetByteArrayAsync(Url);
                string html = Encoding.UTF8.GetString(responseBytes);

                string price = GetTextByIdFromHtml(html, "Price1_lbTPrice");
                string change = GetTextByIdFromHtml(html, "Price1_lbTChange");
                string percent = GetTextByIdFromHtml(html, "Price1_lbTPercent");

                if (!string.IsNullOrEmpty(price))
                {
                    trayIcon.Text = string.Format("({0:HH:mm}) {1} | {2} | {3}", DateTime.Now, price, change, percent);
                    //trayIcon.Text = string.Format("{0} | {1} | {2}", price, change, percent);
                }
                else
                {
                    trayIcon.Text = "數據解析失敗";
                }
            }
            catch (Exception ex)
            {
                trayIcon.Text = "連線失敗: " + ex.Message;
            }
        }

        private string GetTextByIdFromHtml(string html, string id)
        {
            try
            {
                string pattern = "<span[^>]*id=[\"']" + id + "[\"'][^>]*>([\\s\\S]*?)<\\/span>";
                Match match = Regex.Match(html, pattern, RegexOptions.IgnoreCase);
                
                if (match.Success)
                {
                    string result = match.Groups[1].Value;
                    result = Regex.Replace(result, "<[^>]*>", "").Trim();
                    return result;
                }
            }
            catch { }
            return "";
        }

        private void ExitApp()
        {
            updateTimer.Stop();
            trayIcon.Visible = false;
            trayIcon.Dispose();
            Application.Exit();
        }
    }
}