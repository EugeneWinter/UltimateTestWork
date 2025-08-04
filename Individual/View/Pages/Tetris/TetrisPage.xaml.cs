using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using WpfSolution.Core;
using WpfSolution.View.Pages.TestWork1;
using WpfSolution.View.Pages.TestWork10;
using WpfSolution.View.Pages.TestWork11;
using WpfSolution.View.Pages.TestWork12;
using WpfSolution.View.Pages.TestWork13;
using WpfSolution.View.Pages.TestWork14;
using WpfSolution.View.Pages.TestWork15;
using WpfSolution.View.Pages.TestWork16;
using WpfSolution.View.Pages.TestWork17;
using WpfSolution.View.Pages.TestWork2;
using WpfSolution.View.Pages.TestWork3;
using WpfSolution.View.Pages.TestWork4;
using WpfSolution.View.Pages.TestWork5;
using WpfSolution.View.Pages.TestWork6;
using WpfSolution.View.Pages.TestWork7;
using WpfSolution.View.Pages.TestWork8;
using WpfSolution.View.Pages.TestWork9;

namespace WpfSolution.View.Pages.Tetris
{
    public partial class TetrisPage : Page
    {
        private const int GridWidth = 10;
        private const int GridHeight = 20;
        private const int BlockSize = 30;
        private const int InitialSpeed = 500;
        private const int SpeedDecreasePerLevel = 50;
        private const int MinimumSpeed = 50;

        private int[,] gameGrid;
        private int currentX, currentY;
        private int[,] currentPiece;
        private int[,] nextPiece;
        private int score;
        private int highScore;
        private int level;
        private int linesCleared;
        private bool isPaused;
        private bool isGameOver;
        private Random random = new Random();
        private int currentPieceIndex;
        private int nextPieceIndex;
        private DateTime lastUpdate;
        private Dictionary<Point, Rectangle> blockRectangles = new Dictionary<Point, Rectangle>();
        private MediaPlayer soundPlayer = new MediaPlayer();
        private bool soundEnabled = true;
        private bool ghostPieceEnabled = true;
        private DispatcherTimer gameTimer = new DispatcherTimer();

        private readonly Brush[] pieceColors = {
            Brushes.Cyan,
            Brushes.Blue,
            Brushes.Orange,
            Brushes.Yellow,
            Brushes.Green,
            Brushes.Purple,
            Brushes.Red
        };

        private readonly int[][,] pieces = {
            new int[,] { {1,1,1,1} },
            new int[,] { {1,0,0}, {1,1,1} },
            new int[,] { {0,0,1}, {1,1,1} },
            new int[,] { {1,1}, {1,1} },
            new int[,] { {0,1,1}, {1,1,0} },
            new int[,] { {0,1,0}, {1,1,1} },
            new int[,] { {1,1,0}, {0,1,1} }
        };

        public TetrisPage()
        {
            InitializeComponent();

            RenderOptions.SetBitmapScalingMode(GameCanvas, BitmapScalingMode.NearestNeighbor);
            RenderOptions.SetEdgeMode(GameCanvas, EdgeMode.Aliased);

            gameTimer.Interval = TimeSpan.FromMilliseconds(16);
            gameTimer.Tick += GameLoop;

            this.Loaded += (s, e) => {
                gameTimer.Start();
                GameCanvas.Focus();
                LoadHighScore();
            };

            this.Unloaded += (s, e) => {
                gameTimer.Stop();
                SaveHighScore();
            };

            this.PreviewKeyDown += Page_PreviewKeyDown;

            GameCanvas.Width = GridWidth * BlockSize;
            GameCanvas.Height = GridHeight * BlockSize;
            NextPieceCanvas.Width = 4 * BlockSize;
            NextPieceCanvas.Height = 4 * BlockSize;

            InitializeGame();
        }

        private void LoadHighScore()
        {
            try
            {
                if (File.Exists("highscore.txt"))
                {
                    highScore = int.Parse(File.ReadAllText("highscore.txt"));
                    HighScoreText.Text = highScore.ToString();
                }
            }
            catch { }
        }

        private void SaveHighScore()
        {
            try
            {
                File.WriteAllText("highscore.txt", highScore.ToString());
            }
            catch { }
        }

