using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp1
{
    public class Ball
    {
        private Ellipse ellipse;

        private double vx;
        private double vy;

        public double x_pos;
        public double y_pos;

        private double screenX;
        private double screenY;

        private double v0;
        private double angle;
        private double mass;
        private double k;

        private double dt;

        private const double GROUND_Y = 500;
        private const double START_X = 100;
        private const double SCALE = 5;

        public Ball(Canvas canvas, double v0, double angle, double mass, double k, double dt)
        {
            this.v0 = v0;
            this.angle = angle;
            this.mass = mass;
            this.k = k;
            this.dt = dt;

            double rad = angle * Math.PI / 180;

            vx = v0 * Math.Cos(rad);
            vy = v0 * Math.Sin(rad);

            ellipse = new Ellipse
            {
                Width = mass * 15,
                Height = mass * 15,
                Fill = Brushes.Blue
            };

            canvas.Children.Add(ellipse);

            screenX = 100;
            screenY = 600;

            UpdateScreenPosition();
        }

        public void Update(Canvas canvas, object sender, EventArgs args, double time_tracker)
        {

            if (time_tracker % 5 == 0)
                DrawTrajectory(canvas, sender, args);

            Physics();
            UpdateScreenPosition();
        }

        private void DrawTrajectory(Canvas canvas, object sender, EventArgs args)
        {
            Ellipse trajectory_dot = new Ellipse();
            trajectory_dot.Fill = Brushes.Gray;
            trajectory_dot.Width = 5;
            trajectory_dot.Height = 5;

            canvas.Children.Add(trajectory_dot);
            Canvas.SetZIndex(trajectory_dot, 1);
            Canvas.SetLeft(trajectory_dot, screenX + ellipse.Width / 2);
            Canvas.SetTop(trajectory_dot, screenY + ellipse.Width / 2);
        }

        private void Physics()
        {
            double v = Math.Sqrt(vx * vx + vy * vy);
            double drag = (k / mass) * v;

            double ax = -drag * vx;
            double ay = -9.8 - drag * vy;

            vx += ax * dt;
            vy += ay * dt;

            x_pos += vx * dt;
            y_pos += vy * dt;

            screenX = START_X + x_pos * SCALE - ellipse.Width / 2;
            screenY = GROUND_Y - y_pos * SCALE - ellipse.Height;
        }

        private void UpdateScreenPosition()
        {
            Canvas.SetLeft(ellipse, screenX);
            Canvas.SetTop(ellipse, screenY);
        }

        public double GetY() => y_pos;
        public double GetXScreen() => screenX;
    }
}