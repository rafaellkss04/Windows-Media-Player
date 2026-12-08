using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Windows_Media_Player
{
    public partial class Form1 : Form
    {
        // делегат для вызова действий воспроизведения
        public delegate void PlaybackAction();

        private Playlist currentPlaylist;
        private PlaybackHistory history;
        private MediaFile currentFile;
        private bool isPlaying = false;
        // файл для сохранения истории рядом с программой
        private readonly string historyFilePath = "history.txt";

        public Form1()
        {
            InitializeComponent();

            // подгружаем иконки на кнопки управления, если папка с ними лежит рядом с exe
            LoadButtonIcons();

            // инициализация плейлиста и истории
            currentPlaylist = new Playlist();
            history = new PlaybackHistory();
            history.LoadFromFile(historyFilePath);
            UpdateHistoryUI();

            // подписка на смену состояния плеера для автопереключения треков
            axWindowsMediaPlayer1.PlayStateChange += AxWindowsMediaPlayer1_PlayStateChange;
        }

        // загрузка иконок на кнопки управления из папки с ресурсами
        private void LoadButtonIcons()
        {
            // путь к папке player_icons рядом с запускаемым файлом
            string iconsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "player_icons");

            ApplyIconToButton(btnPrev, Path.Combine(iconsDir, "prev_icon.png"));
            ApplyIconToButton(btnPlay, Path.Combine(iconsDir, "play_icon.png"));
            ApplyIconToButton(btnPause, Path.Combine(iconsDir, "pause_icon.png"));
            ApplyIconToButton(btnStop, Path.Combine(iconsDir, "stop_icon.png"));
            ApplyIconToButton(btnNext, Path.Combine(iconsDir, "next_icon.png"));
        }

        // применение одной иконки к кнопке
        private void ApplyIconToButton(Button btn, string iconPath)
        {
            if (btn == null || !File.Exists(iconPath)) return;

            // убираем текст, чтобы иконка не наезжала на буквы
            btn.Text = string.Empty;

            // читаем картинку через поток, чтобы не блокировать файл на диске
            using (var stream = new FileStream(iconPath, FileMode.Open, FileAccess.Read))
            {
                btn.BackgroundImage = Image.FromStream(stream);
            }
            btn.BackgroundImageLayout = ImageLayout.Zoom;
        }

        // автоматический переход к следующему треку после окончания текущего
        private void AxWindowsMediaPlayer1_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            // состояние 8 означает, что воспроизведение текущего файла завершилось
            if (e.newState == 8 && currentPlaylist != null && currentPlaylist.GetFiles().Count > 0)
            {
                BeginInvoke(new Action(() =>
                {
                    btnNext_Click(this, EventArgs.Empty);
                }));
            }
        }

        // кнопка загрузки файлов в плейлист
        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Multiselect = true;
                openFileDialog.Filter = "Медиафайлы|*.mp3;*.wav;*.mp4;*.avi;*.wmv|Все файлы|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in openFileDialog.FileNames)
                    {
                        string ext = Path.GetExtension(file).ToLower();
                        MediaFile newFile;

                        // создаём аудио- или видеообъект по расширению файла
                        if (ext == ".mp3" || ext == ".wav")
                            newFile = new AudioFile(Path.GetFileName(file), file, "неизвестный исполнитель");
                        else
                            newFile = new VideoFile(Path.GetFileName(file), file, "1920x1080");

                        currentPlaylist.AddFile(newFile);
                        listBoxPlaylist.Items.Add(newFile.Title);
                    }
                }
            }
        }

        // выбор файла в списке плейлиста
        private void listBoxPlaylist_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxPlaylist.SelectedIndex != -1)
            {
                currentPlaylist.SetCurrentIndex(listBoxPlaylist.SelectedIndex);
                currentFile = currentPlaylist.GetFiles()[listBoxPlaylist.SelectedIndex];
                PlayCurrentFile();
            }
        }

        // кнопка воспроизведения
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

        // запуск текущего выбранного медиафайла
        private void PlayCurrentFile()
        {
            if (currentFile == null) return;

            PlaybackAction playAction = currentFile.Play;
            axWindowsMediaPlayer1.URL = currentFile.FilePath;
            axWindowsMediaPlayer1.Ctlcontrols.play();
            playAction();

            // сохраняем файл в историю и обновляем список на форме
            history.AddRecord(currentFile.FilePath);
            history.SaveToFile(historyFilePath);
            UpdateHistoryUI();

            isPlaying = true;
            lblStatus.Text = $"статус: играет {currentFile.Title} ({currentFile.Type})";
        }

        // кнопка паузы
        private void btnPause_Click(object sender, EventArgs e)
        {
            if (currentFile != null && isPlaying)
            {
                PlaybackAction pauseAction = currentFile.Pause;
                axWindowsMediaPlayer1.Ctlcontrols.pause();
                pauseAction();
                isPlaying = false;
                lblStatus.Text = $"статус: пауза — {currentFile.Title}";
            }
        }

        // кнопка остановки
        private void btnStop_Click(object sender, EventArgs e)
        {
            if (currentFile != null)
            {
                PlaybackAction stopAction = currentFile.Stop;
                axWindowsMediaPlayer1.Ctlcontrols.stop();
                stopAction();
                isPlaying = false;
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

        // обновление списка истории на форме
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