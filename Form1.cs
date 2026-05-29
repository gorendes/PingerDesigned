using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Xml.Linq;
using ReaLTaiizor.Forms;
using PingerDesigned.Properties;
using System.Reflection;

namespace PingerDesigned
{
    public partial class Form1 : Form
    {

        public List<Computer> computers = new List<Computer>();
        Computer selectedComputer;
        public string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "computers.txt");        // Path to your text file

        //File myFile = new File();
        public List<Switch> switches = new List<Switch>();
        Switch selectedSwitch;
        string filePath2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "switches.txt"); //"C:\\Users\\niyaz\\source\\repos\\StatuChecker\\StatuChecker\\switches.txt";

        

        public Form1()
        {
            
            InitializeComponent();
            
            this.DoubleBuffered = true;
            //this.MaximizeBox = false;
            //this.MinimizeBox = false;
            //label9.TextAlign = ContentAlignment.MiddleCenter;
            CenterLabelText(label9, "ISPARTA BELEDİYESİ VPN KONTROL NOKTALARI");
            CenterLabelInParent(label9); // Center the label itself within its parent
            label6.Left = (label6.Parent.Width - label6.Width) - 10;
            LoadComputers();
            PopulateFlowLayoutPanel();
            LoadSwitches();
            PopulateFlowLayoutPanelS();
            flowLayoutPanel1.Padding = new Padding(50, 100, 20, 10); // Left, Top, Right, Bottom
            flowLayoutPanel2.Padding = new Padding(10, 10, 10, 10);


        }

        

        private void LoadComputers()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string[] lines = File.ReadAllLines(filePath);
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split(',');
                        if (parts.Length == 4)
                        {
                            computers.Add(new Computer(parts[0], parts[1], parts[2], int.Parse(parts[3])));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading computers: " + ex.Message);
            }
        }

        private void LoadSwitches()
        {
            try
            {
                if (File.Exists(filePath2))
                {
                    string[] lines = File.ReadAllLines(filePath2);
                    foreach (string line in lines)
                    {
                        string[] parts = line.Split(',');
                        if (parts.Length == 4)
                        {
                            switches.Add(new Switch(parts[0], parts[1], parts[2], int.Parse(parts[3])));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading computers: " + ex.Message);
            }
        }

        

        public void SaveComputers()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    foreach (Computer computer in computers)
                    {
                        writer.WriteLine($"{computer.Name},{computer.LanIP},{computer.WanIP},{computer.Speed}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving computers: " + ex.Message);
            }
        }

        public void SaveSwitches()
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath2))
                {
                    foreach (Switch switche in switches)
                    {
                        writer.WriteLine($"{switche.Name},{switche.LanIP},{switche.WanIP},{switche.Speed}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving computers: " + ex.Message);
            }
        }

        public void PopulateFlowLayoutPanel()
        {
            flowLayoutPanel1.Visible = false;
            flowLayoutPanel1.SuspendLayout(); // Stop layout updates
            flowLayoutPanel1.Controls.Clear(); // Clear existing buttons
            
            

            int buttonCount = 0; // Counter for buttons

            foreach (Computer computer in computers)
            {
                ReaLTaiizor.Controls.Button button = new ReaLTaiizor.Controls.Button();
                button.Text = ""; // You can set a default text if you want
                button.BackgroundImage = Properties.Resources.pc; // Your image
                button.BackgroundImageLayout = ImageLayout.Zoom; // Adjust as needed
                button.Width = 80; // Set appropriate width
                button.Height = 80; // Set appropriate height
                button.Margin = new Padding(10); // Adjust margin for better spacing
                button.BorderColor = Color.Transparent;
                button.EnteredBorderColor = Color.Transparent;
                button.EnteredColor = Color.Transparent;
                button.InactiveColor = Color.Transparent;
                button.PressedBorderColor = Color.Transparent;
                button.PressedColor = Color.Transparent;
                
                button.Tag = computer; // Store computer object in button's tag
                button.MouseEnter += Button_MouseEnter;
                button.Click += Button_Click;
                flowLayoutPanel1.Controls.Add(button);
                
                // Increment button count and set new line break
                buttonCount++;
                if (buttonCount % 10 == 0)
                {
                    flowLayoutPanel1.SetFlowBreak(button, true);
                }
            }
            //CenterButtons();
            flowLayoutPanel1.ResumeLayout(true); // Resume layout and refresh
            flowLayoutPanel1.Visible = true;
        }


        public void PopulateFlowLayoutPanelS()
        {
            flowLayoutPanel2.Controls.Clear(); // Clear existing buttons
            int buttonCount = 0; // Counter for buttons
            foreach (Switch switche in switches)
            {
                ReaLTaiizor.Controls.Button button = new ReaLTaiizor.Controls.Button();
                button.Text = ""; // You can set a default text if you want
                button.BackgroundImage = Properties.Resources.hub; // Your image
                button.BackgroundImageLayout = ImageLayout.Zoom; // Adjust as needed
                button.Width = 50; // Set appropriate width
                button.Height = 70; // Set appropriate height
                button.Margin = new Padding(5);
                button.BorderColor = Color.Transparent;
                button.EnteredBorderColor = Color.Transparent;
                button.EnteredColor = Color.Transparent;
                button.InactiveColor = Color.Transparent;
                button.PressedBorderColor = Color.Transparent;
                button.PressedColor = Color.Transparent;
                button.Tag = switche; // Store computer object in button's tag
                button.MouseEnter += ButtonS_MouseEnter;
                button.Click += ButtonS_Click;
                flowLayoutPanel2.Controls.Add(button);

                buttonCount++;
                if (buttonCount % 3 == 0)
                {
                    flowLayoutPanel2.SetFlowBreak(button, true);
                }
            }
        }

        private void Button_MouseEnter(object sender, EventArgs e)
        {
            ReaLTaiizor.Controls.Button button = (ReaLTaiizor.Controls.Button)sender;
            Computer computer = (Computer)button.Tag;
            metroToolTip1.SetToolTip(button, computer.Name);

        }

        private void ButtonS_MouseEnter(object sender, EventArgs e)
        {
            ReaLTaiizor.Controls.Button button = (ReaLTaiizor.Controls.Button)sender;
            Switch switche = (Switch)button.Tag;
            metroToolTip2.SetToolTip(button, switche.Name);

        }

        private async void CheckButton_Click(object sender, EventArgs e)
        {
            pnlDetails.Visible = false;
            List<Task> pingTasks = new List<Task>();

            foreach (Control control in flowLayoutPanel1.Controls)
            {
                if (control is ReaLTaiizor.Controls.Button button)
                {
                    Computer computer = (Computer)button.Tag;

                    pingTasks.Add(Task.Run(async () =>
                    {
                        using (Ping ping = new Ping())
                        {
                            try
                            {
                                PingReply reply = await ping.SendPingAsync(computer.LanIP, 5000).ConfigureAwait(false);

                                button.Invoke((Action)(() =>
                                {
                                    button.BackColor = reply.Status == IPStatus.Success ? Color.Green : Color.Red;
                                }));
                            }
                            catch (PingException)
                            {
                                button.Invoke((Action)(() => button.BackColor = Color.Red));
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Ping Error: {ex.Message}");
                                button.Invoke((Action)(() => button.BackColor = Color.Red));
                            }
                        }
                    }));
                }
            }

            foreach (Control control in flowLayoutPanel2.Controls)
            {
                if (control is ReaLTaiizor.Controls.Button button)
                {
                    Switch switche = (Switch)button.Tag;

                    pingTasks.Add(Task.Run(async () =>
                    {
                        using (Ping ping = new Ping())
                        {
                            try
                            {
                                PingReply reply = await ping.SendPingAsync(switche.LanIP, 5000).ConfigureAwait(false);

                                button.Invoke((Action)(() =>
                                {
                                    button.BackColor = reply.Status == IPStatus.Success ? Color.Green : Color.Red;
                                }));
                            }
                            catch (PingException)
                            {
                                button.Invoke((Action)(() => button.BackColor = Color.Red));
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Ping Error: {ex.Message}");
                                button.Invoke((Action)(() => button.BackColor = Color.Red));
                            }
                        }
                    }));
                }
            }

            await Task.WhenAll(pingTasks);
            // Code to run after all pings are complete (optional)
        }







        private void Button_Click(object sender, EventArgs e)
        {
            
            ReaLTaiizor.Controls.Button button = (ReaLTaiizor.Controls.Button)sender;
            selectedComputer = (Computer)button.Tag;

            pnlDetails.Visible = true;
            btnUpdateS.Visible = false;
            btnDeleteS.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            txtName.TextButton = selectedComputer.Name;
            txtLanIP.TextButton = selectedComputer.LanIP;
            txtWanIP.TextButton = selectedComputer.WanIP;
            txtSpeed.TextButton = selectedComputer.Speed.ToString();


        }

        private void ButtonS_Click(object sender, EventArgs e)
        {
            ReaLTaiizor.Controls.Button button = (ReaLTaiizor.Controls.Button)sender;
            selectedSwitch = (Switch)button.Tag;

            pnlDetails.Visible = true;
            btnUpdate.Visible = false;
            btnDelete.Visible = false;
            btnUpdateS.Visible = true;
            btnDeleteS.Visible = true;
            txtName.TextButton = selectedSwitch.Name;
            txtLanIP.TextButton = selectedSwitch.LanIP;
            txtWanIP.TextButton = selectedSwitch.WanIP;
            txtSpeed.TextButton = selectedSwitch.Speed.ToString();


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Computer UpdatedComputer = new Computer(txtName.TextButton, txtLanIP.TextButton, txtWanIP.TextButton, int.Parse(txtSpeed.TextButton));
            int index = computers.IndexOf(selectedComputer);
            if (index != -1)
            {
                computers[index] = UpdatedComputer;
            }
            SaveComputers();
            PopulateFlowLayoutPanel();
            PopulateFlowLayoutPanelS();
            pnlDetails.Visible = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            computers.Remove(selectedComputer);
            SaveComputers();
            PopulateFlowLayoutPanel();
            PopulateFlowLayoutPanelS();
            pnlDetails.Visible = false;
        }

        

        private  void btnAddComputer_Click(object sender, EventArgs e)
        {
            /*txtAddName.Text = "";
            txtAddLanIP.Text = "";
            txtAddWanIP.Text = "";
            txtAddSpeed.Text = "";
            pnlAdd.Visible = true;
            pnlDetails.Visible = false;*/

            this.Hide();
            //await Task.Delay(1000); // 1 saniye bekle
            Form2 frm = new Form2(this);
            
            frm.Show();

            this.Enabled = false;
            
            
            
        }

        

        private void btnUpdateS_Click(object sender, EventArgs e)
        {
            Switch UpdatedSwitch = new Switch(txtName.TextButton, txtLanIP.TextButton, txtWanIP.TextButton, int.Parse(txtSpeed.TextButton));
            int index = switches.IndexOf(selectedSwitch);
            if (index != -1)
            {
                switches[index] = UpdatedSwitch;
            }
            SaveSwitches();
            PopulateFlowLayoutPanelS();
            PopulateFlowLayoutPanel();
            pnlDetails.Visible = false;
        }

        private void btnDeleteS_Click(object sender, EventArgs e)
        {
            switches.Remove(selectedSwitch);
            SaveSwitches();
            PopulateFlowLayoutPanelS();
            PopulateFlowLayoutPanel();
            pnlDetails.Visible = false;
        }

        private void btnRightPanelClose_Click(object sender, EventArgs e)
        {
            pnlDetails.Visible = false;
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CenterButtons()
        {
            int buttonWidth = 80 + 20; // Button width + margin
            int buttonHeight = 80 + 20; // Button height + margin

            int flowLayoutPanelWidth = flowLayoutPanel1.Width;
            int flowLayoutPanelHeight = flowLayoutPanel1.Height;

            int buttonsPerRow = 10; // Number of buttons per row
            int rows = (int)Math.Ceiling((double)flowLayoutPanel1.Controls.Count / buttonsPerRow);

            int totalButtonsWidth = buttonsPerRow * buttonWidth;
            int totalButtonsHeight = buttonHeight; // Height of ONE row

            int horizontalPadding = (flowLayoutPanelWidth - totalButtonsWidth) / 2;
            int verticalPadding = (flowLayoutPanelHeight - (rows * totalButtonsHeight)) / 2; // Corrected calculation

            flowLayoutPanel1.Padding = new Padding(horizontalPadding, verticalPadding, horizontalPadding, verticalPadding);
        }

        private void CenterLabelText(Label lbl, string text)
        {
            lbl.Text = text;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
        }

        private void CenterLabelInParent(Label lbl)
        {
            if (lbl.Parent != null) // Important: Check if the label has a parent
            {
                lbl.Left = (lbl.Parent.Width - lbl.Width) / 2;
                lbl.Top = (lbl.Parent.Height - lbl.Height) / 2;
            }
        }

    }

    public class Computer
    {
        public string Name { get; set; }
        public string LanIP { get; set; }
        public string WanIP { get; set; }
        public int Speed { get; set; }

        public Computer(string name, string lanIP, string wanIP, int speed)
        {
            Name = name;
            LanIP = lanIP;
            WanIP = wanIP;
            Speed = speed;
        }
    }

    public class Switch
    {
        public string Name { get; set; }
        public string LanIP { get; set; }
        public string WanIP { get; set; }
        public int Speed { get; set; }

        public Switch(string name, string lanIP, string wanIP, int speed)
        {
            Name = name;
            LanIP = lanIP;
            WanIP = wanIP;
            Speed = speed;
        }
    }
}