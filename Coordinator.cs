using System;
using System.Windows.Forms;

namespace Monthly_Claimsheet
{
    public class CoordinatorDashboard : Form
    {
        public CoordinatorDashboard()
        {
            this.Text = "Coordinator Dashboard";
            this.Width = 500;
            this.Height = 350;

            Label lblInfo = new Label() { Text = "Pending Claims for Verification", Top = 20, Left = 150, AutoSize = true };
            DataGridView dgvClaims = new DataGridView() { Top = 50, Left = 50, Width = 400, Height = 200 };

            Button btnVerify = new Button() { Text = "Verify Claim", Top = 270, Left = 120 };
            Button btnReject = new Button() { Text = "Reject Claim", Top = 270, Left = 250 };

            this.Controls.Add(lblInfo);
            this.Controls.Add(dgvClaims);
            this.Controls.Add(btnVerify);
            this.Controls.Add(btnReject);
        }
    }
}