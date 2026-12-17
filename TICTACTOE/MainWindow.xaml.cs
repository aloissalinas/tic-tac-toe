using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace TICTACTOE
{
    public partial class MainWindow : Window
    {
        // AUDIO SYSTEM 
        private readonly MediaPlayer backgroundPlayer = new();
        private readonly MediaPlayer sfxPlayer = new();

        // Music state tracking
        private bool isGameMusicActive = false;
        private double gameMusicPosition = 0;
        private bool isFading = false;

        // VARIABLES
        private string p1Name = "Player 1";
        private string p2Name = "Player 2";
        private readonly char p1Icon = 'X';
        private readonly char p2Icon = 'O';
        private string? p1IconPath;
        private string? p2IconPath;
        private string? selectedIconPath;
        private bool isSelectingP1 = true;
        private int p1Score = 0;
        private int p2Score = 0;
        private int currentRound = 1;
        private readonly char[] board = new char[9];
        private bool isP1Turn = true;
        private bool vsAi = false;
        private bool lastNotifyWasSetupWarning = false;
        private readonly Random rng = new();

        public MainWindow()
        {
            InitializeComponent();
            InitializeAudio();
        }

        private static BitmapImage? ToImageSource(Uri uri)
        {
            try { return new BitmapImage(uri); }
            catch { return null; }
        }

      
        private void InitializeAudio()
        {
            backgroundPlayer.Volume = 0.3f;
            backgroundPlayer.MediaEnded += BackgroundPlayer_MediaEnded;
            sfxPlayer.Volume = 0.9f;
            PlayHeroMusic();
        }

        private void BackgroundPlayer_MediaEnded(object? sender, EventArgs e)
        {
            
            if (backgroundPlayer.Source != null)
            {
                backgroundPlayer.Position = TimeSpan.Zero;
                backgroundPlayer.Play();
            }
        }

        // HERO MUSIC 
        private void PlayHeroMusic()
        {
            isGameMusicActive = false;
            LoadAndPlayMusic("background1.mp3", 0.3f);
        }

        // GAME MUSIC 
        private async Task PlayGameMusicAsync()
        {
            isGameMusicActive = true;
            gameMusicPosition = 0;

           
            await FadeVolumeAsync(backgroundPlayer.Volume, 0.0f, 1000);

          
            LoadAndPlayMusic("background2.mp3", 0.15f);
        }

        
        public async Task SoftPauseMusicAsync()
        {
            if (!isGameMusicActive || isFading) return;

            isFading = true;
            gameMusicPosition = backgroundPlayer.Position.TotalSeconds; 

            
            await FadeVolumeAsync(backgroundPlayer.Volume, 0.02f, 800);
            isFading = false;
        }

        
        public async Task ResumeMusicAsync()
        {
            if (!isGameMusicActive || isFading) return;

            isFading = true;

            
            backgroundPlayer.Position = TimeSpan.FromSeconds(gameMusicPosition);
            await FadeVolumeAsync(0.02f, 0.15f, 1200);

            isFading = false;
        }

        
        private async Task FadeVolumeAsync(double startVolume, float targetVolume, int durationMs)
        {
            int steps = 30;
            int stepMs = durationMs / steps;

            float volumeStep = ((float)targetVolume - (float)startVolume) / steps;

            for (int i = 0; i <= steps; i++)
            {
                backgroundPlayer.Volume = (float)(startVolume + (volumeStep * i));
                await Task.Delay(stepMs);
            }

            backgroundPlayer.Volume = targetVolume;
        }

        
        private void LoadAndPlayMusic(string filename, float volume)
        {
            try
            {
                backgroundPlayer.Stop();
                backgroundPlayer.Close();

                string audioPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Audio", filename);
                if (File.Exists(audioPath))
                {
                    backgroundPlayer.Open(new Uri(audioPath));
                    backgroundPlayer.Volume = volume;
                    backgroundPlayer.Position = TimeSpan.Zero;
                    backgroundPlayer.Play();
                }
            }
            catch { }
        }

        private void PlaySoundEffect(string filename)
        {
            try
            {
                string audioPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Audio", filename);
                if (File.Exists(audioPath))
                {
                    sfxPlayer.Open(new Uri(audioPath));
                    sfxPlayer.Play();
                }
            }
            catch { }
        }

        //  NAVIGATION 
        private void SwitchTo(FrameworkElement target)
        {
            MainMenuGrid.Visibility =
            SetupGrid.Visibility =
            GameGrid.Visibility =
            AboutGrid.Visibility =
            HelpGrid.Visibility =
            NotifyGrid.Visibility =
            ScoreboardGrid.Visibility = Visibility.Collapsed;
            target.Visibility = Visibility.Visible;
        }

        private void ShowSetup(object s, RoutedEventArgs e)
        {
            PlaySoundEffect("buttons.wav");
            SwitchTo(SetupGrid);
            isSelectingP1 = true;
            SetupTitle.Text = "MATCH SETUP: PLAYER 1";
            EnterPlayerBtn.Content = "ENTER PLAYER 1";
            PlayerNameTxt.Text = "";
            selectedIconPath = null;
            ModePanel.Visibility = Visibility.Visible;
        }

        private void SetNotifyOkVisibility(Visibility v)
        {
            if (this.FindName("NotifyOkBtn") is Button okBtn)
                okBtn.Visibility = v;
        }

        private void ShowHelp(object s, RoutedEventArgs e)
        {
            PlaySoundEffect("buttons.wav");
            SwitchTo(HelpGrid);
        }

        private void ShowAbout(object s, RoutedEventArgs e)
        {
            PlaySoundEffect("buttons.wav");
            SwitchTo(AboutGrid);
        }

        private void BackToMenu(object s, RoutedEventArgs e)
        {
            PlaySoundEffect("buttons.wav");
            SwitchTo(MainMenuGrid);
            PlayHeroMusic();
        }

        private void ExitGame(object s, RoutedEventArgs e) => Close();

        // SETUP 
        private void SelectIcon_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string path)
            {
                selectedIconPath = path;

                if (btn.Parent is Panel parent)
                {
                    foreach (Button b in parent.Children.OfType<Button>())
                    {
                        b.BorderThickness = new Thickness(0);
                        b.Effect = null;
                    }
                }

                btn.Effect = new DropShadowEffect
                {
                    Color = Color.FromRgb(250, 204, 21),
                    BlurRadius = 16,
                    ShadowDepth = 0,
                    Opacity = 0.9f
                };

                PlaySoundEffect("buttons.wav");
            }
        }

        private async void EnterPlayer_Click(object sender, RoutedEventArgs e)
        {
            PlaySoundEffect("buttons.wav");
            if (string.IsNullOrWhiteSpace(PlayerNameTxt.Text) || selectedIconPath == null)
            {
                NotifyText.Text = "Name and Icon is Required";
                NextRoundBtn.Visibility = Visibility.Collapsed;
                NotifyQuitBtn.Visibility = Visibility.Collapsed;
                SetNotifyOkVisibility(Visibility.Visible);
                lastNotifyWasSetupWarning = true;
                NotifyGrid.Visibility = Visibility.Visible;
                return;
            }

            if (isSelectingP1)
            {
                p1Name = PlayerNameTxt.Text.ToUpper();
                p1IconPath = selectedIconPath;
                vsAi = ModeBox.SelectedIndex == 1;

                if (vsAi)
                {
                    p2Name = "COMPUTER";
                    var allIcons = new[]
                    {
                        "pack://application:,,,/Assets/JOY.png","pack://application:,,,/Assets/ANGER.png",
                        "pack://application:,,,/Assets/SADNESS.png","pack://application:,,,/Assets/FEAR.png",
                        "pack://application:,,,/Assets/DISGUST.png","pack://application:,,,/Assets/ENVY.png",
                        "pack://application:,,,/Assets/ENNUI.png","pack://application:,,,/Assets/ANXIETY.png",
                        "pack://application:,,,/Assets/EMB.png"
                    };
                    var available = allIcons.Where(i => i != p1IconPath).ToArray();
                    p2IconPath = available[rng.Next(available.Length)];
                    await StartGameAfterSetupAsync();
                    return;
                }

                isSelectingP1 = false;
                SetupTitle.Text = "MATCH SETUP: PLAYER 2";
                EnterPlayerBtn.Content = "START MATCH";
                PlayerNameTxt.Text = "";
                selectedIconPath = null;
                ModePanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                p2Name = PlayerNameTxt.Text.ToUpper();
                p2IconPath = selectedIconPath;
                await StartGameAfterSetupAsync();
            }
        }

        private async Task StartGameAfterSetupAsync()
        {
            p1Score = 0; p2Score = 0; currentRound = 1;
            PlaySoundEffect("start.mp3");
            await Task.Delay(2000);

            
            await PlayGameMusicAsync();

            SwitchTo(GameGrid);
            ResetBoard();
        }

        //  GAME LOGIC 
        private async void Btn_Click(object s, RoutedEventArgs e)
        {
            PlaySoundEffect("buttons.wav");
            if (s is not Button b || b.Tag == null) return;
            if (!int.TryParse(b.Tag.ToString(), out int idx)) return;
            if (board[idx] != '\0') return;

            ExecuteMove(idx, b, isP1Turn ? p1Icon : p2Icon);
            if (await CheckGameState()) return;

            isP1Turn = !isP1Turn;
            if (vsAi && !isP1Turn)
                await TriggerAiMove();
        }

        private void ExecuteMove(int i, Button b, char icon)
        {
            board[i] = icon;
            var path = icon == p1Icon ? p1IconPath : p2IconPath;

            if (!string.IsNullOrEmpty(path) && Uri.TryCreate(path, UriKind.RelativeOrAbsolute, out var uri))
            {
                var source = ToImageSource(uri);
                if (source != null)
                {
                    var image = new Image
                    {
                        Source = source,
                        Width = 80,
                        Height = 80,
                        RenderTransformOrigin = new Point(0.5, 0.5)
                    };

                    if (this.Resources["PopInAnimation"] is Storyboard sb)
                    {
                        image.RenderTransform = new ScaleTransform(0, 0);
                        Storyboard.SetTarget(sb, image);
                        sb.Begin();
                    }
                    b.Content = image;
                    b.IsEnabled = false;
                    return;
                }
            }

            b.Content = icon;
            b.Foreground = new SolidColorBrush(icon == p1Icon
                ? Color.FromRgb(56, 189, 248) : Color.FromRgb(250, 204, 21));
            b.IsEnabled = false;
        }

        private async Task TriggerAiMove()
        {
            var freeSlots = Enumerable.Range(0, 9).Where(x => board[x] == '\0').ToList();
            if (freeSlots.Count == 0) return;

            var move = freeSlots[rng.Next(freeSlots.Count)];
            foreach (Button b in ButtonGrid.Children)
            {
                if (b.Tag?.ToString() == move.ToString())
                {
                    ExecuteMove(move, b, p2Icon);
                    break;
                }
            }
            if (!await CheckGameState())
                isP1Turn = true;
        }

        private void UpdateRoundDisplay() => RoundLabel.Text = $"ROUND {currentRound} / 5";
        private void UpdateScoreDisplay() => ScoreLabel.Text = $"{p1Name}: {p1Score} | {p2Name}: {p2Score}";

        private void ResetBoard()
        {
            HideAllVictoryLines();
            Array.Clear(board, 0, 9);
            isP1Turn = true;
            UpdateRoundDisplay();
            UpdateScoreDisplay();

            foreach (Button b in ButtonGrid.Children)
            {
                b.Content = ""; b.IsEnabled = true;
            }
        }

        private void ShowRoundEnd(string msg)
        {
            NotifyText.Text = msg;
            NotifyGrid.Visibility = Visibility.Visible;
        }

        private async Task<bool> CheckGameState()
        {
            var winLines = new[,]
            {
                {0,1,2}, {3,4,5}, {6,7,8}, {0,3,6}, {1,4,7}, {2,5,8}, {0,4,8}, {2,4,6}
            };

            for (int i = 0; i < 8; i++)
            {
                if (board[winLines[i, 0]] != '\0' &&
                    board[winLines[i, 0]] == board[winLines[i, 1]] &&
                    board[winLines[i, 1]] == board[winLines[i, 2]])
                {
                    var winner = board[winLines[i, 0]] == p1Icon ? p1Name : p2Name;
                    if (winner == p1Name) p1Score++; else p2Score++;
                    UpdateScoreDisplay();
                    PlaySoundEffect("win.wav");

                    await Task.Delay(100);                 
                    PlaySoundEffect("win.wav");            
                    await AnimateVictoryLine(i);           
                    await Task.Delay(400);

                    if (currentRound >= 5)
                        ShowChampionshipScoreboard();
                    else
                        ShowRoundEnd(winner + " WINS!");

                    return true;
                }
            }

            if (board.All(c => c != '\0'))
            {
                PlaySoundEffect("draw.wav");
                await Task.Delay(400);
                HideAllVictoryLines();
                await SoftPauseMusicAsync();

                if (currentRound >= 5)
                    ShowChampionshipScoreboard();
                else
                {
                    await Task.Delay(300);
                    ShowRoundEnd("DRAW!");
                }
                return true;
            }

            return false;
        }

        private static async Task PulseLine(Line line)
        {
            for (int i = 0; i < 3; i++)
            {
                var scalePulse = new ScaleTransform();
                line.RenderTransform = scalePulse;

                var pulseAnimX = new DoubleAnimation(1.0, 1.3, TimeSpan.FromMilliseconds(200))
                {
                    AutoReverse = true
                };
                var pulseAnimY = new DoubleAnimation(1.0, 1.3, TimeSpan.FromMilliseconds(200))
                {
                    AutoReverse = true
                };

                var storyboard = new Storyboard();
                Storyboard.SetTarget(pulseAnimX, scalePulse);
                Storyboard.SetTarget(pulseAnimY, scalePulse);
                Storyboard.SetTargetProperty(pulseAnimX, new PropertyPath("ScaleX"));
                Storyboard.SetTargetProperty(pulseAnimY, new PropertyPath("ScaleY"));
                storyboard.Children.Add(pulseAnimX);
                storyboard.Children.Add(pulseAnimY);
                storyboard.Begin();

                await Task.Delay(400);
            }
        }

        private async Task AnimateVictoryLine(int index)
        {
            if (index < 0 || index > 7) return;
            HideAllVictoryLines();

            string lineName = $"Line{index + 1}";
            if (this.FindName(lineName) is not Line line) return;

            // YELLOW GLOW EFFECT
            line.Effect = new DropShadowEffect
            {
                Color = Colors.Yellow,
                Direction = 0,
                ShadowDepth = 0,
                BlurRadius = 15,
                Opacity = 0.8
            };

           
            line.Stroke = Brushes.Yellow;
            line.StrokeThickness = 18;
            line.StrokeStartLineCap = PenLineCap.Round;
            line.StrokeEndLineCap = PenLineCap.Round;
            line.StrokeLineJoin = PenLineJoin.Round;
            line.SnapsToDevicePixels = true;
            line.UseLayoutRounding = true;

            // DIRECTIONAL ANIMATION
            var duration = TimeSpan.FromMilliseconds(700);
            var ease = new QuadraticEase { EasingMode = EasingMode.EaseOut };

            DoubleAnimation? scaleAnimX = null;
            DoubleAnimation? scaleAnimY = null;

            if (index >= 0 && index <= 2) // HORIZONTAL
            {
                line.RenderTransformOrigin = new Point(0, 0.5);
                line.RenderTransform = new ScaleTransform(0.01, 1);
                scaleAnimX = new DoubleAnimation(0.01, 1, duration) { EasingFunction = ease };
            }
            else if (index >= 3 && index <= 5) // VERTICAL
            {
                line.RenderTransformOrigin = new Point(0.5, 1);
                line.RenderTransform = new ScaleTransform(1, 0.01);
                scaleAnimY = new DoubleAnimation(0.01, 1, duration) { EasingFunction = ease };
            }
            else if (index == 6) // DIAGONAL ↘
            {
                line.RenderTransformOrigin = new Point(0, 0);
                line.RenderTransform = new ScaleTransform(0.01, 0.01);
                scaleAnimX = new DoubleAnimation(0.01, 1, duration) { EasingFunction = ease };
                scaleAnimY = new DoubleAnimation(0.01, 1, duration) { EasingFunction = ease };
            }
            else if (index == 7) // DIAGONAL ↗
            {
                line.RenderTransformOrigin = new Point(1, 0);
                line.RenderTransform = new ScaleTransform(0.01, 0.01);
                scaleAnimX = new DoubleAnimation(0.01, 1, duration) { EasingFunction = ease };
                scaleAnimY = new DoubleAnimation(0.01, 1, duration) { EasingFunction = ease };
            }

            
            var opacityAnim = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(200)) { EasingFunction = ease };
            var strokeAnim = new DoubleAnimation(0, 18, duration) { EasingFunction = ease };

            line.BeginAnimation(UIElement.OpacityProperty, opacityAnim);
            line.BeginAnimation(Shape.StrokeThicknessProperty, strokeAnim);

            if (line.RenderTransform is ScaleTransform st)
            {
                if (scaleAnimX != null) st.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimX);
                if (scaleAnimY != null) st.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimY);
            }

            await Task.Delay((int)duration.TotalMilliseconds + 300);
        }

        private void HideAllVictoryLines()
        {
            foreach (Line line in VictoryLineCanvas.Children.OfType<Line>())
            {
                line.BeginAnimation(UIElement.OpacityProperty, null);
                if (line.RenderTransform is ScaleTransform scale)
                {
                    scale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                    scale.BeginAnimation(ScaleTransform.ScaleYProperty, null);
                }
                line.Opacity = 0;
                line.Effect = null;                    
                line.StrokeThickness = 16;
                line.Stroke = new SolidColorBrush(Color.FromRgb(250, 204, 21)); 
                line.RenderTransform = null;
            }
        }

        private async void NextRound(object s, RoutedEventArgs e)
        {
            PlaySoundEffect("buttons.wav");

            if (currentRound < 5)
            {
                currentRound++;
                await ResumeMusicAsync();
                ResetBoard();
                NotifyGrid.Visibility = Visibility.Collapsed;
                NextRoundBtn.Visibility = Visibility.Visible;
                NotifyQuitBtn.Visibility = Visibility.Visible;
                SetNotifyOkVisibility(Visibility.Collapsed);
            }
            else
            {
                ShowChampionshipScoreboard();
            }
        }

        private async void HideNotification(object s, RoutedEventArgs e)
        {
            NotifyGrid.Visibility = Visibility.Collapsed;
            NextRoundBtn.Visibility = Visibility.Visible;
            NotifyQuitBtn.Visibility = Visibility.Visible;
            SetNotifyOkVisibility(Visibility.Collapsed);
            PlaySoundEffect("buttons.wav");

            if (lastNotifyWasSetupWarning)
            {
                SwitchTo(SetupGrid);
                PlayerNameTxt.Focus();
                lastNotifyWasSetupWarning = false;
            }
            else
            {
                await ResumeMusicAsync();
            }
        }

        private void ShowChampionshipScoreboard()
        {
            var champion = p1Score > p2Score ? p1Name : p2Name;
            var championIconPath = p1Score > p2Score ? p1IconPath : p2IconPath;

            ChampionTitle.Text = p1Score != p2Score ? "OVERALL CHAMPION!" : "MATCH DRAW!";
            ChampionName.Text = champion;

            ChampionIcon.Source = null;
            if (!string.IsNullOrEmpty(championIconPath))
            {
                try
                {
                    if (Uri.TryCreate(championIconPath, UriKind.RelativeOrAbsolute, out var uri))
                    {
                        var source = ToImageSource(uri);
                        if (source != null)
                            ChampionIcon.Source = source;
                    }
                }
                catch { }
            }

            FinalScore.Text = $"FINAL SCORE: {p1Name} {p1Score} - {p2Score} {p2Name}";
            NotifyGrid.Visibility = Visibility.Collapsed;
            ScoreboardGrid.Visibility = Visibility.Visible;
        }

        private async void StartNewMatch(object sender, RoutedEventArgs e)
        {
            PlaySoundEffect("start.mp3");

            
            await SoftPauseMusicAsync();
            await Task.Delay(500);

            
            p1Score = 0; p2Score = 0; currentRound = 1; isP1Turn = true;
            ScoreboardGrid.Visibility = Visibility.Collapsed;

          
            await PlayGameMusicAsync();

            SwitchTo(GameGrid);
            ResetBoard();
        }
    }
}