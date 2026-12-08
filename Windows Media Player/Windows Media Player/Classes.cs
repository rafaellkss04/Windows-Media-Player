using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace Windows_Media_Player
{
    // тип медиафайла: аудио или видео
    public enum MediaType
    {
        Audio,
        Video
    }

    // интерфейс с базовыми действиями воспроизведения
    public interface IPlayable
    {
        void Play();
        void Pause();
        void Stop();
    }

    // абстрактный базовый класс для всех медиафайлов
    public abstract class MediaFile : IPlayable
    {
        // название файла
        public string Title { get; protected set; }
        // полный путь к файлу на диске
        public string FilePath { get; protected set; }
        // длительность файла
        public TimeSpan Duration { get; protected set; }
        // тип медиафайла
        public MediaType Type { get; protected set; }

        protected MediaFile(string title, string filePath)
        {
            Title = title;
            FilePath = filePath;
            Duration = TimeSpan.Zero;
        }

        public abstract void Play();
        public abstract void Pause();
        public abstract void Stop();
    }

    // класс для аудиофайлов
    public class AudioFile : MediaFile
    {
        // исполнитель трека
        private string artist;

        public AudioFile(string title, string filePath, string artist) : base(title, filePath)
        {
            this.artist = artist;
            Type = MediaType.Audio;
        }

        // запуск аудио
        public override void Play()
        {
            Debug.WriteLine($"[audiofile] запуск трека: {Title}, исполнитель: {artist}");
        }

        // пауза аудио
        public override void Pause()
        {
            Debug.WriteLine($"[audiofile] пауза трека: {Title}, исполнитель: {artist}");
        }

        // остановка аудио
        public override void Stop()
        {
            Debug.WriteLine($"[audiofile] остановка трека: {Title}, исполнитель: {artist}");
        }
    }

    // класс для видеофайлов
    public class VideoFile : MediaFile
    {
        // разрешение видео
        private string resolution;

        public VideoFile(string title, string filePath, string resolution) : base(title, filePath)
        {
            this.resolution = resolution;
            Type = MediaType.Video;
        }

        // запуск видео
        public override void Play()
        {
            Debug.WriteLine($"[videofile] запуск видео: {Title}, разрешение: {resolution}");
        }

        // пауза видео
        public override void Pause()
        {
            Debug.WriteLine($"[videofile] пауза видео: {Title}, разрешение: {resolution}");
        }

        // остановка видео
        public override void Stop()
        {
            Debug.WriteLine($"[videofile] остановка видео: {Title}, разрешение: {resolution}");
        }
    }

    // класс для работы со списком воспроизведения
    public class Playlist
    {
        // список медиафайлов в плейлисте
        private List<MediaFile> files = new List<MediaFile>();
        // индекс текущего файла
        private int currentIndex = -1;

        // добавить файл в плейлист
        public void AddFile(MediaFile file)
        {
            files.Add(file);
        }

        // удалить файл из плейлиста
        public void RemoveFile(MediaFile file)
        {
            files.Remove(file);
        }

        // получить все файлы плейлиста
        public List<MediaFile> GetFiles()
        {
            return files;
        }

        // задать текущий индекс
        public void SetCurrentIndex(int index)
        {
            if (index >= 0 && index < files.Count)
            {
                currentIndex = index;
            }
        }

        // получить следующий файл по кругу
        public MediaFile GetNext()
        {
            if (files.Count == 0) return null;
            currentIndex = (currentIndex + 1) % files.Count;
            return files[currentIndex];
        }
    }

    // класс для хранения и сохранения истории прослушивания
    public class PlaybackHistory
    {
        // список путей к проигранным файлам
        private List<string> historyPaths = new List<string>();

        // добавить запись без повтора подряд
        public void AddRecord(string path)
        {
            if (historyPaths.Count == 0 || historyPaths[historyPaths.Count - 1] != path)
            {
                historyPaths.Add(path);
            }
        }

        // получить всю историю
        public List<string> GetHistory()
        {
            return historyPaths;
        }

        // сохранить историю в текстовый файл
        public void SaveToFile(string filePath)
        {
            try
            {
                File.WriteAllLines(filePath, historyPaths);
            }
            catch { }
        }

        // загрузить историю из текстового файла
        public void LoadFromFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    historyPaths = new List<string>(File.ReadAllLines(filePath));
                }
            }
            catch { }
        }
    }
}