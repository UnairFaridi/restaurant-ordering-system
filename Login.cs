using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;


namespace PROJECTDBMS
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            passbox.UseSystemPasswordChar = true;
            passchckbx.CheckedChanged += passchckbx_CheckedChanged;
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            if (Mainclass.IsValidUser(emailbox.Text, passbox.Text) == false)
            {
                MessageBox.Show("Invalid Email or Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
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

                        // Open MainForm with a fade-in effect
                        MainForm mainForm = new MainForm();
                        mainForm.Opacity = 0; // Start with invisible
                        mainForm.Show();

                        Timer fadeInTimer = new Timer
                        {
                            Interval = 5 // Controls the speed of the fade-in
                        };

                        fadeInTimer.Tick += (s2, ev2) =>
                        {
                            if (mainForm.Opacity < 1)
                                mainForm.Opacity += 0.05; // Gradually increase opacity
                            else
                                fadeInTimer.Stop();
                        };
                        fadeInTimer.Start();

                        this.Hide(); // Hide the Login form
                    }
                };

                fadeOutTimer.Start();
            }
        }

        private void exitbtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void passchckbx_CheckedChanged(object sender, EventArgs e)
        {
            if (passchckbx.Checked)
            {
                passbox.UseSystemPasswordChar = false; // Show the password
            }
            else
            {
                passbox.UseSystemPasswordChar = true; // Hide the password
            }

        }

        private void forgetpsslink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string email = Microsoft.VisualBasic.Interaction.InputBox("Enter your registered email:", "Forgot Password", "");

            if (!string.IsNullOrEmpty(email))
            {
                // Generate and send OTP
                string otp = Mainclass.GenerateOTP();
                bool emailSent = Mainclass.SendOTPEmail(email, otp);

                if (emailSent)
                {
                    // Ask for OTP verification
                    string enteredOTP = Microsoft.VisualBasic.Interaction.InputBox("Enter the OTP sent to your email:", "OTP Verification", "");
                    if (enteredOTP == otp)
                    {
                        // Allow user to reset password
                        string newPassword = Microsoft.VisualBasic.Interaction.InputBox("Enter your new password:", "Reset Password", "");
                        if (!string.IsNullOrEmpty(newPassword))
                        {
                            if (Mainclass.ResetPassword(email, newPassword))
                            {
                                MessageBox.Show("Password reset successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Failed to reset password. Try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Invalid OTP. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Failed to send OTP. Check your email and try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void backbtn_Click(object sender, EventArgs e)
        {
            GETSTARTED getStartedForm = new GETSTARTED();
            getStartedForm.Show(); // Show the previous form
            this.Close();
        }
    }
    }
