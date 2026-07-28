using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace flappy_bird_game
{
    public partial class Form1 : Form
    {
        int pipeSpeed = 8;
        int gravity = 8;
        int score = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void gameTimerEvent(object sender, EventArgs e)
        {
            flappy.Top += gravity;
            pipebottom.Left -= pipeSpeed;
            pipetop.Left -= pipeSpeed;
            scoreText.Text = "Score: " + score;

            if (pipebottom.Left < -150)
            {
                pipebottom.Left = 700;
                score++;
            }
            if (pipetop.Left < -180)
            {
                pipetop.Left = 850;
                score++;
            }

            if (flappy.Bounds.IntersectsWith(pipebottom.Bounds) ||
                flappy.Bounds.IntersectsWith(pipetop.Bounds) ||
                flappy.Bounds.IntersectsWith(ground.Bounds)
                )
            {
                endGame();
            }

            if (score > 5)
            {
                pipeSpeed = 15;
            }

            if (flappy.Top < -25)
            {
                endGame();
            }
        }

        private void gamekeyisDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = -8;
            }
        }

        private void gamekeyisUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                gravity = 8;
            }

        }


        private void endGame()
        {
            Timer.Stop();
            scoreText.Text += " Game Over!!!";
        }

      
        
       
    }
}
