using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        bool isPlaying = false, gameStarted = false, jumping = false, ducking = false;
        int jumpSpeed = 25, force = 25, score = 0, gameSpeed = 12;
        Random rnd = new Random();
        List<PictureBox> obstacles = new List<PictureBox>();
        List<PictureBox> decorations = new List<PictureBox>();

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.DoubleBuffered = true;

            obstacles.Add(pictureBox3);
            if (Controls.ContainsKey("pictureBox4")) obstacles.Add((PictureBox)Controls["pictureBox4"]);
            if (Controls.ContainsKey("pictureBox8")) obstacles.Add((PictureBox)Controls["pictureBox8"]);
            if (Controls.ContainsKey("pictureBox7")) decorations.Add((PictureBox)Controls["pictureBox7"]);

            if (Controls.ContainsKey("pictureBox5")) pictureBox5.Click += (s, e) => ResetGame();

            ResetGame();
        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                if (!gameStarted)
                {
                    gameStarted = true;
                    isPlaying = true;
                    timer1.Start();
                }
                else if (isPlaying && !jumping && !ducking) // 蹲下時不能跳
                {
                    jumping = true;
                }
            }

            if (e.KeyCode == Keys.Down && isPlaying && !jumping)
            {
                ducking = true;
            }
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                ducking = false;
                // 強制放開後位置校正，防止卡進地板
                pictureBox2.Top = pictureBox1.Top - pictureBox2.Height;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int frame = (DateTime.Now.Millisecond / 100) % 2;

            if (ducking)
            {
                // 蹲下動畫
                pictureBox2.Image = imageList1.Images[2];
                pictureBox2.Top = pictureBox1.Top - pictureBox2.Height;
            }
            else if (!jumping)
            {
                pictureBox2.Image = imageList1.Images[frame];
                pictureBox2.Top = pictureBox1.Top - pictureBox2.Height;
            }
            else
            {
                pictureBox2.Top -= jumpSpeed;
                jumpSpeed -= 2;
                if (jumpSpeed < -force)
                {
                    jumping = false;
                    jumpSpeed = force;
                    pictureBox2.Top = pictureBox1.Top - pictureBox2.Height;
                }
            }

            pictureBox1.Left -= gameSpeed;
            if (pictureBox1.Left < -500) pictureBox1.Left = 0;

            foreach (var dec in decorations)
            {
                dec.Left -= (gameSpeed / 2);
                if (dec.Left < -200)
                {
                    dec.Left = this.ClientSize.Width + rnd.Next(200, 600);
                    dec.Top = rnd.Next(50, 150);
                }
            }

            foreach (var ob in obstacles)
            {
                ob.Left -= gameSpeed;
                if (ob.Name == "pictureBox4")
                {
                    ob.Left -= 3;
                    if (imageList2.Images.Count >= 2) ob.Image = imageList2.Images[frame];
                }
                if (ob.Left < -100)
                {
                    ob.Left = this.ClientSize.Width + rnd.Next(400, 1500);
                    score++;
                }
                if (pictureBox2.Bounds.IntersectsWith(ob.Bounds)) GameOver();
            }
        }

        void GameOver()
        {
            timer1.Stop();
            isPlaying = false;
            if (Controls.ContainsKey("pictureBox5")) pictureBox5.Visible = true;
            if (Controls.ContainsKey("pictureBox6")) pictureBox6.Visible = true;
        }

        void ResetGame()
        {
            if (Controls.ContainsKey("pictureBox5")) pictureBox5.Visible = false;
            if (Controls.ContainsKey("pictureBox6")) pictureBox6.Visible = false;

            score = 0;
            gameSpeed = 12;
            jumpSpeed = force;
            gameStarted = false;
            isPlaying = false;
            jumping = false;
            ducking = false;

            pictureBox2.Top = pictureBox1.Top - pictureBox2.Height;
            pictureBox2.Image = imageList1.Images[0];

            int startX = 800;
            foreach (var ob in obstacles)
            {
                ob.Left = startX;
                startX += rnd.Next(600, 1000);
            }
            this.Focus();
        }
    }
}