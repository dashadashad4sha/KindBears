using System;
using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfApp1
{
    public class Obstacle
    {
        private Rectangle rect;
        private Ellipse center;

        private double m = 10;
        private double width = 150;
        private double height = 200;

        private double massCenterX;
        private double massCenterY;

        private double vx, vy;
        private double ax, ay;

        private double angle;
        private double omega;
        private double alpha;

        private double I;
        private double mainForceX;
        private double mainForceY;
        private double mainMoment;

        private List<Force> forces;

        private double dt;

        public bool was_collision = false;
        public double ground_collision = 0;
        private double hit_impulse = 0.2;

        public Obstacle(Canvas canvas, double dt, double width, double height, List<Force> forces,
                        double massCenterX, double massCenterY)
        {
            this.dt = dt;
            this.width = width;
            this.height = height;
            this.forces = forces;
            this.massCenterX = massCenterX;
            this.massCenterY = massCenterY; 

            I = m * (width * width + height * height) / 12;

            

            rect = new Rectangle
            {
                Width = width,
                Height = height,
                Fill = Brushes.Red
            };

            center = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = Brushes.Yellow
            };

            canvas.Children.Add(rect);
            canvas.Children.Add(center);
        }

        public void Update()
        {
            if (ground_collision < 10)
                UpdatePhysics();
            Draw();
        }

        public void Collision(Canvas canvas, Ball ball)
        {
            if (!was_collision)
            {
                System.Windows.Rect ball_rect = VisualTreeHelper.GetDescendantBounds(ball.ellipse);
                System.Windows.Rect obstacle_rect = VisualTreeHelper.GetDescendantBounds(rect);

                ball_rect = ball.ellipse.TransformToAncestor(canvas).TransformBounds(ball_rect);
                obstacle_rect = rect.TransformToAncestor(canvas).TransformBounds(obstacle_rect);

                if (ball_rect.IntersectsWith(obstacle_rect))
                {
                    Falling(ball);
                    was_collision = true;
                }
            }
        }

        public void GroundCollision(Canvas canvas)
        {
            //System.Windows.Rect ground_rect = new System.Windows.Rect(0, 500, 300, 800);
            System.Windows.Rect obstacle_rect = VisualTreeHelper.GetDescendantBounds(rect);

            obstacle_rect = rect.TransformToAncestor(canvas).TransformBounds(obstacle_rect);

            // if (ground_rect.IntersectsWith(obstacle_rect))
            if (obstacle_rect.Y + obstacle_rect.Height >= 500)
            {
                ground_collision += 1;
                vy = 0;
                vx = vx * 0.3;
                angle = 0;
                foreach (var f in forces)
                {
                    f.forceY = 0;
                    f.forceX *= 0.3; 
                }
            }
        }

        public void Falling(Ball ball)
        {
            Force hit_forse = new Force( massCenterX - width / 2, ball.y_pos, ball.mass * hit_impulse * ball.vx, ball.mass * hit_impulse * ball.vy );
            forces.Add(hit_forse);
            ball.vx = -ball.vx * 0.3;
            ball.vy -= ball.vy * 0.3;
        }

        private void UpdatePhysics()
        {
            mainForceX = 0;
            mainForceY = 0;
            mainMoment = 0;

            foreach (var f in forces)
            {
                double rx = f.pointX - massCenterX;
                double ry = f.pointY - massCenterY;

                double moment = rx * f.forceY - ry * f.forceX;

                mainForceX += f.forceX;
                mainForceY += f.forceY;
                mainMoment += moment;
            }

            ax = mainForceX / m;
            ay = mainForceY / m;
            alpha = mainMoment / I;

            vx += ax * dt;
            vy += ay * dt;
            omega += alpha * dt;

            massCenterX += vx * dt;
            massCenterY += vy * dt;

            angle += omega * dt;
        }

        private void Draw()
        {
            double left = massCenterX - width / 2;
            double top = massCenterY - height / 2;

            Canvas.SetLeft(rect, left);
            Canvas.SetTop(rect, top);

            Canvas.SetLeft(center, massCenterX - 4);
            Canvas.SetTop(center, massCenterY - 4);

            rect.RenderTransform = new RotateTransform(
                angle * 180 / Math.PI,
                width / 2,
                height / 2
            );
        }
    }
}
