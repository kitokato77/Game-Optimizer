using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;

namespace GameOptimizer
{
    public partial class MainForm : Form
    {
        // UI Components
        private ListBox lstGames;
        private Button btnAddRunning;
        private Button btnAddManual;
        private Button btnRemove;
        private CheckBox chkStartup;
        private Label lblStatus;
        private LinkLabel lblCopyright;
        private System.Windows.Forms.Timer monitorTimer;

        // Tray Components
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;

        // Memory State
        private bool wasGameRunning = false;

        // Data & Target Apps
        private List<string> myGames = new List<string>();
        private string saveFile = Path.Combine(Application.StartupPath, "games.txt");
        private const string AppName = "GameOptimizerHD";
        // list app
        private string[] backgroundApps = { 
            // browser
            "chrome", "msedge", "firefox", "opera", "brave", "vivaldi", "waterfox", "palemoon", "iexplore", "librewolf", "chromium", "zen",
            
            // game launchers & stores
            "steam", "epicgameslauncher", "battle.net", "eadesktop", "origin", "upc", "galaxyclient", "riotclientux", "xboxapp", "gog galaxy",
            
            // communication & collaboration
            "discord", "teams", "skype", "telegram", "whatsapp", "slack", "viber", "zoom", "webex", "ts3client",
            
            // media players
            "spotify", "itunes", "tidal", "obs32", "obs64", "xsplit", "vlc", "wmplayer", "musicbee",
            
            // peripheral software
            "lcore", "ghub", "rzsynapse", "icue", "cam_v4", "armourycrate", "lightkeeper", "icue", "logitechg hub",
            
            // cloud storage & sync
            "onedrive", "googledrivesync", "dropbox", "boxsync", "mega", "nextcloud",
            
            // productivity & development
            "devenv", "code", "githubdesktop", "notion", "obsidian", "evernote", "winword", "excel", "powerpnt", "docker",
            
            // misc & utilities
            "overwolf", "cortex"
        };

        public MainForm()
        {
            SetupUI();
            SetupTray();
            LoadGames();
            CheckStartupStatus();

            monitorTimer = new System.Windows.Forms.Timer();
            monitorTimer.Interval = 5000;
            monitorTimer.Tick += MonitorTimer_Tick;
            monitorTimer.Start();
        }

        protected override void SetVisibleCore(bool value)
        {
            if (Environment.GetCommandLineArgs().Contains("--startup") && !this.IsHandleCreated)
            {
                value = false;
                this.CreateHandle();
            }
            base.SetVisibleCore(value);
        }

        private void SetupUI()
        {
            this.Text = "GameOptimizer";
            this.Size = new Size(350, 450); 
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            btnAddRunning = new Button() { Left = 20, Top = 20, Text = "Add Running App", Width = 140, Height = 35 };
            btnAddRunning.Click += BtnAddRunning_Click;

            btnAddManual = new Button() { Left = 170, Top = 20, Text = "Browse (.exe)", Width = 140, Height = 35 };
            btnAddManual.Click += BtnAddManual_Click;

            lstGames = new ListBox() { Left = 20, Top = 70, Width = 290, Height = 180 };

            btnRemove = new Button() { Left = 20, Top = 260, Text = "Remove Selected", Width = 290, Height = 30 };
            btnRemove.Click += BtnRemove_Click;

            chkStartup = new CheckBox() { Left = 20, Top = 300, Width = 290, Text = "Run in background on Windows startup" };
            chkStartup.CheckedChanged += ChkStartup_CheckedChanged;

            lblStatus = new Label() { Left = 20, Top = 330, Width = 290, Text = "Status: Menunggu game...", ForeColor = Color.Blue };

            lblCopyright = new LinkLabel() { Left = 20, Top = 365, Width = 290, Text = "© 2026 kitokato77 - All Rights Reserved", TextAlign = ContentAlignment.MiddleCenter };
            lblCopyright.LinkColor = Color.Gray;
            lblCopyright.ActiveLinkColor = Color.Black;
            lblCopyright.LinkBehavior = LinkBehavior.HoverUnderline;
            lblCopyright.Links.Add(0, lblCopyright.Text.Length, "https://github.com/kitokato77");
            lblCopyright.LinkClicked += LblCopyright_LinkClicked;

            this.Controls.Add(btnAddRunning);
            this.Controls.Add(btnAddManual);
            this.Controls.Add(lstGames);
            this.Controls.Add(btnRemove);
            this.Controls.Add(chkStartup);
            this.Controls.Add(lblStatus);
            this.Controls.Add(lblCopyright);

            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            this.FormClosing += MainForm_FormClosing;
        }

