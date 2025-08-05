using RSS.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RSS
{
    public partial class CustomDirectorySelectionDialog : Form
    {
        private ComboBox comboBoxDrives;
        private Button buttonSelect;
        public string SelectedPath { get; private set; }

        public CustomDirectorySelectionDialog()
        {
            InitializeComponent();
            InitializeControls();
        }
        private void InitializeControls()
        {
            comboBoxDrives = new ComboBox();
            buttonSelect = new Button();

            // Set properties for comboBoxDrives
            comboBoxDrives.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDrives.FormattingEnabled = true;
            comboBoxDrives.Location = new System.Drawing.Point(12, 12);
            comboBoxDrives.Size = new System.Drawing.Size(400, 40);

            // Set properties for buttonSelect
            buttonSelect.Location = new System.Drawing.Point(12, 45);
            buttonSelect.Size = new System.Drawing.Size(75, 40);
            buttonSelect.Text = "Select";
            buttonSelect.Click += buttonSelect_Click;

            // Add controls to the form's Controls collection
            Controls.Add(comboBoxDrives);
            Controls.Add(buttonSelect);

            // Load drives into comboBoxDrives
            LoadDrives();
        }

        private void LoadDrives()
        {
            foreach (var drive in DriveInfo.GetDrives())
            {
                if (drive.DriveType == DriveType.Fixed) // Filter fixed drives (C, D, etc.)
                {
                    comboBoxDrives.Items.Add(drive.Name);
                }
            }
            List<string> specialDirectories = new List<string>{
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads",
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
            };
            foreach (var drive in specialDirectories)
            {
                comboBoxDrives.Items.Add(drive);
            }

        }

        private void buttonSelect_Click(object sender, EventArgs e)
        {
            if (comboBoxDrives.SelectedIndex != -1)
            {
                SelectedPath = comboBoxDrives.SelectedItem.ToString();
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Please select a drive.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CustomDirectorySelectionDialog_Load(object sender, EventArgs e)
        {

        }
    }
}
