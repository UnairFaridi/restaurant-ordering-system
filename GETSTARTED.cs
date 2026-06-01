using System;
using System.Drawing;
using System.Windows.Forms;

namespace PROJECTDBMS
{
    public partial class GETSTARTED : Form
    {
        public GETSTARTED()
        {
            InitializeComponent();
            this.Load += GETSTARTED_Load;
        }

        private void GETSTARTED_Load(object sender, EventArgs e)
        {
            this.Opacity = 0; 
            Timer fadeInTimer = new Timer
            {
                Interval = 30 
            };
            fadeInTimer.Tick += (s, ev) =>
            {
                if (this.Opacity < 1)
                    this.Opacity += 0.05; 
                else
                    fadeInTimer.Stop();
            };
            fadeInTimer.Start();
        }

        private void startbtn_Click(object sender, EventArgs e)
        {
            Timer fadeOutTimer = new Timer
            {
                Interval = 5 // Controls the speed of the fade-out
            };

            fadeOutTimer.Tick += (s, ev) =>
            {
                if (this.Opacity > 0)
                    this.Opacity -= 0.05; // Gradually decrease opacity
                else
                {
                    fadeOutTimer.Stop();
                    fadeOutTimer.Dispose();

                    // Open the Login form with a fade-in effect
                    Login loginPage = new Login();
                    loginPage.Opacity = 0; // Start with invisible
                    loginPage.Show();

                    Timer fadeInTimer = new Timer
                    {
                        Interval = 5 // Controls the speed of the fade-in
                    };

                    fadeInTimer.Tick += (s2, ev2) =>
                    {
                        if (loginPage.Opacity < 1)
                            loginPage.Opacity += 0.05; // Gradually increase opacity
                        else
                            fadeInTimer.Stop();
                    };
                    fadeInTimer.Start();

                    this.Hide(); // Hide the GETSTARTED form
                }
            };

            fadeOutTimer.Start();
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void EXTBTN_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void GETSTARTED_Load_1(object sender, EventArgs e)
        {

        }
    }
}
