using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PingerDesigned
{
    public partial class Form3: Form
    {
        
        string[] infos = new string[2];
        public string filePath3 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "admin.txt");

        public Form3()
        {
            InitializeComponent();
            LoadLogin();
        }

        private void LoadLogin()
        {
            try
            {
                if (File.Exists(filePath3))
                {
                    string[] lines = File.ReadAllLines(filePath3);
                    infos[0] = lines[0];
                    infos[1] = lines[1];
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading computers: " + ex.Message);
            }
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            if(txtUsername.TextButton == infos[0] && txtPassword.TextButton == infos[1])
            {
                this.Hide();
                Form1 frm = new Form1();
                frm.Show();
                frm.FormClosing += (s, args) => Application.Exit();
            }
            else
            {
                MessageBox.Show("Lütfen bilgilerinizi kontrol ediniz.");
            }
        }
    }
}
