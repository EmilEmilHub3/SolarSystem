using System;
using System.Drawing;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SolarSystem
{
    public class Planet
    {
        public Ellipse Shape { get; }
        private readonly double centerX;
        private readonly double centerY;
        private readonly double radius;
        private readonly double angularSpeed; // radians per tick
        private readonly double width;
        private readonly double height;
        private double theta;

        // Store calculated position
        private double calculatedX;
        private double calculatedY;

        public Planet(double width, double height, double radius, double startAngle,
                      double angularSpeed, Brush color, double centerX, double centerY)
        {
            this.width = width;
            this.height = height;
            this.radius = radius;
            this.angularSpeed = angularSpeed;
            this.centerX = centerX;
            this.centerY = centerY;
            theta = startAngle;

            Shape = new Ellipse
            {
                Width = width,
                Height = height,
                Fill = color
            };
        }

        //Bliver brugt af dispatcher timer på UI-tråden

        public void Step()
        {
            

            theta += angularSpeed;
            double x = centerX + radius * Math.Cos(theta) - width / 2.0;
            double y = centerY + radius * Math.Sin(theta) - height / 2.0;
            System.Windows.Controls.Canvas.SetLeft(Shape, x);
            System.Windows.Controls.Canvas.SetTop(Shape, y);

        }

        // Bliver kaldt af baggrundstråden
        public void CalculateStep()
        {
            theta += angularSpeed;
            calculatedX = centerX + radius * Math.Cos(theta) - width / 2.0;
            calculatedY = centerY + radius * Math.Sin(theta) - height / 2.0;
        }

        // Bliver kaldt via ditpatcher på UI-tråden
        public void ApplyStep()
        {
            System.Windows.Controls.Canvas.SetLeft(Shape, calculatedX);
            System.Windows.Controls.Canvas.SetTop(Shape, calculatedY);
        }
    }
}
