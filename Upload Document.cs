using System;
using System.Windows.Forms;

namespace Monthly_Claimsheet
{
    public class UploadDocumentForm : Form
    {
        public UploadDocumentForm()
        {
            this.Text = "Upload Supporting Document";
            this.Width = 400;
            this.Height = 200;

            Label lblFile = new Label() { Text = "File Path:", Top = 40, Left = 30 };
            TextBox txtFile = new TextBox() { Top = 40, Left = 100, Width = 180 };

            Button btnBrowse = new Button() { Text = "Browse", Top = 40, Left = 290 };
            Button btnUpload = new Button() { Text = "Upload", Top = 100, Left = 100 };
            Button btnCancel = new Button() { Text = "Cancel", Top = 100, Left = 200 };

            this.Controls.Add(lblFile);
            this.Controls.Add(txtFile);
            this.Controls.Add(btnBrowse);
            this.Controls.Add(btnUpload);
            this.Controls.Add(btnCancel);
        }
    }
}