using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Management;
using System.Windows.Forms;
using System.Runtime.InteropServices;

[assembly: System.Reflection.AssemblyTitle("Asus Battery Widget")]
[assembly: System.Reflection.AssemblyProduct("Asus Battery Widget")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]

namespace AsusBatteryWidget
{
    static class Program
    {
        private static System.Threading.Mutex mutex = new System.Threading.Mutex(false, "AsusBatteryWidget_SingleInstance");

        [STAThread]
        static void Main(string[] args)
        {
            if (!mutex.WaitOne(TimeSpan.FromSeconds(1), false))
            {
                return; // Already running
            }

            try
            {
                bool isStartup = false;
                foreach (string arg in args)
                {
                    if (arg.ToLower() == "/startup") isStartup = true;
                }

                if (isStartup)
                {
                    // Delay to wait for Windows Shell/Tray to be ready
                    System.Threading.Thread.Sleep(10000);
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new WidgetContext());
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(AppDomain.CurrentDomain.BaseDirectory + "log.txt", 
                    DateTime.Now.ToString() + " CRITICAL ERROR: " + ex.ToString() + "\n");
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
    }

    class WidgetContext : ApplicationContext
    {
        private NotifyIcon trayIcon;
        private ContextMenu trayMenu;
        private Form widgetForm;
        
        private const uint AsusBatteryDeviceId = 0x00120057;

        private ModernToggleItem toggleCare;
        private ModernToggleItem toggleFull;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        public WidgetContext()
        {
            Log("App starting...");
            try
            {
                trayMenu = new ContextMenu();
                trayMenu.MenuItems.Add("Show Widget", OnShowWidget);
                trayMenu.MenuItems.Add("-");
                trayMenu.MenuItems.Add("Exit", OnExit);

                trayIcon = new NotifyIcon();
                trayIcon.Text = "ASUS Battery Widget";
                trayIcon.ContextMenu = trayMenu;
                trayIcon.Visible = true;
                trayIcon.MouseClick += TrayIcon_MouseClick;

                Log("Tray icon initialized. Fetching battery limit...");
                UpdateIcon(GetBatteryLimit());
                CreateWidgetForm();
                Log("Initialization complete.");
            }
            catch (Exception ex)
            {
                Log("ERROR in WidgetContext: " + ex.ToString());
            }
        }

        private void Log(string msg)
        {
            try { System.IO.File.AppendAllText(AppDomain.CurrentDomain.BaseDirectory + "log.txt", DateTime.Now.ToString() + " " + msg + "\n"); } catch { }
        }

        private void TrayIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) ToggleWidgetForm();
        }

        private void OnShowWidget(object sender, EventArgs e)
        {
            ToggleWidgetForm();
        }

        private void ToggleWidgetForm()
        {
            if (widgetForm.Visible)
            {
                widgetForm.Hide();
            }
            else
            {
                UpdateWidgetUI();
                var screenBounds = Screen.PrimaryScreen.WorkingArea;
                widgetForm.Location = new Point(screenBounds.Right - widgetForm.Width - 20, screenBounds.Bottom - widgetForm.Height - 20);
                widgetForm.Show();
                widgetForm.Activate();
            }
        }

        private void CreateWidgetForm()
        {
            widgetForm = new Form();
            widgetForm.FormBorderStyle = FormBorderStyle.None;
            widgetForm.StartPosition = FormStartPosition.Manual;
            widgetForm.Size = new Size(380, 260);
            widgetForm.BackColor = Color.FromArgb(32, 32, 32);
            widgetForm.ForeColor = Color.White;
            widgetForm.ShowInTaskbar = false;
            widgetForm.TopMost = true;

            // Apply rounded corners to the form
            widgetForm.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, widgetForm.Width, widgetForm.Height, 20, 20));

            // Title
            Label lblTitle = new Label();
            lblTitle.Text = "Battery Protection";
            lblTitle.Font = new Font("Segoe UI Semibold", 14, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.AutoSize = true;
            widgetForm.Controls.Add(lblTitle);

            // Close button
            Label lblClose = new Label();
            lblClose.Text = "✕";
            lblClose.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblClose.Location = new Point(340, 20);
            lblClose.Size = new Size(24, 24);
            lblClose.Cursor = Cursors.Hand;
            lblClose.Click += (s, e) => widgetForm.Hide();
            lblClose.MouseEnter += (s, e) => lblClose.ForeColor = Color.IndianRed;
            lblClose.MouseLeave += (s, e) => lblClose.ForeColor = Color.White;
            widgetForm.Controls.Add(lblClose);

            // Toggles
            toggleCare = new ModernToggleItem("Battery Care Mode", "Limits charging to 80% to improve battery lifespan.");
            toggleCare.Location = new Point(20, 60);
            toggleCare.Size = new Size(340, 80);
            toggleCare.Toggled += (s, e) => {
                SetBatteryLimit(80);
                UpdateWidgetUI();
            };
            widgetForm.Controls.Add(toggleCare);

            toggleFull = new ModernToggleItem("Instant Full-Charge Mode", "Charges the battery to 100%. Care Mode re-enables after 24h.");
            toggleFull.Location = new Point(20, 150);
            toggleFull.Size = new Size(340, 80);
            toggleFull.Toggled += (s, e) => {
                SetBatteryLimit(100);
                UpdateWidgetUI();
            };
            widgetForm.Controls.Add(toggleFull);
            
            widgetForm.Deactivate += (s, e) => widgetForm.Hide();
        }

