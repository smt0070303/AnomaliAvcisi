using System.Drawing;

namespace AnomaliAvcisi
{
    public enum AnomalyType
    {
        Missing,        // Eşya Kaybı (+50)
        Moved,          // Konum Hatası (+75)
        Architectural,  // Mimari Hata (+120)
        Entity          // Varlık (+150)
    }

    public enum GameState
    {
        Menu,
        Observing,      // Normal hali görme süresi
        Darkening,      // Kararma (Gong sesi)
        Hunting,        // Anomalileri bulma
        LevelComplete,
        GameOver
    }

    public class Anomaly
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public Point CenterPoint { get; set; } // Kullanıcının verdiği merkez koordinatı
        public int AreaSize { get; set; } = 100; // Tıklama alanının boyutu (varsayılan 100)
        
        // Merkez ve boyuta göre tıklama karesini otomatik hesaplar
        public Rectangle Hotspot => new Rectangle(
            CenterPoint.X - AreaSize / 2, 
            CenterPoint.Y - AreaSize / 2, 
            AreaSize, 
            AreaSize
        );

        public AnomalyType Type { get; set; }
        public bool IsFound { get; set; } = false;
        public string Description { get; set; } = "";
    }

    public class LevelDefinition
    {
        public int LevelNumber { get; set; }
        public string RoomName { get; set; } = "";
        public string BackgroundPath { get; set; } = "";
        public string AnomalyBackgroundPath { get; set; } = ""; // Yeni: Anomalili resim yolu
        public int AnomalyCount { get; set; }
        public int ObservationTime { get; set; } // Saniye
        public List<Anomaly> PotentialAnomalies { get; set; } = new List<Anomaly>();
        public bool IsFlashlightMode { get; set; } = false;
    }
}
