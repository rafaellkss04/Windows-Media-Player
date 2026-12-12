using System;
using System.IO;
using System.Windows.Forms;

namespace Windows_Media_Player
{
    public partial class Form1 : Form
    {
        public delegate void PlaybackAction();

        private Playlist currentPlaylist;
        private PlaybackHistory history;
        private MediaFile currentFile;
        private bool isPlaying = false;
        private bool isUserSeeking = false;
        private readonly string historyFilePath = "history.txt";

        public Form1()
        {
            InitializeComponent();

            // скрываем встроенную стандартную панель управления самого Windows Media Player
            axWindowsMediaPlayer1.uiMode = "none";

            currentPlaylist = new Playlist();
            history = new PlaybackHistory();
            history.LoadFromFile(historyFilePath);
            UpdateHistoryUI();

            // стартовая громкость по ползунку
            axWindowsMediaPlayer1.settings.volume = trackBarVolume.Value;
            lblVolumeValue.Text = $"{trackBarVolume.Value}%";

            // подписка на смену состояния плеера для автопереключения
            axWindowsMediaPlayer1.PlayStateChange += AxWindowsMediaPlayer1_PlayStateChange;
        }

        // автопереход к следующему треку после окончания текущего
        private void AxWindowsMediaPlayer1_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            // состояние 8 означает окончание воспроизведения файла
            if (e.newState == 8 && currentPlaylist != null && currentPlaylist.GetFiles().Count > 0)
            {
                BeginInvoke(new Action(() =>
                {
                    btnNext_Click(this, EventArgs.Empty);
                }));
            }
        }

        // кнопка в стиле word: добавить медиафайлы
        private void btnWordAddFiles_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Multiselect = true;
                openFileDialog.Filter = "Медиафайлы|*.mp3;*.wav;*.mp4;*.avi;*.wmv|Все файлы|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in openFileDialog.FileNames)
                    {
                        AddMediaFileToPlaylist(file);
                    }

