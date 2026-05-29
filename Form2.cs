using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PingerDesigned
{
    public partial class Form2: Form
    {
        private Form1 mainForm;
        public Form2(Form1 form1)
        {
            
            InitializeComponent();
            
            mainForm = form1;
            rbtComputer.CheckedChanged += rbtComputer_CheckedChanged;
            rbtSwitch.CheckedChanged += rbtSwitch_CheckedChanged;
        }

        

        private void btnAddInside_Click(object sender, EventArgs e)
        {
            if (rbtComputer.Checked)
            {
                Computer NewComputer = new Computer(txtAddName.TextButton, txtAddLanIP.TextButton, txtAddWanIP.TextButton, int.Parse(txtAddSpeed.TextButton));
                mainForm.computers.Add(NewComputer);
                mainForm.SaveComputers();
                mainForm.PopulateFlowLayoutPanel();
                mainForm.Enabled = true;
                this.Close();
                mainForm.Show();
            }
            if (rbtSwitch.Checked)
            {
                Switch NewSwitch = new Switch(txtAddName.TextButton, txtAddLanIP.TextButton, txtAddWanIP.TextButton, int.Parse(txtAddSpeed.TextButton));
                mainForm.switches.Add(NewSwitch);
                mainForm.SaveSwitches();
                mainForm.PopulateFlowLayoutPanelS();
                mainForm.Enabled = true;
                this.Close();
                mainForm.Show();
            }
            
            if (!rbtComputer.Checked && !rbtSwitch.Checked)
            {
                MessageBox.Show("You have to choose one of the boxes");
            }
            

        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            mainForm.Enabled = true;

            this.Close();
            mainForm.Show();
            
        }

        private void rbtComputer_CheckedChanged()
        {
            if (rbtComputer.Checked)
            {
                rbtSwitch.Checked = false;
            }
        }

        private void rbtSwitch_CheckedChanged()
        {
            if (rbtSwitch.Checked)
            {
                rbtComputer.Checked = false;
            }
        }

        private async void Form2_Load(object sender, EventArgs e)
        {
            
        }
    }
}
