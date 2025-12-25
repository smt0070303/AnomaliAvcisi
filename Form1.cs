using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace AnomaliAvcisi
{
    public partial class Form1 : Form
    {
        private GameState _state = GameState.Menu;
        private int _currentLevelIndex = 0; // 1. Seviye ile başlar (Giriş Holü)
        private List<LevelDefinition> _levels;
        private LevelDefinition _currentLevel;
        private List<Anomaly> _activeAnomalies = new List<Anomaly>();
        
        private int _sanity = 100;
        private int _score = 0;
        private int _gameSeconds = 0; // 0 to 360
        private int _observationSecondsLeft = 0;
        private int _darkEffectSeconds = 0;
        
        private Image? _roomImage;
        private Image? _shadowImage;
        private Point _mousePos;
        private DateTime _lastClickTime = DateTime.MinValue;
        private bool _hintActive = false;
        private Anomaly? _hintedAnomaly = null;
        private DateTime _hintStartTime;

        public Form1()
        {
            InitializeComponent();
            _levels = LevelManager.GetLevels();
            typeof(Panel).InvokeMember("DoubleBuffered", 
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic, 
                null, pnlGameArea, new object[] { true });

            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
            
            uiTimer.Interval = 50;
            uiTimer.Tick += UiTimer_Tick;
            uiTimer.Start();

            LoadAssets();
        }

        private Image? _roomNormalImage;
        private Image? _roomAnomalyImage;
        private Image? _menuImage;
        private Image? _midnightImage;
        private Image? _cleansedImage;
        private Image? _victoryImage;
        private Image? _gameOverImage;
        private bool _debugMode = false; // Master Sürüm: Kapalı
        private int _levelCompleteSeconds = 0;
        private float _fadeAlpha = 0f; // Yumuşak geçiş için alpha

        private string GetAssetPath(string fileName)
        {
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            if (!File.Exists(path))
            {
                // Try project folder if running from bin
                path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../..", fileName);
            }
            return Path.GetFullPath(path);
        }

        private void LoadAssets()
        {
            try
            {
                string shadowPath = GetAssetPath("Assets/shadow.png");
                if (File.Exists(shadowPath)) _shadowImage = Image.FromFile(shadowPath);
                
                string menuPath = GetAssetPath("Assets/menu_cover.png");
                if (File.Exists(menuPath)) _menuImage = Image.FromFile(menuPath);

                string midnightPath = GetAssetPath("Assets/midnight.png");
                if (File.Exists(midnightPath)) _midnightImage = Image.FromFile(midnightPath);

                string cleansedPath = GetAssetPath("Assets/cleansed.png");
                if (File.Exists(cleansedPath)) _cleansedImage = Image.FromFile(cleansedPath);

                string victoryPath = GetAssetPath("Assets/victory.png");
                if (File.Exists(victoryPath)) _victoryImage = Image.FromFile(victoryPath);

                string gameoverPath = GetAssetPath("Assets/gameover.png");
                if (File.Exists(gameoverPath)) _gameOverImage = Image.FromFile(gameoverPath);

                // Initial background for menu
                if (_menuImage != null) _roomImage = _menuImage;
            }
            catch (Exception ex)
            {
                lblStatus.Text = "HATA: " + ex.Message;
            }
        }

        private void StartGame()
        {
            _currentLevelIndex = 0; 
            _score = 0;
            _sanity = 100;
            LoadLevel(_currentLevelIndex);
            btnStart.Enabled = false;
        }

        private void LoadLevel(int index)
        {
            if (index >= _levels.Count)
            {
                _state = GameState.GameOver; // Using GameState to show Victory
                _roomImage = _victoryImage;
                btnStart.Text = "Tekrar Oyna";
                btnStart.Enabled = true;
                lblStatus.Text = $"ZAFER! Toplam Puan: {_score}";
                return;
            }

            _currentLevel = _levels[index];
            _observationSecondsLeft = _currentLevel.ObservationTime;
            _gameSeconds = 0;
            _state = GameState.Observing;
            
            // Normal resmi yükle
            string bgPath = GetAssetPath(_currentLevel.BackgroundPath);
            if (File.Exists(bgPath)) _roomNormalImage = Image.FromFile(bgPath);
            
            // Anomalili resmi yükle
            string anomalyBgPath = GetAssetPath(_currentLevel.AnomalyBackgroundPath);
            if (File.Exists(anomalyBgPath)) _roomAnomalyImage = Image.FromFile(anomalyBgPath);

            _roomImage = _roomNormalImage; // Başlangıçta normal hali

            // Select random anomalies
            var random = new Random();
            _activeAnomalies = _currentLevel.PotentialAnomalies
                .OrderBy(x => random.Next())
                .ToList(); 

            foreach (var a in _activeAnomalies) a.IsFound = false;

            lblLevel.Text = $"SEVİYE: {_currentLevel.LevelNumber} - {_currentLevel.RoomName}";
            lblStatus.Text = "Hafızana kazı. Değişim başlıyor...";
            gameTimer.Start();
            btnHint.Enabled = false;
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            switch (_state)
            {
                case GameState.Observing:
                    _observationSecondsLeft--;
                    if (_observationSecondsLeft <= 0)
                    {
                        _state = GameState.Darkening;
                        _darkEffectSeconds = 5; // 5 saniyelik sinematik geçiş
                        _fadeAlpha = 0f;
                        lblStatus.Text = "Zaman dursun...";
                    }
                    break;

                case GameState.Darkening:
                    _darkEffectSeconds--;
                    if (_darkEffectSeconds == 1) // Son saniyede resim yavaşça belirmeye başlasın
                    {
                        _roomImage = _roomAnomalyImage ?? _roomNormalImage;
                    }

                    if (_darkEffectSeconds <= 0)
                    {
                        _state = GameState.Hunting;
                        lblStatus.Text = "ANOMALİLERİ MÜHÜRLE!";
                        btnHint.Enabled = true;
                        _fadeAlpha = 1.0f;
                    }
                    break;

                case GameState.Hunting:
                    _gameSeconds++;
                    if (_gameSeconds >= 360)
                    {
                        GameOver("Süre doldu! Varlıklar sizi ele geçirdi.");
                    }
                    break;
                case GameState.LevelComplete:
                    _levelCompleteSeconds--;
                    if (_levelCompleteSeconds <= 0)
                    {
                        _currentLevelIndex++;
                        LoadLevel(_currentLevelIndex);
                    }
                    break;
            }
        }

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            // Yumuşak geçiş (Fade-in) mantığı
            if (_state == GameState.Hunting && _fadeAlpha < 1.0f)
            {
                _fadeAlpha += 0.05f;
                if (_fadeAlpha > 1.0f) _fadeAlpha = 1.0f;
            }
            else if (_state == GameState.Darkening && _darkEffectSeconds == 1)
            {
                _fadeAlpha += 0.05f; // Son saniyede belirme hızı
            }

            UpdateUI();
            pnlGameArea.Invalidate();
        }

        private void UpdateUI()
        {
            pbSanity.Value = Math.Max(0, Math.Min(100, _sanity));
            lblSanity.Text = $"AKIL SAĞLIĞI: %{_sanity}";
            lblScore.Text = $"PUAN: {_score}";

            if (_state == GameState.Observing)
            {
                lblTime.Text = $"KALAN: {_observationSecondsLeft}s";
                lblLevel.Text = $"SEVİYE: {_currentLevel.LevelNumber} - {_currentLevel.RoomName}";
            }
            else if (_state == GameState.Hunting)
            {
                int hours = (_gameSeconds / 60);
                int minutes = (_gameSeconds % 60);
                lblTime.Text = $"{hours:D2}:{minutes:D2} AM";
                
                // 1/3 gibi sayacı buraya ekliyoruz
                int foundCount = _activeAnomalies.Count(a => a.IsFound);
                lblLevel.Text = $"SEVİYE: {_currentLevel.LevelNumber} [{foundCount}/{_activeAnomalies.Count}]";
            }

            if (_sanity < 20)
            {
                lblSanity.ForeColor = Color.Red;
                // Cursor shake logic could go here
            }
            else
            {
                lblSanity.ForeColor = Color.LightCoral;
            }

            if (_hintActive && (DateTime.Now - _hintStartTime).TotalSeconds > 2)
            {
                _hintActive = false;
                _hintedAnomaly = null;
            }

            // UI feedback for low sanity
            if (_sanity < 50)
            {
                lblStatus.ForeColor = Color.OrangeRed;
            }
            else
            {
                lblStatus.ForeColor = Color.White;
            }
        }

        private void GameOver(string message)
        {
            gameTimer.Stop();
            _state = GameState.GameOver;
            _roomImage = _gameOverImage;
            lblStatus.Text = $"{message} | Puan: {_score}";
            btnStart.Text = "Tekrar Oyna";
            btnStart.Enabled = true;
        }

        private void pnlGameArea_MouseDown(object sender, MouseEventArgs e)
        {
            // Debug için koordinatları yazdır (Hotspot belirlemek için kullanın)
            if (_debugMode)
            {
                Console.WriteLine($"Tıklanan Koordinat: X={e.X}, Y={e.Y}");
                lblStatus.Text = $"DEBUG: X={e.X}, Y={e.Y}";
            }

            if (_state != GameState.Hunting) return;
            
            // Cooldown check (0.5s)
            if ((DateTime.Now - _lastClickTime).TotalMilliseconds < 500) return;
            _lastClickTime = DateTime.Now;

            bool foundAny = false;
            
            // Koordinat Ölçekleme Düzeltmesi:
            // e.Location (Panel koordinatı) -> Resim koordinatına (Image coordinates) çevrilmeli 
            // VEYA hotspotlar panel boyutuna göre dinamik hesaplanmalı.
            // En güvenli yol: Hotspot.Contains'i doğrudan panel üzerindeki e.Location ile yapmak.
            
            foreach (var anomaly in _activeAnomalies.Where(a => !a.IsFound))
            {
                if (anomaly.Hotspot.Contains(e.Location))
                {
                    anomaly.IsFound = true;
                    ProcessCorrectClick(anomaly);
                    foundAny = true;
                    break;
                }
            }

            if (!foundAny)
            {
                ProcessWrongClick();
            }

            // Check if all found
            if (_activeAnomalies.All(a => a.IsFound))
            {
                _state = GameState.LevelComplete;
                _levelCompleteSeconds = 3; // 3 saniye bekle
                lblStatus.Text = "ODA ARINDİRİLDİ. GÜVENLİ...";
                System.Media.SystemSounds.Exclamation.Play();
            }
        }

        private void ProcessCorrectClick(Anomaly a)
        {
            // Dokümandaki Puanlama: Eksik/Moved: 150, Mimari: 200, Varlık: 300
            int points = a.Type switch
            {
                AnomalyType.Missing => 150,
                AnomalyType.Moved => 150,
                AnomalyType.Architectural => 200,
                AnomalyType.Entity => 300,
                _ => 150
            };
            _score += points;
            lblStatus.Text = $"MÜHÜRLENDİ! {a.Description}";
            System.Media.SystemSounds.Asterisk.Play(); // Başarı sesi simülasyonu
        }

        private void ProcessWrongClick()
        {
            _sanity -= 15;
            lblStatus.Text = "YANLIŞ TIKLAMA! Akıl sağlığın azalıyor...";
            
            // Screen Shake
            ShakeScreen();
            System.Media.SystemSounds.Hand.Play(); // Kalp atışı yerine hata sesi

            if (_sanity <= 0)
            {
                GameOver("Zihniniz karanlığa yenik düştü...");
            }
        }

        private void ShakeScreen()
        {
            var originalLoc = this.Location;
            var rnd = new Random();
            for (int i = 0; i < 5; i++)
            {
                this.Location = new Point(originalLoc.X + rnd.Next(-10, 11), originalLoc.Y + rnd.Next(-10, 11));
                Thread.Sleep(20);
            }
            this.Location = originalLoc;
        }

        private void UseHint()
        {
            if (_hintActive || _state != GameState.Hunting) return;
            
            var missing = _activeAnomalies.Where(a => !a.IsFound).ToList();
            if (missing.Count > 0)
            {
                _score -= 200;
                _hintActive = true;
                _hintStartTime = DateTime.Now;
                _hintedAnomaly = missing[new Random().Next(missing.Count)];
                btnHint.Enabled = false;
            }
        }

        private void pnlGameArea_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(10, 10, 15)); // Dark blue-ish gray background

            if (_state == GameState.GameOver)
            {
                if (_roomImage != null)
                {
                    g.DrawImage(_roomImage, 0, 0, pnlGameArea.Width, pnlGameArea.Height);
                }
                else
                {
                    g.Clear(Color.Black);
                }

                // Puanı ekrana bas (Sinematik)
                using var font = new Font("Segoe UI Semibold", 22);
                string scoreText = $"TOPLAM SKOR: {_score}";
                var size = g.MeasureString(scoreText, font);
                
                // Gölge
                g.DrawString(scoreText, font, Brushes.Black, (pnlGameArea.Width - size.Width) / 2 + 2, (pnlGameArea.Height - 100) + 2);
                // Asıl yazı
                g.DrawString(scoreText, font, Brushes.Gold, (pnlGameArea.Width - size.Width) / 2, (pnlGameArea.Height - 100));
                
                return;
            }

            if (_state == GameState.LevelComplete)
            {
                if (_cleansedImage != null)
                {
                    g.DrawImage(_cleansedImage, 0, 0, pnlGameArea.Width, pnlGameArea.Height);
                }
                else
                {
                    g.Clear(Color.Black);
                    using var font = new Font("Segoe UI Semibold", 28);
                    string text = "ODA ARINDIRILDI\nYENİ BÖLGEYE GEÇİLİYOR...";
                    var size = g.MeasureString(text, font);
                    g.DrawString(text, font, Brushes.Gold, (pnlGameArea.Width - size.Width) / 2, (pnlGameArea.Height - size.Height) / 2);
                }
                return;
            }

            if (_state == GameState.Darkening)
            {
                if (_darkEffectSeconds >= 5) // 1. Aşama: Tam Karanlık
                {
                    g.Clear(Color.Black);
                }
                else if (_darkEffectSeconds >= 2) // 2. Aşama: Gece Yarısı Görseli
                {
                    if (_midnightImage != null)
                        g.DrawImage(_midnightImage, 0, 0, pnlGameArea.Width, pnlGameArea.Height);
                    else
                        g.Clear(Color.Black);
                }
                else // 3. Aşama: Karanlıktan Resme Yumuşak Geçiş (Fade)
                {
                    g.Clear(Color.Black);
                    if (_roomImage != null)
                    {
                        var cm = new ColorMatrix { Matrix33 = _fadeAlpha };
                        var ia = new ImageAttributes();
                        ia.SetColorMatrix(cm);
                        g.DrawImage(_roomImage, new Rectangle(0, 0, pnlGameArea.Width, pnlGameArea.Height), 
                            0, 0, _roomImage.Width, _roomImage.Height, GraphicsUnit.Pixel, ia);
                    }
                }
                return;
            }

            if (_roomImage == null) 
            {
                if (_state != GameState.Menu)
                {
                    using var font = new Font("Segoe UI", 12);
                    g.DrawString("Oda yükleniyor veya resim bulunamadı...\n" + _currentLevel?.BackgroundPath, 
                        font, Brushes.Gray, 50, 50);
                }
                else if (_menuImage != null)
                {
                    g.DrawImage(_menuImage, 0, 0, pnlGameArea.Width, pnlGameArea.Height);
                }
                return;
            }

            // Normal oyun çizimi (Alpha ile)
            if (_state == GameState.Hunting)
            {
                var cm = new ColorMatrix { Matrix33 = _fadeAlpha };
                var ia = new ImageAttributes();
                ia.SetColorMatrix(cm);
                g.DrawImage(_roomImage, new Rectangle(0, 0, pnlGameArea.Width, pnlGameArea.Height), 
                    0, 0, _roomImage.Width, _roomImage.Height, GraphicsUnit.Pixel, ia);
            }
            else
            {
                g.DrawImage(_roomImage, 0, 0, pnlGameArea.Width, pnlGameArea.Height);
            }

            // DEBUG: Hotspotları göster
            if (_debugMode && _state == GameState.Hunting)
            {
                foreach (var a in _activeAnomalies.Where(x => !x.IsFound))
                {
                    using var p = new Pen(Color.Lime, 2);
                    g.DrawRectangle(p, a.Hotspot);
                    g.DrawString(a.Description, DefaultFont, Brushes.Lime, a.Hotspot.X, a.Hotspot.Y - 15);
                }
            }

            if (_state == GameState.Hunting)
            {
                // Bulunanları görsel olarak işaretle (Mavi mühür halkası)
                // Bulunanları görsel olarak işaretle (Mavi mühür halkası)
                foreach (var a in _activeAnomalies.Where(x => x.IsFound))
                {
                    using (var p = new Pen(Color.FromArgb(150, Color.Cyan), 3))
                    {
                        g.DrawEllipse(p, a.Hotspot);
                        // Hafif bir parlama efekti
                        using (var b = new SolidBrush(Color.FromArgb(40, Color.Cyan)))
                        {
                            g.FillEllipse(b, a.Hotspot);
                        }
                    }
                }

                // Flashlight effect for level 5 or general atmosphere
                if (_currentLevel != null && (_currentLevel.IsFlashlightMode || _sanity < 40))
                {
                    ApplyVignette(g);
                }
#if DEBUG
                // Hint highlight
                if (_hintActive && _hintedAnomaly != null)
                {
                    using var pen = new Pen(Color.FromArgb(180, Color.Gold), 4);
                    pen.DashStyle = DashStyle.Dash;
                    g.DrawEllipse(pen, _hintedAnomaly.Hotspot);
                }
#endif
            }
            
            // Blur effect for low sanity
            if (_sanity < 20)
            {
                // Simple motion blur / shake
                var random = new Random();
                int dx = random.Next(-5, 6);
                int dy = random.Next(-5, 6);
                pnlGameArea.Location = new Point(dx, dy);
            }
            else
            {
                pnlGameArea.Location = new Point(0, 0);
            }
        }

        private void DrawAnomalyEffect(Graphics g, Anomaly a)
        {
            if (a.IsFound) return; // Mühürlenenler artık efekt göstermez

            switch (a.Type)
            {
                // Artık resim AI ile bütünleşik olduğu için burası sadece 
                // extra efektler (gölge titremesi vs) için kullanılabilir.
                case AnomalyType.Entity:
                    if (_shadowImage != null)
                    {
                        var cm = new ColorMatrix { Matrix33 = 0.4f };
                        var ia = new ImageAttributes();
                        ia.SetColorMatrix(cm);
                        g.DrawImage(_shadowImage, a.Hotspot, 0, 0, _shadowImage.Width, _shadowImage.Height, GraphicsUnit.Pixel, ia);
                    }
                    break;
            }
        }

        private void ApplyVignette(Graphics g)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(_mousePos.X - 200, _mousePos.Y - 200, 400, 400);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterPoint = new PointF(_mousePos.X, _mousePos.Y);
                    brush.CenterColor = Color.Transparent;
                    brush.SurroundColors = new Color[] { Color.Black };
                    
                    // Fill everything outside the hole? Actually it's easier to fill the whole rect with this.
                    // But we want it to be black outside.
                    Region r = new Region(pnlGameArea.ClientRectangle);
                    r.Exclude(path);
                    g.FillRegion(Brushes.Black, r);
                    
                    // Draw the gradient to smooth the edge
                    g.FillPath(brush, path);
                }
            }
        }

        private void pnlGameArea_MouseMove(object sender, MouseEventArgs e)
        {
            _mousePos = e.Location;
        }
    }
}