                    if (currentFile == null && listBoxPlaylist.Items.Count > 0)
                    {
                        listBoxPlaylist.SelectedIndex = 0;
                    }
                }
            }
        }

        // кнопка в стиле word: добавить файлы из папки
        private void btnWordAddFolder_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "Выберите папку с аудио- или видеофайлами";

                if (folderDialog.ShowDialog() == DialogResult.OK && Directory.Exists(folderDialog.SelectedPath))
                {
                    string[] allFiles = Directory.GetFiles(folderDialog.SelectedPath);
                    int addedCount = 0;

                    foreach (string file in allFiles)
                    {
                        string ext = Path.GetExtension(file).ToLower();
                        if (ext == ".mp3" || ext == ".wav" || ext == ".mp4" || ext == ".avi" || ext == ".wmv")
                        {
                            AddMediaFileToPlaylist(file);
                            addedCount++;
                        }
                    }

                    lblStatus.Text = addedCount > 0
                        ? $"статус: добавлено файлов из папки — {addedCount}"
                        : "статус: подходящих медиафайлов в папке не найдено";
                }
            }
        }

        // кнопка в стиле word: очистить плейлист
        private void btnWordClearPlaylist_Click(object sender, EventArgs e)
        {
            timerPlayback.Stop();
            axWindowsMediaPlayer1.Ctlcontrols.stop();
            currentPlaylist = new Playlist();
            currentFile = null;
            isPlaying = false;
            listBoxPlaylist.Items.Clear();
            trackBarSeek.Value = 0;
            lblTime.Text = "00:00 / 00:00";
            lblStatus.Text = "статус: плейлист очищен";
        }

        // кнопка в стиле word: открыть справку
        private void btnWordHelp_Click(object sender, EventArgs e)
        {
            using (FormHelp helpForm = new FormHelp())
            {
                helpForm.ShowDialog(this);
            }
        }

        private void AddMediaFileToPlaylist(string filePath)
        {
            string ext = Path.GetExtension(filePath).ToLower();
            MediaFile newFile;

            if (ext == ".mp3" || ext == ".wav")
                newFile = new AudioFile(Path.GetFileName(filePath), filePath, "неизвестный исполнитель");
            else
                newFile = new VideoFile(Path.GetFileName(filePath), filePath, "1920x1080");

            currentPlaylist.AddFile(newFile);
            listBoxPlaylist.Items.Add(newFile.Title);
        }

        private void listBoxPlaylist_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxPlaylist.SelectedIndex != -1)
            {
                currentPlaylist.SetCurrentIndex(listBoxPlaylist.SelectedIndex);
                currentFile = currentPlaylist.GetFiles()[listBoxPlaylist.SelectedIndex];
                PlayCurrentFile();
            }
        }

        private void listBoxHistory_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxHistory.SelectedIndex != -1)
            {
                var items = history.GetHistory();
                if (listBoxHistory.SelectedIndex < items.Count)
                {
                    string path = items[listBoxHistory.SelectedIndex];
                    if (File.Exists(path))
                    {
                        string ext = Path.GetExtension(path).ToLower();
                        currentFile = (ext == ".mp3" || ext == ".wav")
                            ? (MediaFile)new AudioFile(Path.GetFileName(path), path, "неизвестный исполнитель")
                            : new VideoFile(Path.GetFileName(path), path, "1920x1080");

                        PlayCurrentFile();
                    }
                    else
                    {
                        lblStatus.Text = "статус: файл из истории не найден на диске";
                    }
                }
            }
        }

        // кнопка воспроизведения (с вызовом метода класса через делегат)
        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                PlayCurrentFile();
            }
            else if (listBoxPlaylist.Items.Count > 0)
            {
                listBoxPlaylist.SelectedIndex = 0;
            }
        }

        private void PlayCurrentFile()
        {
            if (currentFile == null) return;

            PlaybackAction playAction = currentFile.Play;
            axWindowsMediaPlayer1.URL = currentFile.FilePath;
            axWindowsMediaPlayer1.Ctlcontrols.play();
            playAction();

            history.AddRecord(currentFile.FilePath);
            history.SaveToFile(historyFilePath);
            UpdateHistoryUI();

            isPlaying = true;
            timerPlayback.Start();
            lblStatus.Text = $"статус: играет {currentFile.Title} ({currentFile.Type})";
        }

        // кнопка паузы (с вызовом метода класса через делегат)
        private void btnPause_Click(object sender, EventArgs e)
        {
            if (currentFile != null && isPlaying)
            {
                PlaybackAction pauseAction = currentFile.Pause;
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                pauseAction();
                isPlaying = false;
                timerPlayback.Stop();
                lblStatus.Text = $"статус: пауза — {currentFile.Title}";
            }
        }

        // кнопка остановки (с вызовом метода класса через делегат)
        private void btnStop_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                PlaybackAction stopAction = currentFile.Stop;
                axWindowsMediaPlayer1.Ctlcontrols.stop();
                stopAction();
                isPlaying = false;
                timerPlayback.Stop();
                trackBarSeek.Value = 0;
                lblTime.Text = "00:00 / 00:00";
                lblStatus.Text = "статус: остановлено";
            }
        }

        // кнопка следующего трека
        private void btnNext_Click(object sender, EventArgs e)
        {
            currentFile = currentPlaylist.GetNext();
            if (currentFile != null)
            {
                int index = currentPlaylist.GetFiles().IndexOf(currentFile);
                if (index >= 0 && index < listBoxPlaylist.Items.Count)
                {
                    listBoxPlaylist.SelectedIndex = index;
                }
            }
        }

        // кнопка предыдущего трека
        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (listBoxPlaylist.SelectedIndex > 0)
            {
                listBoxPlaylist.SelectedIndex--;
            }
        }

        // изменение громкости
        private void trackBarVolume_Scroll(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.settings.volume = trackBarVolume.Value;
            lblVolumeValue.Text = $"{trackBarVolume.Value}%";
        }

        // перемотка по секундам
        private void trackBarSeek_Scroll(object sender, EventArgs e)
        {
            if (axWindowsMediaPlayer1.currentMedia != null && axWindowsMediaPlayer1.currentMedia.duration > 0)
            {
                isUserSeeking = true;
                double duration = axWindowsMediaPlayer1.currentMedia.duration;
                double targetSeconds = (trackBarSeek.Value / 100.0) * duration;
                axWindowsMediaPlayer1.Ctlcontrols.currentPosition = targetSeconds;
                lblTime.Text = $"{FormatSeconds(targetSeconds)} / {FormatSeconds(duration)}";
                isUserSeeking = false;
            }
        }

        // обновление шкалы перемотки по таймеру
        private void timerPlayback_Tick(object sender, EventArgs e)
        {
            if (isUserSeeking || axWindowsMediaPlayer1.currentMedia == null) return;

            double duration = axWindowsMediaPlayer1.currentMedia.duration;
            double currentPos = axWindowsMediaPlayer1.Ctlcontrols.currentPosition;

            if (duration > 0)
            {
                int percent = (int)Math.Max(0, Math.Min(100, (currentPos / duration) * 100));
                trackBarSeek.Value = percent;
                lblTime.Text = $"{FormatSeconds(currentPos)} / {FormatSeconds(duration)}";
            }
        }

        private string FormatSeconds(double seconds)
        {
            if (double.IsNaN(seconds) || seconds < 0) seconds = 0;
            TimeSpan ts = TimeSpan.FromSeconds(seconds);
            return $"{(int)ts.TotalMinutes:D2}:{ts.Seconds:D2}";
        }

        private void UpdateHistoryUI()
        {
            listBoxHistory.Items.Clear();
            foreach (var path in history.GetHistory())
            {
                listBoxHistory.Items.Add(Path.GetFileName(path));
            }
        }
    }
}