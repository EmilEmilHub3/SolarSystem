using System;
using System.Threading;
using System.Windows;
using System.Windows.Media;

namespace SolarSystem
{
  
    public partial class MainWindowThread : Window
    {
        private Planet sun, earth, mars, pluto;
        private Timer earthTimer;
        private Timer marsTimer;
        private Timer plutoTimer;

        public MainWindowThread()
        {
            InitializeComponent();

            // Canvas centrum
            double cx = 380, cy = 210;

            // Opret planeter
            sun = new Planet(40, 40, 0, 0, 0, Brushes.Gold, cx, cy);
            earth = new Planet(16, 16, 120, 0, 0.05, Brushes.DeepSkyBlue, cx, cy);
            mars = new Planet(12, 12, 170, Math.PI / 3, 0.035, Brushes.OrangeRed, cx, cy);
            pluto = new Planet(8, 8, 220, Math.PI / 6, 0.02, Brushes.LightGray, cx, cy);

            universeCanvas.Children.Add(sun.Shape);
            universeCanvas.Children.Add(earth.Shape);
            universeCanvas.Children.Add(mars.Shape);
            universeCanvas.Children.Add(pluto.Shape);

            // Placer solen i midten én gang
            System.Windows.Controls.Canvas.SetLeft(sun.Shape, cx - 20);
            System.Windows.Controls.Canvas.SetTop(sun.Shape, cy - 20);

            earthTimer = new Timer(Step, earth, 0, 20);
            marsTimer = new Timer(Step, mars, 0, 28);
            plutoTimer = new Timer(Step, pluto, 0, 50);
        }

        public void Step(object? state)
        {
            if (state is not Planet planet)
                return;

            // Beregn ny position i baggrundstråd
            planet.CalculateStep();

            // Opdater UI på Dispatcher (UI-tråden)
            Dispatcher.Invoke(planet.ApplyStep);
        }
    }
}
