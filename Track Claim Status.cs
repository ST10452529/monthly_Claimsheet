using System;
using System.Windows.Forms;

namespace Monthly_Claimsheet
{
    public class TrackStatusForm : Form
    {
        public TrackStatusForm()
        {
            this.Text = "Track Claim Status";
            this.Width = 500;
            this.Height = 300;

            Label lblInfo = new Label() { Text = "Your Claims", Top = 20, Left = 200, AutoSize = true };

            DataGridView dgvStatus = new DataGridView() { Top = 50, Left = 30, Width = 420, Height = 180 };

            Button btnBack = new Button() { Text = "Back", Top = 240, Left = 200 };

            this.Controls.Add(lblInfo);
            this.Controls.Add(dgvStatus);
            this.Controls.Add(btnBack);
        }
    }
}