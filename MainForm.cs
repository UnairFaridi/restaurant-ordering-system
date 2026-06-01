using PROJECTDBMS.Model;
using PROJECTDBMS.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PROJECTDBMS
{
    public partial class MainForm : Form
    {
        // Static field to hold the instance
        private static MainForm _instance;
       

        // Static property to get the instance
        public static MainForm Instance
        {
            get
            {
                // Ensure the instance is initialized
                if (_instance == null || _instance.IsDisposed)
                {
                    _instance = new MainForm();
                }
                return _instance;
            }
        }

        public static MainForm _obj;

        public MainForm()
        {
            InitializeComponent();
            _instance = this;
           
        }

        public void AddControls(Form f)
        {
            centerpanel.Controls.Clear(); // Clear the panel
            f.TopLevel = false;           // This is important: the form is a child contro
            f.Dock = DockStyle.Fill;      // Fill the panel
            f.AutoScroll = true;          // Ensure content scrolls if needed
            centerpanel.Controls.Add(f);  // Add the form to the panel
            f.Show();
        }


        private void exitbtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void homebtn_Click(object sender, EventArgs e)
        {
            AddControls(new frmHome());
        }

        private void categorybtn_Click(object sender, EventArgs e)
        {
            AddControls(new frmCategoryView());
        }

        private void productsbtn_Click(object sender, EventArgs e)
        {
            AddControls(new frmProductView());
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Username.Text = Mainclass.USER;
            _obj = this;
        }

        private void tablesbtn_Click(object sender, EventArgs e)
        {
            AddControls(new frmTableview());
        }

        private void staffbtn_Click(object sender, EventArgs e)
        {
            AddControls(new frmStaffView());
        }

        private void POSbtn_Click(object sender, EventArgs e)
        {
            frmPOS frm = new frmPOS();
            frm.Show();
        }

        private void kitchenbtn_Click(object sender, EventArgs e)
        {
            AddControls(new frmKitchenView());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("You want to logout?", "Logout Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Create a fade-out effect for the current form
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

                        // Show the Login form with a fade-in effect
                        Login loginForm = new Login();
                        loginForm.Opacity = 0; // Start with invisible
                        loginForm.Show();

                        Timer fadeInTimer = new Timer
                        {
                            Interval = 5 // Controls the speed of the fade-in
                        };

                        fadeInTimer.Tick += (s2, ev2) =>
                        {
                            if (loginForm.Opacity < 1)
                                loginForm.Opacity += 0.05; // Gradually increase opacity
                            else
                                fadeInTimer.Stop();
                        };
                        fadeInTimer.Start();

                        // Hide the MainForm
                        this.Hide();

                        // Optionally dispose of the MainForm
                        this.Dispose();
                    }
                };

                fadeOutTimer.Start();
            }
        }
    }
}
