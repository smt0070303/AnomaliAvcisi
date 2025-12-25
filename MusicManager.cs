using System;
using System.IO;
using System.Media; // Bu kütüphane C# içinde standarttır, hata vermez.

namespace AnomaliAvcisi
{
    public static class MusicManager
    {
        private static SoundPlayer _player;

        public static void PlayBackgroundMusic(string fileName)
        {
            try
            {
                // Dosyayı Assets/Sounds klasöründe arar
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Sounds", fileName);

                if (File.Exists(path))
                {
                    _player = new SoundPlayer(path);
                    _player.PlayLooping(); // Müziği sürekli döngüye sokar
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Müzik hatası: " + ex.Message);
            }
        }

        public static void StopMusic()
        {
            _player?.Stop();
        }
    }
}
