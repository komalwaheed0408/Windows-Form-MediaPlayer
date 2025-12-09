using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //for background color etc: (simple properties hain ye)
            this.Text = "Change Prperties Through Coding"; 
            this.BackColor = Color.Brown;
           // this.Size = new Size(350, 125); 
           // this.Location = new Point(300, 300); 
            this.MaximizeBox = false;
            //Setting the MaximizeBox property to false removes the maximize
            //button from the form's title bar, preventing users from maximizing the window via that control. 
            //for mediaplayer:
            axWindowsMediaPlayer1.URL = "C:\\Users\\Saba Waheed\\Videos\\2023-12-04 14-32-35.mkv";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            if (op.ShowDialog() == DialogResult.OK)
            axWindowsMediaPlayer1.URL = op.FileName;
        }
    }
}
