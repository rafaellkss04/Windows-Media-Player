using System;
using System.Drawing;
using System.Windows.Forms;

namespace Windows_Media_Player
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelRibbon;
        private Button btnWordAddFiles;
        private Button btnWordAddFolder;
        private Button btnWordClearPlaylist;
        private Button btnWordHelp;

        private Panel panelPlaylistHeader;
        private Label lblPlaylistHeader;

        private Panel panelHistoryHeader;
        private Label lblHistoryHeader;

        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayer1;
        private ListBox listBoxPlaylist;
        private ListBox listBoxHistory;
        private Panel panelStatus;
        private Label lblStatus;

        private Panel panelControls;
        private Button btnPrev;
        private Button btnPlay;
        private Button btnPause;
        private Button btnStop;
        private Button btnNext;

        private Label lblSeekTitle;
        private TrackBar trackBarSeek;
        private Label lblTime;
        private Label lblVolumeTitle;
        private TrackBar trackBarVolume;
        private Label lblVolumeValue;
        private Timer timerPlayback;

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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));

            this.panelRibbon = new Panel();
            this.btnWordAddFiles = new Button();
            this.btnWordAddFolder = new Button();
            this.btnWordClearPlaylist = new Button();
            this.btnWordHelp = new Button();

            this.panelPlaylistHeader = new Panel();
            this.lblPlaylistHeader = new Label();

            this.panelHistoryHeader = new Panel();
            this.lblHistoryHeader = new Label();

            this.axWindowsMediaPlayer1 = new AxWMPLib.AxWindowsMediaPlayer();
            this.listBoxPlaylist = new ListBox();
            this.listBoxHistory = new ListBox();

            this.panelControls = new Panel();
            this.btnPrev = new Button();
            this.btnPlay = new Button();
            this.btnPause = new Button();
            this.btnStop = new Button();
            this.btnNext = new Button();
            this.lblSeekTitle = new Label();
            this.trackBarSeek = new TrackBar();
            this.lblTime = new Label();
            this.lblVolumeTitle = new Label();
            this.trackBarVolume = new TrackBar();
            this.lblVolumeValue = new Label();

            this.panelStatus = new Panel();
            this.lblStatus = new Label();
            this.timerPlayback = new Timer(this.components);

            this.panelRibbon.SuspendLayout();
            this.panelPlaylistHeader.SuspendLayout();
            this.panelHistoryHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).BeginInit();
            this.panelControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSeek)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarVolume)).BeginInit();
            this.panelStatus.SuspendLayout();
            this.SuspendLayout();

            Color bgMain = Color.FromArgb(248, 245, 252);
            Color pastelMint = Color.FromArgb(214, 238, 232);
            Color pastelPink = Color.FromArgb(247, 218, 228);
            Color pastelBlue = Color.FromArgb(216, 230, 248);
            Color pastelLavender = Color.FromArgb(232, 224, 247);
            Color pastelPeach = Color.FromArgb(252, 228, 212);
            Color textDark = Color.FromArgb(58, 52, 68);
            Color borderSoft = Color.FromArgb(206, 198, 220);

            // панель в стиле ленты word
            this.panelRibbon.BackColor = pastelLavender;
            this.panelRibbon.BorderStyle = BorderStyle.FixedSingle;
            this.panelRibbon.Controls.Add(this.btnWordAddFiles);
            this.panelRibbon.Controls.Add(this.btnWordAddFolder);
            this.panelRibbon.Controls.Add(this.btnWordClearPlaylist);
            this.panelRibbon.Controls.Add(this.btnWordHelp);
            this.panelRibbon.Dock = DockStyle.Top;
            this.panelRibbon.Height = 56;

            this.btnWordAddFiles.BackColor = pastelMint;
            this.btnWordAddFiles.FlatAppearance.BorderColor = borderSoft;
            this.btnWordAddFiles.FlatStyle = FlatStyle.Flat;
            this.btnWordAddFiles.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnWordAddFiles.ForeColor = textDark;
            this.btnWordAddFiles.Location = new Point(12, 8);
            this.btnWordAddFiles.Size = new Size(165, 38);
            this.btnWordAddFiles.Text = "📄 Добавить файлы";
            this.btnWordAddFiles.UseVisualStyleBackColor = false;
            this.btnWordAddFiles.Click += new EventHandler(this.btnWordAddFiles_Click);

            this.btnWordAddFolder.BackColor = pastelBlue;
            this.btnWordAddFolder.FlatAppearance.BorderColor = borderSoft;
            this.btnWordAddFolder.FlatStyle = FlatStyle.Flat;
            this.btnWordAddFolder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnWordAddFolder.ForeColor = textDark;
            this.btnWordAddFolder.Location = new Point(185, 8);
            this.btnWordAddFolder.Size = new Size(155, 38);
            this.btnWordAddFolder.Text = "📁 Из папки";
            this.btnWordAddFolder.UseVisualStyleBackColor = false;
            this.btnWordAddFolder.Click += new EventHandler(this.btnWordAddFolder_Click);

            this.btnWordClearPlaylist.BackColor = pastelPink;
            this.btnWordClearPlaylist.FlatAppearance.BorderColor = borderSoft;
            this.btnWordClearPlaylist.FlatStyle = FlatStyle.Flat;
            this.btnWordClearPlaylist.Font = new Font("Segoe UI", 9.5F);
            this.btnWordClearPlaylist.ForeColor = textDark;
            this.btnWordClearPlaylist.Location = new Point(348, 8);
            this.btnWordClearPlaylist.Size = new Size(140, 38);
            this.btnWordClearPlaylist.Text = "🗑 Очистить";
            this.btnWordClearPlaylist.UseVisualStyleBackColor = false;
            this.btnWordClearPlaylist.Click += new EventHandler(this.btnWordClearPlaylist_Click);

            this.btnWordHelp.BackColor = Color.FromArgb(255, 244, 214);
            this.btnWordHelp.FlatAppearance.BorderColor = borderSoft;
            this.btnWordHelp.FlatStyle = FlatStyle.Flat;
            this.btnWordHelp.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnWordHelp.ForeColor = textDark;
            this.btnWordHelp.Location = new Point(496, 8);
            this.btnWordHelp.Size = new Size(125, 38);
            this.btnWordHelp.Text = "❓ Справка";
            this.btnWordHelp.UseVisualStyleBackColor = false;
            this.btnWordHelp.Click += new EventHandler(this.btnWordHelp_Click);

            // область плеера
            this.axWindowsMediaPlayer1.Enabled = true;
            this.axWindowsMediaPlayer1.Location = new Point(14, 70);
            this.axWindowsMediaPlayer1.Name = "axWindowsMediaPlayer1";
            this.axWindowsMediaPlayer1.Size = new Size(575, 260);

            // панель управления (кнопки классов + перемотка секунд + громкость)
            this.panelControls.BackColor = pastelBlue;
            this.panelControls.BorderStyle = BorderStyle.FixedSingle;
            this.panelControls.Controls.Add(this.btnPrev);
            this.panelControls.Controls.Add(this.btnPlay);
            this.panelControls.Controls.Add(this.btnPause);
            this.panelControls.Controls.Add(this.btnStop);
            this.panelControls.Controls.Add(this.btnNext);
            this.panelControls.Controls.Add(this.lblSeekTitle);
            this.panelControls.Controls.Add(this.trackBarSeek);
            this.panelControls.Controls.Add(this.lblTime);
            this.panelControls.Controls.Add(this.lblVolumeTitle);
            this.panelControls.Controls.Add(this.trackBarVolume);
            this.panelControls.Controls.Add(this.lblVolumeValue);
            this.panelControls.Location = new Point(14, 338);
            this.panelControls.Size = new Size(575, 122);

            this.btnPrev.BackColor = pastelPeach;
            this.btnPrev.FlatAppearance.BorderColor = borderSoft;
            this.btnPrev.FlatStyle = FlatStyle.Flat;
            this.btnPrev.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnPrev.ForeColor = textDark;
            this.btnPrev.Location = new Point(10, 8);
            this.btnPrev.Size = new Size(68, 28);
            this.btnPrev.Text = "⏮ Назад";
            this.btnPrev.UseVisualStyleBackColor = false;
            this.btnPrev.Click += new EventHandler(this.btnPrev_Click);

            this.btnPlay.BackColor = pastelMint;
            this.btnPlay.FlatAppearance.BorderColor = borderSoft;
            this.btnPlay.FlatStyle = FlatStyle.Flat;
            this.btnPlay.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnPlay.ForeColor = textDark;
            this.btnPlay.Location = new Point(84, 8);
            this.btnPlay.Size = new Size(78, 28);
            this.btnPlay.Text = "▶ Играть";
            this.btnPlay.UseVisualStyleBackColor = false;
            this.btnPlay.Click += new EventHandler(this.btnPlay_Click);

            this.btnPause.BackColor = pastelLavender;
            this.btnPause.FlatAppearance.BorderColor = borderSoft;
            this.btnPause.FlatStyle = FlatStyle.Flat;
            this.btnPause.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnPause.ForeColor = textDark;
            this.btnPause.Location = new Point(168, 8);
            this.btnPause.Size = new Size(78, 28);
            this.btnPause.Text = "⏸ Пауза";
            this.btnPause.UseVisualStyleBackColor = false;
            this.btnPause.Click += new EventHandler(this.btnPause_Click);

            this.btnStop.BackColor = pastelPink;
            this.btnStop.FlatAppearance.BorderColor = borderSoft;
            this.btnStop.FlatStyle = FlatStyle.Flat;
            this.btnStop.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnStop.ForeColor = textDark;
            this.btnStop.Location = new Point(252, 8);
            this.btnStop.Size = new Size(76, 28);
            this.btnStop.Text = "⏹ Стоп";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new EventHandler(this.btnStop_Click);

            this.btnNext.BackColor = pastelPeach;
            this.btnNext.FlatAppearance.BorderColor = borderSoft;
            this.btnNext.FlatStyle = FlatStyle.Flat;
            this.btnNext.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.btnNext.ForeColor = textDark;
            this.btnNext.Location = new Point(334, 8);
            this.btnNext.Size = new Size(78, 28);
            this.btnNext.Text = "⏭ Вперёд";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new EventHandler(this.btnNext_Click);

            this.lblSeekTitle.AutoSize = true;
            this.lblSeekTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblSeekTitle.ForeColor = textDark;
            this.lblSeekTitle.Location = new Point(10, 48);
            this.lblSeekTitle.Text = "Время:";

            this.trackBarSeek.AutoSize = false;
            this.trackBarSeek.Location = new Point(62, 42);
            this.trackBarSeek.Maximum = 100;
            this.trackBarSeek.Size = new Size(390, 32);
            this.trackBarSeek.TickFrequency = 10;
            this.trackBarSeek.Scroll += new EventHandler(this.trackBarSeek_Scroll);

            this.lblTime.AutoSize = true;
            this.lblTime.Font = new Font("Segoe UI", 8.5F);
            this.lblTime.ForeColor = textDark;
            this.lblTime.Location = new Point(458, 48);
            this.lblTime.Text = "00:00 / 00:00";

            this.lblVolumeTitle.AutoSize = true;
            this.lblVolumeTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            this.lblVolumeTitle.ForeColor = textDark;
            this.lblVolumeTitle.Location = new Point(10, 86);
            this.lblVolumeTitle.Text = "Громкость:";

            this.trackBarVolume.AutoSize = false;
            this.trackBarVolume.Location = new Point(88, 80);
            this.trackBarVolume.Maximum = 100;
            this.trackBarVolume.Size = new Size(220, 32);
            this.trackBarVolume.TickFrequency = 10;
            this.trackBarVolume.Value = 70;
            this.trackBarVolume.Scroll += new EventHandler(this.trackBarVolume_Scroll);

            this.lblVolumeValue.AutoSize = true;
            this.lblVolumeValue.Font = new Font("Segoe UI", 8.5F);
            this.lblVolumeValue.ForeColor = textDark;
            this.lblVolumeValue.Location = new Point(316, 86);
            this.lblVolumeValue.Text = "70%";

            // плашка плейлиста
            this.panelPlaylistHeader.BackColor = pastelMint;
            this.panelPlaylistHeader.BorderStyle = BorderStyle.FixedSingle;
            this.panelPlaylistHeader.Controls.Add(this.lblPlaylistHeader);
            this.panelPlaylistHeader.Location = new Point(603, 70);
            this.panelPlaylistHeader.Size = new Size(315, 32);

            this.lblPlaylistHeader.AutoSize = true;
            this.lblPlaylistHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblPlaylistHeader.ForeColor = textDark;
            this.lblPlaylistHeader.Location = new Point(10, 7);
            this.lblPlaylistHeader.Text = "Плейлист";

            this.listBoxPlaylist.BackColor = Color.FromArgb(253, 252, 255);
            this.listBoxPlaylist.BorderStyle = BorderStyle.FixedSingle;
            this.listBoxPlaylist.Font = new Font("Segoe UI", 9F);
            this.listBoxPlaylist.ForeColor = textDark;
            this.listBoxPlaylist.FormattingEnabled = true;
            this.listBoxPlaylist.ItemHeight = 18;
            this.listBoxPlaylist.Location = new Point(603, 102);
            this.listBoxPlaylist.Size = new Size(315, 165);
            this.listBoxPlaylist.SelectedIndexChanged += new EventHandler(this.listBoxPlaylist_SelectedIndexChanged);

            // плашка истории
            this.panelHistoryHeader.BackColor = pastelPink;
            this.panelHistoryHeader.BorderStyle = BorderStyle.FixedSingle;
            this.panelHistoryHeader.Controls.Add(this.lblHistoryHeader);
            this.panelHistoryHeader.Location = new Point(603, 279);
            this.panelHistoryHeader.Size = new Size(315, 32);

            this.lblHistoryHeader.AutoSize = true;
            this.lblHistoryHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblHistoryHeader.ForeColor = textDark;
            this.lblHistoryHeader.Location = new Point(10, 7);
            this.lblHistoryHeader.Text = "История прослушивания";

            this.listBoxHistory.BackColor = Color.FromArgb(253, 252, 255);
            this.listBoxHistory.BorderStyle = BorderStyle.FixedSingle;
            this.listBoxHistory.Font = new Font("Segoe UI", 9F);
            this.listBoxHistory.ForeColor = textDark;
            this.listBoxHistory.FormattingEnabled = true;
            this.listBoxHistory.ItemHeight = 18;
            this.listBoxHistory.Location = new Point(603, 311);
            this.listBoxHistory.Size = new Size(315, 149);
            this.listBoxHistory.DoubleClick += new EventHandler(this.listBoxHistory_DoubleClick);

            // строка состояния
            this.panelStatus.BackColor = pastelLavender;
            this.panelStatus.BorderStyle = BorderStyle.FixedSingle;
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Dock = DockStyle.Bottom;
            this.panelStatus.Height = 30;

            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new Font("Segoe UI", 8.5F);
            this.lblStatus.ForeColor = textDark;
            this.lblStatus.Location = new Point(10, 7);
            this.lblStatus.Text = "статус: готов к работе";

            this.timerPlayback.Interval = 500;
            this.timerPlayback.Tick += new EventHandler(this.timerPlayback_Tick);

            this.BackColor = bgMain;
            this.ClientSize = new Size(932, 512);
            this.Controls.Add(this.panelStatus);
            this.Controls.Add(this.panelControls);
            this.Controls.Add(this.axWindowsMediaPlayer1);
            this.Controls.Add(this.panelPlaylistHeader);
            this.Controls.Add(this.listBoxPlaylist);
            this.Controls.Add(this.panelHistoryHeader);
            this.Controls.Add(this.listBoxHistory);
            this.Controls.Add(this.panelRibbon);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Пастельный медиаплеер";

            this.panelRibbon.ResumeLayout(false);
            this.panelPlaylistHeader.ResumeLayout(false);
            this.panelPlaylistHeader.PerformLayout();
            this.panelHistoryHeader.ResumeLayout(false);
            this.panelHistoryHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.axWindowsMediaPlayer1)).EndInit();
            this.panelControls.ResumeLayout(false);
            this.panelControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSeek)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarVolume)).EndInit();
            this.panelStatus.ResumeLayout(false);
            this.panelStatus.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}