using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pacman
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool goup, godown, goright, goleft = false;
        int pacmanspeed = 5;

        private void Form1_KeyUp_1(object sender, KeyEventArgs e)
        {
            //goup = godown = goleft = goright = false;
            //if (e.KeyCode == Keys.Up)
            //{
            //    goup = false;
            //}
            //if (e.KeyCode == Keys.Down)
            //{
            //    godown = false;
            //}
            //if (e.KeyCode == Keys.Left)
            //{
            //    goleft = false;
            //}
            //if (e.KeyCode == Keys.Right)
            //{
            //    goright = false;
            //}


        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            goup = godown = goleft = goright = false;
             
            if (e.KeyCode == Keys.Up)
            {
                goup = true;
            }
            if (e.KeyCode == Keys.Down)
            {
                godown = true;
            }
            if (e.KeyCode == Keys.Left)
            {
                goleft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = true;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)                     
        {
            if (goup)
            {
                pacman.Top -= 5;
            }
            if (godown)
            {
                pacman.Top += 5;
            }
            if (goleft)
            {
                pacman.Top -= 5;
            }
            if (goright)
            {
                pacman.Top += 5;
                
            }
        }
        
        
        private void Form1_Load(object sender, EventArgs e)
        {
           timer1.Interval = 5;
           timer1.Enabled = true;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
           
        }

        private void form1_KeyUp(object sender, KeyEventArgs e)
        {
            goup = godown = goleft = goright = false;
            if (e.KeyCode == Keys.Up)
            {
                goup = false;
            }
            if (e.KeyCode == Keys.Down)
            {
                godown = false;
            }
            if (e.KeyCode == Keys.Left)
            {
                goleft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goright = false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