        private void InitializeGame()
        {
            gameGrid = new int[GridWidth, GridHeight];
            score = 0;
            level = 1;
            linesCleared = 0;
            isPaused = true;
            isGameOver = false;
            blockRectangles.Clear();

            ScoreText.Text = "0";
            LevelText.Text = "1";
            LinesText.Text = "0";
            GameStatusText.Text = "";

            lastUpdate = DateTime.Now;

            currentPiece = null;
            nextPiece = null;
            currentPieceIndex = -1;
            nextPieceIndex = -1;

            DrawGrid();
            GenerateNextPiece();
            DrawNextPiece();
        }

        private void DrawGrid()
        {
            GameCanvas.Children.Clear();
            blockRectangles.Clear();

            for (int x = 0; x <= GridWidth; x++)
            {
                Line line = new Line
                {
                    X1 = x * BlockSize,
                    Y1 = 0,
                    X2 = x * BlockSize,
                    Y2 = GridHeight * BlockSize,
                    Stroke = Brushes.Gray,
                    StrokeThickness = 0.3
                };
                GameCanvas.Children.Add(line);
            }

            for (int y = 0; y <= GridHeight; y++)
            {
                Line line = new Line
                {
                    X1 = 0,
                    Y1 = y * BlockSize,
                    X2 = GridWidth * BlockSize,
                    Y2 = y * BlockSize,
                    Stroke = Brushes.Gray,
                    StrokeThickness = 0.3
                };
                GameCanvas.Children.Add(line);
            }
        }

        private void DrawPiece()
        {
            var keysToRemove = blockRectangles
                .Where(kvp => kvp.Value.Tag?.ToString() == "piece" || kvp.Value.Tag?.ToString() == "ghost")
                .Select(kvp => kvp.Key)
                .ToList();

            foreach (var key in keysToRemove)
            {
                blockRectangles.Remove(key);
            }

            var rectsToRemove = GameCanvas.Children
                .OfType<Rectangle>()
                .Where(r => r.Tag?.ToString() == "piece" || r.Tag?.ToString() == "ghost")
                .ToList();

            foreach (var rect in rectsToRemove)
            {
                GameCanvas.Children.Remove(rect);
            }

            if (currentPiece == null) return;

            if (ghostPieceEnabled)
            {
                int ghostY = currentY;
                while (!CheckCollision(0, ghostY + 1 - currentY))
                {
                    ghostY++;
                }

                for (int i = 0; i < currentPiece.GetLength(0); i++)
                {
                    for (int j = 0; j < currentPiece.GetLength(1); j++)
                    {
                        if (currentPiece[i, j] == 1)
                        {
                            var pos = new Point(currentX + j, ghostY + i);
                            if (pos.Y >= 0)
                            {
                                Rectangle ghostRect = new Rectangle
                                {
                                    Width = BlockSize - 1,
                                    Height = BlockSize - 1,
                                    Fill = Brushes.White,
                                    Opacity = 0.2,
                                    Tag = "ghost"
                                };
                                Canvas.SetLeft(ghostRect, pos.X * BlockSize);
                                Canvas.SetTop(ghostRect, pos.Y * BlockSize);
                                GameCanvas.Children.Add(ghostRect);
                                blockRectangles[pos] = ghostRect;
                            }
                        }
                    }
                }
            }
            for (int i = 0; i < currentPiece.GetLength(0); i++)
            {
                for (int j = 0; j < currentPiece.GetLength(1); j++)
                {
                    if (currentPiece[i, j] == 1)
                    {
                        var pos = new Point(currentX + j, currentY + i);
                        Rectangle rect = new Rectangle
                        {
                            Width = BlockSize - 1,
                            Height = BlockSize - 1,
                            Fill = pieceColors[currentPieceIndex],
                            Tag = "piece",
                            Effect = new DropShadowEffect
                            {
                                Color = Colors.Black,
                                Direction = 320,
                                ShadowDepth = 3,
                                Opacity = 0.5
                            }
                        };
                        Canvas.SetLeft(rect, pos.X * BlockSize);
                        Canvas.SetTop(rect, pos.Y * BlockSize);
                        GameCanvas.Children.Add(rect);
                        blockRectangles[pos] = rect;
                    }
                }
            }

            for (int x = 0; x < GridWidth; x++)
            {
                for (int y = 0; y < GridHeight; y++)
                {
                    if (gameGrid[x, y] > 0)
                    {
                        var pos = new Point(x, y);
                        if (!blockRectangles.ContainsKey(pos))
                        {
                            Rectangle rect = new Rectangle
                            {
                                Width = BlockSize - 1,
                                Height = BlockSize - 1,
                                Fill = pieceColors[gameGrid[x, y] - 1],
                                Tag = "fixed",
                                Effect = new DropShadowEffect
                                {
                                    Color = Colors.Black,
                                    Direction = 320,
                                    ShadowDepth = 3,
                                    Opacity = 0.5
                                }
                            };
                            Canvas.SetLeft(rect, pos.X * BlockSize);
                            Canvas.SetTop(rect, pos.Y * BlockSize);
                            GameCanvas.Children.Add(rect);
                            blockRectangles[pos] = rect;
                        }
                    }
                }
            }
        }

