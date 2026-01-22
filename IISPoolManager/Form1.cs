using Microsoft.Web.Administration;
using System;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Timers;
using System.Windows.Forms;

namespace IISPoolManager
{
    public partial class Form1 : Form
    {
        private System.Timers.Timer timer;
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private ServiceController iisService;

        public Form1()
        {
            InitializeComponent();
            InitializeTrayIcon();
            InitializeTimer();
            CheckIISService();

            this.WindowState = FormWindowState.Minimized;
            this.ShowInTaskbar = false;
            trayIcon.Visible = true;
        }

        private void InitializeTrayIcon()
        {
            // Tạo menu cho tray icon
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("Hiện cửa sổ", null, OnShowWindow);
            trayMenu.Items.Add("Kiểm tra ngay", null, OnCheckNow);
            trayMenu.Items.Add("Dừng kiểm tra", null, OnStopMonitoring);
            trayMenu.Items.Add("Bắt đầu kiểm tra", null, OnStartMonitoring);
            trayMenu.Items.Add("-");
            trayMenu.Items.Add("Thoát", null, OnExit);

            // Tạo tray icon
            trayIcon = new NotifyIcon()
            {
                Icon = System.Drawing.SystemIcons.Application,
                ContextMenuStrip = trayMenu,
                Text = "IIS Pool Monitor - Đang chạy",
                Visible = false // Ẩn mặc định, chỉ hiển thị khi minimize
            };

            trayIcon.DoubleClick += OnShowWindow;
        }

        private void InitializeTimer()
        {
            timer = new System.Timers.Timer(60000); // 60 seconds = 1 minute
            timer.Elapsed += TimerElapsed;
            timer.AutoReset = true;
            timer.Enabled = true;

            // Run the first check after the form is loaded
            this.Load += (s, e) => TimerElapsed(null, null);
        }

        private void CheckIISService()
        {
            try
            {
                iisService = new ServiceController("W3SVC");
                lblServiceStatus.Text = "Trạng thái IIS: " + iisService.Status.ToString();
            }
            catch (Exception ex)
            {
                lblServiceStatus.Text = "Không thể truy cập dịch vụ IIS: " + ex.Message;
            }
        }

        private void TimerElapsed(object sender, ElapsedEventArgs e)
        {
            // Chạy trên UI thread
            this.Invoke(new Action(() =>
            {
                CheckAndStartStoppedPools();
            }));
        }

        private void CheckAndStartStoppedPools()
        {
            SafeInvoke(() =>
            {
                lblLastCheck.Text = "Lần kiểm tra cuối: " + DateTime.Now.ToString("HH:mm:ss") + "\n";
            });

            try
            {
                using (ServerManager serverManager = new ServerManager())
                {
                    var stoppedPools = serverManager.ApplicationPools
                        .Where(p => p.State == ObjectState.Stopped)
                        .ToList();

                    if (stoppedPools.Count == 0)
                    {
                        lblLastCheck.Text += "Không có pool nào bị dừng";
                        return;
                    }

                    foreach (var pool in stoppedPools)
                    {
                        try
                        {
                            pool.Start();

                            Log("Đã khởi động pool: " + pool.Name);

                            SafeInvoke(() =>
                            {
                                trayIcon.Text = "Đã khởi động pool: " + pool.Name;
                            });
                        }
                        catch (Exception ex)
                        {
                            Log("Lỗi start pool " + pool.Name + ": " + ex.Message);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                lblLastCheck.Text += "Lỗi IIS: " + ex.Message;
            }
        }

        private void SafeInvoke(Action action)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;

            if (this.InvokeRequired)
                this.BeginInvoke(action);
            else
                action();
        }

        // Xử lý sự kiện menu
        private void OnShowWindow(object sender, EventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
            trayIcon.Visible = false; // Ẩn tray icon khi hiện cửa sổ
        }

        private void OnCheckNow(object sender, EventArgs e)
        {
            CheckAndStartStoppedPools();
        }

        private void OnStopMonitoring(object sender, EventArgs e)
        {
            timer.Stop();
            trayIcon.Text = "IIS Pool Monitor - Đã dừng";
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] Đã dừng giám sát\n");
        }

        private void OnStartMonitoring(object sender, EventArgs e)
        {
            timer.Start();
            trayIcon.Text = "IIS Pool Monitor - Đang chạy";
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] Đã bắt đầu giám sát\n");
        }

        private void OnExit(object sender, EventArgs e)
        {
            timer.Stop();
            trayIcon.Visible = false;
            System.Windows.Forms.Application.Exit();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // Chỉ ẩn vào tray khi minimize
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.ShowInTaskbar = false;
                trayIcon.Visible = true;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // Hiển thị hộp thoại xác nhận khi đóng từ cửa sổ chính
                var result = MessageBox.Show(
                    "Bạn có muốn chạy ứng dụng ở chế độ nền?\n\nChọn 'Có' để ẩn vào khay hệ thống.\nChọn 'Không' để thoát hoàn toàn.",
                    "Xác nhận",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    e.Cancel = true;
                    this.WindowState = FormWindowState.Minimized;
                }
                else if (result == DialogResult.No)
                {
                    // Thoát ứng dụng
                    trayIcon.Visible = false;
                    System.Windows.Forms.Application.Exit();
                }
                else
                {
                    e.Cancel = true; // Hủy đóng form
                }
            }
            base.OnFormClosing(e);
        }

        private void btnCheckNow_Click(object sender, EventArgs e)
        {
            CheckAndStartStoppedPools();
        }

        private void btnStartMonitoring_Click(object sender, EventArgs e)
        {
            timer.Start();
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] Đã bắt đầu giám sát\n");
        }

        private void btnStopMonitoring_Click(object sender, EventArgs e)
        {
            timer.Stop();
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] Đã dừng giám sát\n");
        }
        private void Log(string message)
        {
            SafeInvoke(() =>
            {
                txtLog.AppendText(
                    "[" + DateTime.Now.ToString("HH:mm:ss") + "] " +
                    message + Environment.NewLine
                );
            });
        }

    }
}