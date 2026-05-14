using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using WpfApp2;

namespace WpfApp1
{
    public class HandleAnEvent : Window
    {
        private DispatcherTimer timer;

        private double time = 0;

        private double v0 = 100;
        double rad = Math.PI / 4;
        private double angle = 45;
        private double g = 9.8;
        private double mass = 2;
        private double k = 0.1;

        private Canvas canvas;

        private const double GROUND_Y = 500;
        private const double START_X = 100;
        private const double SCALE = 5;

        double screenX = 100;
        double screenY = 600;

        int time_tracker = 0;
        private const double dt = 0.1;

        public Application app;
        public delegate void ShowLandingWindowEvent(double time);

        public static event ShowLandingWindowEvent showLandingWindowEvent;

        List<Obstacle> obstacles;
        private Ball ball;

        [STAThread]
        public static void Main()
        {
            Application app = new Application();

            showLandingWindowEvent += ShowLandingWindow;

            app.Run(new HandleAnEvent());
        }

        public HandleAnEvent()
        {
            Title = "Parabola trajectory";
            Width = 800;
            Height = 600;

            canvas = new Canvas();
            Content = canvas;

            List<Force> forces = new List<Force>
            {
                new Force(500, 300, 0, 100)
            };

            obstacles = new List<Obstacle>
            {
                new Obstacle(canvas, dt, 150, 200, forces, 500, 300)
            };

            Line ground = new Line
            {
                X1 = 0,
                Y1 = GROUND_Y,
                X2 = 800,
                Y2 = GROUND_Y,
                Stroke = Brushes.Black,
                StrokeThickness = 2
            };
            canvas.Children.Add(ground);

            StartFly();

        }

        public static void ShowLandingWindow(double time)
        {
            MessageBox.Show($"The end of fly! Time: {time:F2} s");
        }

        public void StartFly()
        {
            EnterParameters();
            time = 0;
            time_tracker = 0;
            rad = angle * Math.PI / 180;
            foreach (var ob in obstacles)
            {
                ob.was_collision = false;
                ob.ground_collision = 0;
            }

            ball = new Ball(canvas, v0, angle, mass, k, dt);

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(20);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        public void EnterParameters()
        {
            string temp = "";
            Console.WriteLine("Enter v0: ");
            temp = Console.ReadLine();
            if (temp != "")
                v0 = Convert.ToDouble(temp);

            Console.WriteLine("Enter angle: ");
            temp = Console.ReadLine();
            if (temp != "")
                angle = Convert.ToDouble(temp);

            Console.WriteLine("Enter mass: ");
            temp = Console.ReadLine();
            if (temp != "")
                mass = Convert.ToDouble(temp);

            Console.WriteLine("Enter k: ");
            temp = Console.ReadLine();
            if (temp != "")
                k = Convert.ToDouble(temp);
        }
        
        private void OutOfBoards()
        {
            if (ball.y_pos < 0 || ball.x_pos * SCALE > 700)
            {
                timer.Stop();
                showLandingWindowEvent(time);
                // ShowLandingWindow(time);
                Console.WriteLine($"Print 'stop' to stop or enter to continue");
                string next = Console.ReadLine();
                if (next != "stop")
                    StartFly();
            }
        }

        private void Timer_Tick(object sender, EventArgs args)
        {
            ball.Update(canvas, sender, args, time_tracker);


            foreach (var ob in obstacles)
            {
                ob.Update();
                ob.Collision(canvas, ball);
                ob.GroundCollision(canvas);
            }
            

            OutOfBoards();

            time += dt;
            time_tracker++;

        }
    }
}