        private void DrawNextPiece()
        {
            NextPieceCanvas.Children.Clear();

            if (nextPiece == null) return;

            for (int i = 0; i < nextPiece.GetLength(0); i++)
            {
                for (int j = 0; j < nextPiece.GetLength(1); j++)
                {
                    if (nextPiece[i, j] == 1)
                    {
                        Rectangle rect = new Rectangle
                        {
                            Width = BlockSize - 1,
                            Height = BlockSize - 1,
                            Fill = pieceColors[nextPieceIndex],
                            Tag = "nextPiece",
                            Effect = new DropShadowEffect
                            {
                                Color = Colors.Black,
                                Direction = 320,
                                ShadowDepth = 3,
                                Opacity = 0.5
                            }
                        };

                        double left = (NextPieceCanvas.Width / 2) - (nextPiece.GetLength(1) * BlockSize / 2) + (j * BlockSize);
                        double top = (NextPieceCanvas.Height / 2) - (nextPiece.GetLength(0) * BlockSize / 2) + (i * BlockSize);

                        Canvas.SetLeft(rect, left);
                        Canvas.SetTop(rect, top);
                        NextPieceCanvas.Children.Add(rect);
                    }
                }
            }
        }

        private void GenerateNewPiece()
        {
            if (nextPiece != null)
            {
                currentPiece = nextPiece;
                currentPieceIndex = nextPieceIndex;
            }
            else
            {
                currentPieceIndex = random.Next(pieces.Length);
                currentPiece = pieces[currentPieceIndex];
            }

            currentX = GridWidth / 2 - currentPiece.GetLength(1) / 2;
            currentY = 0;

            if (CheckCollision())
            {
                GameOver();
                return;
            }

            GenerateNextPiece();
            DrawPiece();
            DrawNextPiece();
        }

        private void GenerateNextPiece()
        {
            nextPieceIndex = random.Next(pieces.Length);
            nextPiece = pieces[nextPieceIndex];
        }

