using System.Collections.Generic;
using System.Drawing;

namespace AnomaliAvcisi
{
    public static class LevelManager
    {
        public static List<LevelDefinition> GetLevels()
        {
            return new List<LevelDefinition>
            {
                new LevelDefinition
                {
                    LevelNumber = 1,
                    RoomName = "Giriş Holü",
                    BackgroundPath = "Assets/hall_normal.png",
                    AnomalyBackgroundPath = "Assets/hall_anomalies.png",
                    AnomalyCount = 3,
                    ObservationTime = 15,
                    PotentialAnomalies = new List<Anomaly>
                    {
                        new Anomaly { CenterPoint = new Point(985, 413), AreaSize = 100, Type = AnomalyType.Entity, Description = "Kapı yanında bir şey var!" },
                        new Anomaly { CenterPoint = new Point(397, 752), AreaSize = 100, Type = AnomalyType.Moved, Description = "Halıda bir gariplik var." },
                        new Anomaly { CenterPoint = new Point(539, 166), AreaSize = 100, Type = AnomalyType.Architectural, Description = "Tavanda bir değişim var." }
                    }
                },
                new LevelDefinition
                {
                    LevelNumber = 2,
                    RoomName = "Yemek Salonu",
                    BackgroundPath = "Assets/dining_normal.png",
                    AnomalyBackgroundPath = "Assets/dining_anomalies.png",
                    AnomalyCount = 5,
                    ObservationTime = 12,
                    PotentialAnomalies = new List<Anomaly>
                    {
                        new Anomaly { CenterPoint = new Point(1008, 205), AreaSize = 100, Type = AnomalyType.Architectural, Description = "Bu tablo burada mıydı?" },
                        new Anomaly { CenterPoint = new Point(691, 589), AreaSize = 100, Type = AnomalyType.Entity, Description = "Tabak parlıyor." },
                        new Anomaly { CenterPoint = new Point(473, 590), AreaSize = 100, Type = AnomalyType.Moved, Description = "Anahtar nereden geldi?" },
                        new Anomaly { CenterPoint = new Point(620, 311), AreaSize = 100, Type = AnomalyType.Moved, Description = "Duvarda bir gariplik var." },
                        new Anomaly { CenterPoint = new Point(269, 236), AreaSize = 100, Type = AnomalyType.Architectural, Description = "Dolunay görünüyor." }
                    }
                },
                new LevelDefinition
                {
                    LevelNumber = 3,
                    RoomName = "Davet Salonu",
                    BackgroundPath = "Assets/ballroom_normal.png",
                    AnomalyBackgroundPath = "Assets/ballroom_anomalies.png",
                    AnomalyCount = 7,
                    ObservationTime = 10,
                    PotentialAnomalies = new List<Anomaly>() 
                    {
                        new Anomaly { CenterPoint = new Point(42, 412), AreaSize = 80, Type = AnomalyType.Moved, Description = "Masada bir vazo belirmiş." },
                        new Anomaly { CenterPoint = new Point(845, 300), AreaSize = 80, Type = AnomalyType.Moved, Description = "Duvarda bir saat belirmiş." },
                        new Anomaly { CenterPoint = new Point(904, 486), AreaSize = 80, Type = AnomalyType.Architectural, Description = "Piyanonun ayağı neden burada?" },
                        new Anomaly { CenterPoint = new Point(1084, 305), AreaSize = 100, Type = AnomalyType.Moved, Description = "Ayna yamulmuş." },
                        new Anomaly { CenterPoint = new Point(489, 355), AreaSize = 100, Type = AnomalyType.Entity, Description = "Pencerede bir yansıma var." },
                        new Anomaly { CenterPoint = new Point(488, 589), AreaSize = 150, Type = AnomalyType.Moved, Description = "Zemindeki tahtanın rengi farklı." },
                        new Anomaly { CenterPoint = new Point(869, 622), AreaSize = 120, Type = AnomalyType.Moved, Description = "Halıda devrilmiş bir şamdan var." }
                    }
                },
                new LevelDefinition
                {
                    LevelNumber = 4,
                    RoomName = "Kütüphane",
                    BackgroundPath = "Assets/library_normal.png",
                    AnomalyBackgroundPath = "Assets/library_anomalies.png",
                    AnomalyCount = 7,
                    ObservationTime = 10,
                    PotentialAnomalies = new List<Anomaly> 
                    {
                        new Anomaly { CenterPoint = new Point(888, 641), AreaSize = 100, Type = AnomalyType.Moved, Description = "Çekmece aralanmış." },
                        new Anomaly { CenterPoint = new Point(341, 804), AreaSize = 100, Type = AnomalyType.Moved, Description = "Masadaki kitap kaybolmuş." },
                        new Anomaly { CenterPoint = new Point(277, 762), AreaSize = 100, Type = AnomalyType.Moved, Description = "Yerde bir fincan var." },
                        new Anomaly { CenterPoint = new Point(947, 395), AreaSize = 100, Type = AnomalyType.Moved, Description = "Kitaplıkta parlayan bir kitap..." },
                        new Anomaly { CenterPoint = new Point(90, 174), AreaSize = 100, Type = AnomalyType.Entity, Description = "Ürkütücü bir örümcek ağı." },
                        new Anomaly { CenterPoint = new Point(290, 140), AreaSize = 100, Type = AnomalyType.Architectural, Description = "Pencere çerçevesi bozulmuş." },
                        new Anomaly { CenterPoint = new Point(632, 524), AreaSize = 100, Type = AnomalyType.Moved, Description = "Masa lambası sönmüş." }
                    }
                },
                new LevelDefinition
                {
                    LevelNumber = 5,
                    RoomName = "Mahzen",
                    BackgroundPath = "Assets/cellar_normal.png", 
                    AnomalyBackgroundPath = "Assets/cellar_anomalies.png",
                    AnomalyCount = 6,
                    ObservationTime = 15,
                    IsFlashlightMode = true,
                    PotentialAnomalies = new List<Anomaly>
                    {
                        new Anomaly { CenterPoint = new Point(49, 426), AreaSize = 100, Type = AnomalyType.Entity, Description = "Gözler parlıyor..." },
                        new Anomaly { CenterPoint = new Point(570, 348), AreaSize = 100, Type = AnomalyType.Moved, Description = "Heykel sana mı bakıyor?" },
                        new Anomaly { CenterPoint = new Point(895, 376), AreaSize = 120, Type = AnomalyType.Entity, Description = "Gölgelerin içinde bir şey var." },
                        new Anomaly { CenterPoint = new Point(261, 247), AreaSize = 80, Type = AnomalyType.Missing, Description = "Meşale sönmüş." },
                        new Anomaly { CenterPoint = new Point(651, 725), AreaSize = 120, Type = AnomalyType.Entity, Description = "Yansıma... o senin yüzün değil." },
                        new Anomaly { CenterPoint = new Point(165, 153), AreaSize = 150, Type = AnomalyType.Architectural, Description = "Yosunlar bir yüz şeklini almış." }
                    }
                }
            };
        }

        private static List<Anomaly> GenerateDummies(int count)
        {
            var list = new List<Anomaly>();
            var rnd = new Random();
            for (int i = 0; i < count + 2; i++)
            {
                list.Add(new Anomaly { 
                    CenterPoint = new Point(rnd.Next(100, 800), rnd.Next(100, 600)),
                    AreaSize = 100,
                    Type = (AnomalyType)rnd.Next(0, 4),
                    Description = "Gizli bir anomali fark edildi."
                });
            }
            return list;
        }
    }
}
