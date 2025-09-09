using System;
using System.Windows.Forms;

namespace monthly_Claimsheet
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.Text = "Contract monthly_Claimsheet";
            this.Width = 500;
            this.Height = 300;

            Label lblTitle = new Label();
            lblTitle.Text = "Select Role";
            lblTitle.Top = 30;
            lblTitle.Left = 200;
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            Button btnLecturer = new Button();
            btnLecturer.Text = "Lecturer Dashboard";
            btnLecturer.Top = 80;
            btnLecturer.Left = 150;
            btnLecturer.Click += (s, ev) => new LecturerDashboard().Show();
            this.Controls.Add(btnLecturer);

            Button btnCoordinator = new Button();
            btnCoordinator.Text = "Coordinator Dashboard";
            btnCoordinator.Top = 130;
            btnCoordinator.Left = 150;
            btnCoordinator.Click += (s, ev) => new CoordinatorDashboard().Show();
            this.Controls.Add(btnCoordinator);

            Button btnManager = new Button();
            btnManager.Text = "Manager Dashboard";
            btnManager.Top = 180;
            btnManager.Left = 150;
            btnManager.Click += (s, ev) => new ManagerDashboard().Show();
            this.Controls.Add(btnManager);
        }

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
        private Button button2;
        private Label label6;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button button3;
        private TextBox textBox4;
    }
}