        private bool CheckCollision(int offsetX = 0, int offsetY = 0)
        {
            for (int i = 0; i < currentPiece.GetLength(0); i++)
            {
                for (int j = 0; j < currentPiece.GetLength(1); j++)
                {
                    if (currentPiece[i, j] == 1)
                    {
                        int newX = currentX + j + offsetX;
                        int newY = currentY + i + offsetY;

                        if (newX < 0 || newX >= GridWidth || newY >= GridHeight)
                        {
                            return true;
                        }

                        if (newY >= 0 && gameGrid[newX, newY] > 0)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private void MergePiece()
        {
            var ghostRects = GameCanvas.Children
                .OfType<Rectangle>()
                .Where(r => r.Tag?.ToString() == "ghost")
                .ToList();

            foreach (var rect in ghostRects)
            {
                GameCanvas.Children.Remove(rect);
            }

            for (int i = 0; i < currentPiece.GetLength(0); i++)
            {
                for (int j = 0; j < currentPiece.GetLength(1); j++)
                {
                    if (currentPiece[i, j] == 1)
                    {
                        int x = currentX + j;
                        int y = currentY + i;

                        if (y >= 0)
                        {
                            gameGrid[x, y] = currentPieceIndex + 1;
                        }
                    }
                }
            }
        }

        private void ClearLines()
        {
            int linesToClear = 0;

            for (int y = GridHeight - 1; y >= 0; y--)
            {
                bool lineComplete = true;
                for (int x = 0; x < GridWidth; x++)
                {
                    if (gameGrid[x, y] == 0)
                    {
                        lineComplete = false;
                        break;
                    }
                }

                if (lineComplete)
                {
                    linesToClear++;
                    for (int x = 0; x < GridWidth; x++)
                    {
                        var pos = new Point(x, y);
                        if (blockRectangles.TryGetValue(pos, out var rect))
                        {
                            GameCanvas.Children.Remove(rect);
                            blockRectangles.Remove(pos);
                        }
                    }

                    for (int yy = y; yy > 0; yy--)
                    {
                        for (int x = 0; x < GridWidth; x++)
                        {
                            gameGrid[x, yy] = gameGrid[x, yy - 1];

                            var oldPos = new Point(x, yy - 1);
                            var newPos = new Point(x, yy);

                            if (blockRectangles.TryGetValue(oldPos, out var rect))
                            {
                                blockRectangles.Remove(oldPos);
                                blockRectangles[newPos] = rect;
                                Canvas.SetTop(rect, newPos.Y * BlockSize);
                            }
                        }
                    }

                    for (int x = 0; x < GridWidth; x++)
                    {
                        gameGrid[x, 0] = 0;
                    }

                    y++;
                }
            }

            if (linesToClear > 0)
            {
                PlaySound($"line{Math.Min(linesToClear, 4)}.wav");

                linesCleared += linesToClear;
                score += CalculateScore(linesToClear);
                level = linesCleared / 10 + 1;

                ScoreText.Text = score.ToString();
                LevelText.Text = level.ToString();
                LinesText.Text = linesCleared.ToString();

                var scoreAnimation = new DoubleAnimation
                {
                    To = 1.2,
                    Duration = TimeSpan.FromMilliseconds(100),
                    AutoReverse = true
                };
                ScoreText.BeginAnimation(ScaleTransform.ScaleXProperty, scoreAnimation);
                ScoreText.BeginAnimation(ScaleTransform.ScaleYProperty, scoreAnimation);

                DrawGrid();
                DrawPiece();
            }
        }

        private int CalculateScore(int lines)
        {
            switch (lines)
            {
                case 1: return 100 * level;
                case 2: return 300 * level;
                case 3: return 500 * level;
                case 4: return 800 * level;
                default: return 0;
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (isPaused || isGameOver) return;

            var now = DateTime.Now;
            if ((now - lastUpdate).TotalMilliseconds < Math.Max(MinimumSpeed, InitialSpeed - (level - 1) * SpeedDecreasePerLevel))
                return;

            lastUpdate = now;

            currentY++;

            if (CheckCollision())
            {
                currentY--;
                MergePiece();
                ClearLines();
                GenerateNewPiece();
                PlaySound("drop.wav");
            }

            DrawPiece();
        }

        private void RotatePiece()
        {
            int[,] rotated = new int[currentPiece.GetLength(1), currentPiece.GetLength(0)];

            for (int i = 0; i < currentPiece.GetLength(0); i++)
            {
                for (int j = 0; j < currentPiece.GetLength(1); j++)
                {
                    rotated[j, currentPiece.GetLength(0) - 1 - i] = currentPiece[i, j];
                }
            }

            int oldX = currentX;
            int oldY = currentY;
            int[,] oldPiece = currentPiece;

            currentPiece = rotated;

            if (CheckCollision())
            {
                for (int offset = 1; offset <= 2; offset++)
                {
                    currentX = oldX + offset;
                    if (!CheckCollision())
                    {
                        PlaySound("rotate.wav");
                        return;
                    }

                    currentX = oldX - offset;
                    if (!CheckCollision())
                    {
                        PlaySound("rotate.wav");
                        return;
                    }
                }

                currentPiece = oldPiece;
                currentX = oldX;
                currentY = oldY;
            }
            else
            {
                PlaySound("rotate.wav");
            }

            DrawPiece();
        }

        private void MovePiece(int direction)
        {
            currentX += direction;

            if (CheckCollision())
            {
                currentX -= direction;
            }
            else
            {
                PlaySound("move.wav");
            }

            DrawPiece();
        }

        private void DropPiece()
        {
            PlaySound("drop.wav");
            while (!CheckCollision())
            {
                currentY++;
            }

            currentY--;
            MergePiece();
            ClearLines();
            GenerateNewPiece();
            DrawPiece();
        }

        private void GameOver()
        {
            isGameOver = true;
            if (score > highScore)
            {
                highScore = score;
                HighScoreText.Text = highScore.ToString();
                PlaySound("highscore.wav");
            }
            else
            {
                PlaySound("gameover.wav");
            }

            GameStatusText.Text = "ИГРА ОКОНЧЕНА";
            PauseButton.IsEnabled = false;
            StartButton.IsEnabled = true;
        }

        private void PlaySound(string soundFile)
        {
            if (!soundEnabled) return;

            try
            {
                string soundPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", soundFile);
                soundPlayer.Open(new Uri(soundPath));
                soundPlayer.Play();
            }
            catch {  }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (isGameOver)
            {
                InitializeGame();
            }

            isPaused = false;
            GameStatusText.Text = "";
            lastUpdate = DateTime.Now;
            StartButton.IsEnabled = false;
            PauseButton.IsEnabled = true;
            GenerateNewPiece();
            GameCanvas.Focus();
        }

        private void PauseButton_Click(object sender, RoutedEventArgs e)
        {
            if (isPaused)
            {
                isPaused = false;
                GameStatusText.Text = "";
                lastUpdate = DateTime.Now;
                PauseButton.Content = "Пауза";
                GameCanvas.Focus();
            }
            else
            {
                isPaused = true;
                GameStatusText.Text = "ПАУЗА";
                PauseButton.Content = "Далее";
                PlaySound("pause.wav");
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            InitializeGame();
            StartButton.IsEnabled = true;
            PauseButton.IsEnabled = false;
            PauseButton.Content = "Пауза";
            GameCanvas.Focus();
        }

        private void Page_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (isGameOver || isPaused) return;

            switch (e.Key)
            {
                case Key.Left:
                    MovePiece(-1);
                    e.Handled = true;
                    break;
                case Key.Right:
                    MovePiece(1);
                    e.Handled = true;
                    break;
                case Key.Down:
                    currentY++;
                    if (CheckCollision())
                    {
                        currentY--;
                        MergePiece();
                        ClearLines();
                        GenerateNewPiece();
                    }
                    DrawPiece();
                    e.Handled = true;
                    break;
                case Key.Up:
                    RotatePiece();
                    e.Handled = true;
                    break;
                case Key.Space:
                    DropPiece();
                    e.Handled = true;
                    break;
                case Key.P:
                    PauseButton_Click(null, null);
                    e.Handled = true;
                    break;
            }
        }

        private void SoundCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            soundEnabled = SoundCheckBox.IsChecked ?? true;
        }

        private void GhostPieceCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            ghostPieceEnabled = GhostPieceCheckBox.IsChecked ?? true;
            if (!isPaused && !isGameOver)
            {
                DrawPiece();
            }
        }

        private void MenuToggleButton_Click(object sender, RoutedEventArgs e)
        {
            if (MenuBorder.Margin.Left < 0)
            {
                Storyboard menuSlideIn = (Storyboard)FindResource("MenuSlideIn");
                menuSlideIn.Begin(MenuBorder);
            }
            else
            {
                Storyboard menuSlideOut = (Storyboard)FindResource("MenuSlideOut");
                menuSlideOut.Begin(MenuBorder);
            }
        }

        private void BtnInfo_Click(object sender, RoutedEventArgs e)
        {
            InfoPopup.IsOpen = !InfoPopup.IsOpen;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void BtnHome_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TWChooser());
        }

        private void PracticalWork1_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser1());
        }
        private void PracticalWork2_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser2());
        }
        private void PracticalWork3_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser3());
        }
        private void PracticalWork4_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser4());
        }
        private void PracticalWork5_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser5());
        }
        private void PracticalWork6_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser6());
        }
        private void PracticalWork7_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser7());
        }
        private void PracticalWork8_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser8());
        }
        private void PracticalWork9_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser9());
        }
        private void PracticalWork10_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser10());
        }
        private void PracticalWork11_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser11());
        }
        private void PracticalWork12_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser12());
        }
        private void PracticalWork13_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser13());
        }
        private void PracticalWork14_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser14());
        }
        private void PracticalWork15_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser15());
        }
        private void PracticalWork16_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser16());
        }
        private void PracticalWork17_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TaskPageChooser17());
        }
        private void Tetris_Click(object sender, RoutedEventArgs e)
        {
            ConnectionCore.CoreFrame?.Navigate(new TetrisPage());
        }
    }
}