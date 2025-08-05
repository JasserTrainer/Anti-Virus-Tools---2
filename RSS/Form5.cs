using Newtonsoft.Json;
using RSS.Models;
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
    public partial class sumarry : Form
    {
        private List<ScanResult> scanResults;
        private ListView listViewResults;
        private DataGridView dataGridViewResults;
        private Label summaryLabel;
        public sumarry(List<ScanResult> results)
        {
            InitializeComponent();
            scanResults = results;
            BackColor = Color.White;
            dataGridViewResults = new DataGridView();
            dataGridViewResults.Dock = DockStyle.Fill;
            dataGridViewResults.AutoGenerateColumns = false;
            dataGridViewResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResults.Columns.Add("FileName", "File Name");
            dataGridViewResults.Columns.Add("FilePath", "File Path");
            dataGridViewResults.Columns.Add("VirusName", "Virus Name");
            dataGridViewResults.Columns.Add("Actions", "Actions");
            DisplayResults();
            summaryLabel = new Label();
            summaryLabel.Dock = DockStyle.Bottom;
            summaryLabel.TextAlign = ContentAlignment.MiddleCenter;
            summaryLabel.Text = $"Scanned {scanResults.Count} files. Found {scanResults.Count(result => !string.IsNullOrEmpty(result.VirusName))} infected files.";
            Controls.Add(dataGridViewResults);
            Controls.Add(summaryLabel);
        }
        private void DisplayResults()
        {
            foreach (var result in scanResults)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dataGridViewResults, result.FileName, result.FilePath, result.VirusName, "Delete");

                dataGridViewResults.Rows.Add(row);
            }
            dataGridViewResults.CellContentClick += DataGridViewResults_CellContentClick;
        }

        private void DataGridViewResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dataGridViewResults.Columns["Actions"].Index)
            {
                var result = scanResults[e.RowIndex];
                var confirmation = MessageBox.Show($"Are you sure you want to delete {result.FileName}?", "Confirmation", MessageBoxButtons.YesNo);

                if (confirmation == DialogResult.Yes)
                {
                    dataGridViewResults.Rows.RemoveAt(e.RowIndex);
                    File.Delete(result.FilePath);
                }
            }
        }
        private void Form5_Load(object sender, EventArgs e)
        {
        }
        private void DeleteButtonClick(object sender, EventArgs e)
        {
            if (sender is Button button && button.Tag is ScanResult result)
            {
                var confirmation = MessageBox.Show($"Are you sure you want to delete {result.FileName}?", "Confirmation", MessageBoxButtons.YesNo);
                if (confirmation == DialogResult.Yes)
                {
                    listViewResults.Items.Remove(listViewResults.SelectedItems[0]);
                    File.Delete(result.FilePath);
                }
            }
        }
    }
    public static class ListViewExtensions
    {
        public static void AddControlToSubItem(this ListView listView, Control control, int subItemIndex)
        {
            Rectangle subItemRect = listView.Items[0].SubItems[subItemIndex].Bounds;
            control.Location = new Point(subItemRect.Left + listView.Location.X, subItemRect.Top + listView.Location.Y);
            listView.Parent.Controls.Add(control);
        }
    }
}
