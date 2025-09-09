using System;
using System.Windows.Forms;

namespace Monthly_Claimsheet
{
    public class SubmitClaimForm : Form
    {
        public SubmitClaimForm()
        {
            this.Text = "Submit New Claim";
            this.Width = 400;
            this.Height = 350;

            Label lblName = new Label() { Text = "Lecturer Name:", Top = 30, Left = 30 };
            TextBox txtName = new TextBox() { Top = 30, Left = 150, Width = 180 };

            Label lblID = new Label() { Text = "Lecturer ID:", Top = 70, Left = 30 };
            TextBox txtID = new TextBox() { Top = 70, Left = 150, Width = 180 };

            Label lblHours = new Label() { Text = "Hours Worked:", Top = 110, Left = 30 };
            TextBox txtHours = new TextBox() { Top = 110, Left = 150, Width = 180 };

            Label lblRate = new Label() { Text = "Hourly Rate:", Top = 150, Left = 30 };
            TextBox txtRate = new TextBox() { Top = 150, Left = 150, Width = 180 };

            Label lblTotal = new Label() { Text = "Total Amount:", Top = 190, Left = 30 };
            TextBox txtTotal = new TextBox() { Top = 190, Left = 150, Width = 180 };

            Button btnSubmit = new Button() { Text = "Submit", Top = 240, Left = 80 };
            Button btnCancel = new Button() { Text = "Cancel", Top = 240, Left = 200 };

            this.Controls.Add(lblName);
            this.Controls.Add(txtName);
            this.Controls.Add(lblID);
            this.Controls.Add(txtID);
            this.Controls.Add(lblHours);
            this.Controls.Add(txtHours);
            this.Controls.Add(lblRate);
            this.Controls.Add(txtRate);
            this.Controls.Add(lblTotal);
            this.Controls.Add(txtTotal);
            this.Controls.Add(btnSubmit);
            this.Controls.Add(btnCancel);
        }
    }
}