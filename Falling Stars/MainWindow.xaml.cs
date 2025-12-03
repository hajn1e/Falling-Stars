using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Falling_Stars
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer = new DispatcherTimer();
        private Random random = new Random();
        private int score = 0;
        private int lifes = 3;

        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromMilliseconds(16);
            timer.Tick += GameLoop;
            timer.Start();
            
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            // Véletlen dobjunk le egy csillagot
            if (random.NextDouble() < 0.05)
            {
                SpawnStar();
            }

            //Minden csillagot mozgaunk
            for(int i= GameArea.Children.Count - 1; i >= 0; i--)
            {
                var star = GameArea.Children[i] as Ellipse;
                if(star == null) continue;

                double y = Canvas.GetTop(star);
                Canvas.SetTop(star, y + 5);
                //Ha a csillag kimegy a képernyőről, töröljük
                if (y > 600)
                {
                 GameArea.Children.Remove(star);
                }   
            }
        }

        private void SpawnStar()
        {
            bool isBad= random.NextDouble() < 0.20;
            var star = new Ellipse
            {
                Width = 20,
                Height =20,
                Fill=isBad
                ? new SolidColorBrush(Color.FromRgb(220,38,38)) 
                :new SolidColorBrush(Color.FromRgb(
                    (byte)random.Next(120,255),
                    (byte)random.Next(120,255),
                    (byte)random.Next(120,255)))
            };
            star.Tag= isBad ? "rossz" : "jo";

            star.MouseLeftButtonDown+= StarClicked;

            Canvas.SetLeft(star, random.Next(0, 880));
            Canvas.SetTop(star, -20);
            GameArea.Children.Add(star);
        }
        private void StarClicked(object? sender, MouseButtonEventArgs e)
        {
            var star = sender as Ellipse;
            if (star == null) return;
            
            string type = star.Tag.ToString();
            if (type == "jo")
            {
                score++;
                UpdateScore();
                AnimatePop(star);
            }
            else if (type == "rossz")
            {
                lifes--;
                LifeText.Text = $"Életek: {lifes}";
                AnimatePop(star);

                if (lifes <= 0)
                {
                    MessageBox.Show($"Játék vége! Végső pontszám: {score}");
                    score = 0;
                    lifes = 3;
                    ScoreText.Text = $"Pontszám: {score}";
                    LifeText.Text = $"Életek: {lifes}";
                }
            }

            }


        

        private void UpdateScore()
        {
            ScoreText.Text = $"Pont: {score}";
        }

        private void AnimatePop(Ellipse star)
        {
            var anima = new DoubleAnimation
            {
                To = 40,
                Duration = TimeSpan.FromMilliseconds(200),
                AutoReverse = false
            };

            star.BeginAnimation(Ellipse.WidthProperty, anima);
            star.BeginAnimation(Ellipse.HeightProperty, anima);

            //késleltetve töröljük

            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(210) };
            t.Tick += (s2, e3) =>
            {
                GameArea.Children.Remove(star);
                t.Stop();
            };
            t.Start();
        }
    }
}