        private void UpdateWidgetUI()
        {
            int limit = GetBatteryLimit();
            
            if (limit == 80 || limit == 60)
            {
                toggleCare.Checked = true;
                toggleFull.Checked = false;
            }
            else
            {
                toggleCare.Checked = false;
                toggleFull.Checked = true;
            }

            UpdateIcon(limit);
        }

        private void UpdateIcon(int limit)
        {
            Bitmap bmp = new Bitmap(16, 16);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                g.DrawRectangle(Pens.White, 2, 4, 10, 8);
                g.FillRectangle(Brushes.White, 12, 6, 2, 4);

                Brush fillBrush = limit == 100 ? Brushes.LimeGreen : Brushes.Orange;
                int fillWidth = limit == 100 ? 8 : 6;
                g.FillRectangle(fillBrush, 3, 5, fillWidth, 6);
            }
            
            IntPtr hIcon = bmp.GetHicon();
            Icon icon = Icon.FromHandle(hIcon);
            trayIcon.Icon = icon;
            trayIcon.Text = string.Format("ASUS Battery Limit: {0}%", limit);
        }

        private int GetBatteryLimit()
        {
            try
            {
                ManagementClass mc = new ManagementClass("root\\WMI", "AsusAtkWmi_WMNB", null);
                foreach (ManagementObject mo in mc.GetInstances())
                {
                    ManagementBaseObject inParams = mo.GetMethodParameters("DSTS");
                    inParams["Device_ID"] = AsusBatteryDeviceId;
                    ManagementBaseObject outParams = mo.InvokeMethod("DSTS", inParams, null);
                    if (outParams != null)
                    {
                        uint status = (uint)outParams["device_status"];
                        return (int)(status & 0xFFFF);
                    }
                }
            }
            catch { }
            return 100;
        }

        private void SetBatteryLimit(int limit)
        {
            try
            {
                ManagementClass mc = new ManagementClass("root\\WMI", "AsusAtkWmi_WMNB", null);
                foreach (ManagementObject mo in mc.GetInstances())
                {
                    ManagementBaseObject inParams = mo.GetMethodParameters("DEVS");
                    inParams["Device_ID"] = AsusBatteryDeviceId;
                    inParams["Control_status"] = limit;
                    mo.InvokeMethod("DEVS", inParams, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to set battery limit. Please make sure the app is running as Administrator.\n\nError: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnExit(object sender, EventArgs e)
        {
            trayIcon.Visible = false;
            Application.Exit();
        }
    }

    class ModernToggleItem : UserControl
    {
        private bool _checked;
        public bool Checked 
        { 
            get { return _checked; } 
            set { _checked = value; Invalidate(); } 
        }

        public string Title { get; set; }
        public string Description { get; set; }

        public event EventHandler Toggled;

        public ModernToggleItem(string title, string desc)
        {
            Title = title;
            Description = desc;
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            BackColor = Color.Transparent;
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            if (Toggled != null) Toggled(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            using (SolidBrush bg = new SolidBrush(Color.FromArgb(40, 40, 40)))
                g.FillPath(bg, GetRoundedRect(ClientRectangle, 10));

            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                g.DrawString(Title, new Font("Segoe UI Semibold", 11, FontStyle.Bold), textBrush, 15, 12);
            }
            using (SolidBrush descBrush = new SolidBrush(Color.FromArgb(200, 200, 200)))
            {
                g.DrawString(Description, new Font("Segoe UI", 9), descBrush, new RectangleF(15, 38, 250, 40));
            }

            int switchW = 44;
            int switchH = 22;
            int switchX = Width - switchW - 15;
            int switchY = (Height - switchH) / 2;

            GraphicsPath switchPath = GetRoundedRect(new Rectangle(switchX, switchY, switchW, switchH), switchH / 2);
            
            if (Checked)
            {
                using (SolidBrush onBrush = new SolidBrush(Color.FromArgb(0, 120, 215)))
                    g.FillPath(onBrush, switchPath);
                
                g.FillEllipse(Brushes.White, switchX + switchW - switchH + 2, switchY + 2, switchH - 4, switchH - 4);
            }
            else
            {
                using (SolidBrush offBrush = new SolidBrush(Color.FromArgb(80, 80, 80)))
                    g.FillPath(offBrush, switchPath);
                using (Pen borderPen = new Pen(Color.FromArgb(120, 120, 120), 1))
                    g.DrawPath(borderPen, switchPath);
                
                g.FillEllipse(Brushes.White, switchX + 2, switchY + 2, switchH - 4, switchH - 4);
            }
        }

        private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
