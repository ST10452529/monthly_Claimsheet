using System;
using System.Windows.Forms;

namespace Monthly_Claimsheet
{
    public class LecturerDashboard : Form
    {
        public LecturerDashboard()
        {
            this.Text = "Lecturer Dashboard";
            this.Width = 400;
            this.Height = 300;

            Button btnSubmit = new Button() { Text = "Submit New Claim", Top = 50, Left = 100, Width = 150 };
            Button btnUpload = new Button() { Text = "Upload Document", Top = 100, Left = 100, Width = 150 };
            Button btnTrack = new Button() { Text = "Track Claim Status", Top = 150, Left = 100, Width = 150 };

            this.Controls.Add(btnSubmit);
            this.Controls.Add(btnUpload);
            this.Controls.Add(btnTrack);
        }
    }
}