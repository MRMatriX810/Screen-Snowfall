using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Snowfall
{
    public partial class Form1 : Form
    {
        private readonly List<Snowflake> snowflakes = new List<Snowflake>();
        private readonly Random random = new Random();
        private readonly System.Windows.Forms.Timer animationTimer;

        public Form1()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.Black;
            this.TransparencyKey = Color.Black;
            this.TopMost = true;
            this.WindowState = FormWindowState.Maximized;
            this.DoubleBuffered = true;
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 30;
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
            CreateSnowflakes(150);
        }

        private void CreateSnowflakes(int count)
        {
            for (int i = 0; i < count; i++)
            {
                snowflakes.Add(new Snowflake{X = random.Next(0, Width),Y = random.Next(-Height, 0),Size = random.Next(2, 8),Speed = random.Next(1, 5),Wind = (float)(random.NextDouble() * 2 - 1)});
            }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            foreach (var snowflake in snowflakes)
            {
                snowflake.Y += snowflake.Speed;
                snowflake.X += snowflake.Wind;
                if (snowflake.Y > Height)
                {
                    snowflake.Y = -10;
                    snowflake.X = random.Next(0, Width);
                }
                if (snowflake.X > Width)
                    snowflake.X = 0;
                else if (snowflake.X < 0)
                    snowflake.X = Width;
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            foreach (var snowflake in snowflakes)
            {
                int alpha = 150 + snowflake.Size * 10;
                if (alpha > 255) alpha = 255;
                using (var brush = new SolidBrush(Color.FromArgb(alpha, 255, 255, 255)))
                {
                    e.Graphics.FillEllipse(brush, snowflake.X, snowflake.Y, snowflake.Size, snowflake.Size);
                }
            }
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
                Application.Exit();
            base.OnKeyDown(e);
        }
        private class Snowflake
        {
            public float X { get; set; }
            public float Y { get; set; }
            public int Size { get; set; }
            public int Speed { get; set; }
            public float Wind { get; set; }
        }
    }
}