using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace RSS
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            richTextBox1 = new RichTextBox();

            // Set properties for the RichTextBox
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Multiline = true;
            richTextBox1.ScrollBars = RichTextBoxScrollBars.Both;
            richTextBox1.ReadOnly = true;
            richTextBox1.Font = new Font ("Segoe UI", 10) ;
            // Set initial text with alignment and line spacing
            richTextBox1.AppendText("Welcome to RSS Antivirus your first option to protect your computer!\n\n");
            richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
            richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
            richTextBox1.AppendText("Explore the features and experience peace of mind.\n\n");
            richTextBox1.AppendText("Made with dedication and passion by cyber security students in al isra university.");

            // Create a Close button
            button1 = new Button();
            button1.Text = "Close";
            button1.Dock = DockStyle.Bottom;
            //button1.Margin = new Padding(10);
            button1.Margin = new Padding(25, 0, 25, 25);
            button1.Click += button1_Click;

            // Add the controls to the form
            Controls.Add(richTextBox1);
            Controls.Add(button1);

            // Set the form properties
            Text = "CalmAv - About Us";
            Size = new System.Drawing.Size(500, 500);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            Margin = new Padding(10);
            MaximizeBox = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Hide();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