        private void CheckStartupStatus()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", false))
                {
                    if (key != null)
                    {
                        var val = key.GetValue(AppName);
                        chkStartup.CheckedChanged -= ChkStartup_CheckedChanged;
                        chkStartup.Checked = (val != null);
                        chkStartup.CheckedChanged += ChkStartup_CheckedChanged;
                    }
                }
            }
            catch { }
        }

        private void ChkStartup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    if (chkStartup.Checked)
                    {
                        key.SetValue(AppName, $"\"{Application.ExecutablePath}\" --startup");
                    }
                    else
                    {
                        key.DeleteValue(AppName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengatur startup. Jalankan sebagai Administrator.\nError: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupTray()
        {
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("Show", null, (s, e) => ShowApp());
            trayMenu.Items.Add("Exit", null, (s, e) => ExitApp());

            trayIcon = new NotifyIcon();
            trayIcon.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); 
            trayIcon.Text = "GameOptimizer by kitokato77";
            trayIcon.Visible = true;
            trayIcon.ContextMenuStrip = trayMenu;
            trayIcon.DoubleClick += (s, e) => ShowApp();
        }

        private void LblCopyright_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start(new ProcessStartInfo(e.Link.LinkData.ToString()) { UseShellExecute = true });
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
        }

        private void ShowApp()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }

        private void ExitApp()
        {
            trayIcon.Visible = false;
            Environment.Exit(0);
        }

        private void BtnAddRunning_Click(object sender, EventArgs e)
        {
            Form procForm = new Form() { Text = "Select Running App", Size = new Size(300, 450), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedToolWindow };
            
            ListView lvProcs = new ListView() { 
                Dock = DockStyle.Fill, 
                View = View.Details, 
                FullRowSelect = true, 
                MultiSelect = false,
                HeaderStyle = ColumnHeaderStyle.None
            };
            lvProcs.Columns.Add("Name", 250);

            ImageList imgList = new ImageList();
            imgList.ImageSize = new Size(24, 24);
            lvProcs.SmallImageList = imgList;

            Button btnSelect = new Button() { Text = "Add Selected", Dock = DockStyle.Bottom, Height = 40 };

            var processes = Process.GetProcesses()
                                   .Where(p => !string.IsNullOrEmpty(p.MainWindowTitle))
                                   .OrderBy(p => p.ProcessName)
                                   .ToList();

            HashSet<string> addedNames = new HashSet<string>();

            foreach (var p in processes)
            {
                string procName = p.ProcessName.ToLower();
                if (addedNames.Contains(procName)) continue;

                try
                {
                    string path = p.MainModule?.FileName;
                    if (!string.IsNullOrEmpty(path))
                    {
                        Icon ico = Icon.ExtractAssociatedIcon(path);
                        if (ico != null)
                        {
                            imgList.Images.Add(procName, ico);
                        }
                    }
                }
                catch { }

                ListViewItem item = new ListViewItem(p.ProcessName);
                if (imgList.Images.ContainsKey(procName))
                {
                    item.ImageKey = procName;
                }
                lvProcs.Items.Add(item);
                addedNames.Add(procName);
            }

            btnSelect.Click += (s, ev) =>
            {
                if (lvProcs.SelectedItems.Count > 0)
                {
                    AddGameToList(lvProcs.SelectedItems[0].Text);
                    procForm.Close();
                }
            };

            procForm.Controls.Add(lvProcs);
            procForm.Controls.Add(btnSelect);
            procForm.ShowDialog(this);
        }

        private void BtnAddManual_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Pilih file .exe Game";
                ofd.Filter = "Executable Files (*.exe)|*.exe";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string gameName = Path.GetFileNameWithoutExtension(ofd.FileName);
                    AddGameToList(gameName);
                }
            }
        }

        private void AddGameToList(string game)
        {
            game = game.ToLower().Trim();
            if (!string.IsNullOrEmpty(game) && !myGames.Contains(game))
            {
                myGames.Add(game);
                lstGames.Items.Add(game);
                SaveGames();
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (lstGames.SelectedItem != null)
            {
                string game = lstGames.SelectedItem.ToString();
                myGames.Remove(game);
                lstGames.Items.Remove(game);
                SaveGames();
            }
        }

        private void LoadGames()
        {
            if (File.Exists(saveFile))
            {
                myGames = File.ReadAllLines(saveFile).ToList();
                foreach (var game in myGames)
                {
                    lstGames.Items.Add(game);
                }
            }
        }

        private void SaveGames()
        {
            File.WriteAllLines(saveFile, myGames);
        }

        private void MonitorTimer_Tick(object sender, EventArgs e)
        {
            bool isGameRunningNow = false;

            foreach (string game in myGames)
            {
                if (Process.GetProcessesByName(game).Length > 0)
                {
                    isGameRunningNow = true;
                    break;
                }
            }

            if (isGameRunningNow)
            {
                lblStatus.Text = "Status: Game ON! Mengoptimasi background...";
                lblStatus.ForeColor = Color.Green;
                
                OptimizeBackgroundApps();
                wasGameRunning = true; 
            }
            else
            {
                lblStatus.Text = "Status: Menunggu game...";
                lblStatus.ForeColor = Color.Blue;

                if (wasGameRunning)
                {
                    RestoreBackgroundApps(); 
                    wasGameRunning = false;  
                }
            }
        }

        private void OptimizeBackgroundApps()
        {
            foreach (string appName in backgroundApps)
            {
                Process[] processes = Process.GetProcessesByName(appName);
                foreach (Process process in processes)
                {
                    try
                    {
                        if (process.PriorityClass != ProcessPriorityClass.Idle)
                        {
                            process.PriorityClass = ProcessPriorityClass.Idle;
                        }
                    }
                    catch { }
                }
            }
        }

        private void RestoreBackgroundApps()
        {
            foreach (string appName in backgroundApps)
            {
                Process[] processes = Process.GetProcessesByName(appName);
                foreach (Process process in processes)
                {
                    try
                    {
                        if (process.PriorityClass == ProcessPriorityClass.Idle)
                        {
                            process.PriorityClass = ProcessPriorityClass.Normal;
                        }
                    }
                    catch { }
                }
            }
        }
    }
}