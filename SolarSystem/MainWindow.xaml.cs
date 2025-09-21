using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using SolarSystem;

namespace WpfSolarSystem
{
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer timer;
        private Planet sun, earth, mars;

        public MainWindow()
        {
            InitializeComponent();

            // Canvas center
            double cx = 380, cy = 210;

            // Opret “sol” (stationær i midten)
            sun = new Planet(40, 40, 0, 0, 0, Brushes.Gold, cx, cy);
            // “Jord” + “Mars” (forskellig radius og hastighed)
            earth = new Planet(16, 16, 120, 0, 0.05, Brushes.DeepSkyBlue, cx, cy);
            mars = new Planet(12, 12, 170, Math.PI / 3, 0.035, Brushes.OrangeRed, cx, cy);

            universeCanvas.Children.Add(sun.Shape);
            universeCanvas.Children.Add(earth.Shape);
            universeCanvas.Children.Add(mars.Shape);

            

            // Placer “solen” i midten én gang
            System.Windows.Controls.Canvas.SetLeft(sun.Shape, cx - 20);
            System.Windows.Controls.Canvas.SetTop(sun.Shape, cy - 20);

            // DispatcherTimer kører på UI-tråden
            timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(16) 
            };

            timer.Tick += (_, __) =>
            {
                // Direkte UI-opdateringer (allerede på UI-tråd)
                earth.Step();
                mars.Step();
            };

            
           
            timer.Start();
        }
    }
}
