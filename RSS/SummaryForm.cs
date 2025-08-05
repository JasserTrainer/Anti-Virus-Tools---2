using Microsoft.EntityFrameworkCore;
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
    public partial class SummaryForm : Form
    {
        private readonly RssContext _rssContext;

        public SummaryForm()
        {
            InitializeComponent();
            _rssContext = new RssContext(); ;
            // Call a method to set up UI components
            SetUpUI();
        }
        private void SetUpUI()
        {
            // Create labels and readonly fields
            Label labelQuick = new Label();
            labelQuick.Text = "Quick:";
            labelQuick.Location = new System.Drawing.Point(40, 10);
            this.Controls.Add(labelQuick);

            TextBox textBoxQuick = new TextBox();
            textBoxQuick.Text = _rssContext.Scans.Where(x => x.ScanTypeId == 1).Count().ToString();
            textBoxQuick.ReadOnly = true;
            textBoxQuick.Location = new System.Drawing.Point(160, 10);
            this.Controls.Add(textBoxQuick);

            Label labelDevice = new Label();
            labelDevice.Text = "Device:";
            labelDevice.Location = new System.Drawing.Point(40, 40);
            this.Controls.Add(labelDevice);

            TextBox textBoxDevice = new TextBox();
            textBoxDevice.Text = _rssContext.Scans.Where(x => x.ScanTypeId == 3).Count().ToString();
            textBoxDevice.ReadOnly = true;
            textBoxDevice.Location = new System.Drawing.Point(160, 40);
            this.Controls.Add(textBoxDevice);

            Label labelCustome = new Label();
            labelCustome.Text = "Custome:";
            labelCustome.Location = new System.Drawing.Point(40, 70);
            this.Controls.Add(labelCustome);

            TextBox textBoxCustome = new TextBox();
            textBoxCustome.Text = _rssContext.Scans.Where(x => x.ScanTypeId == 2).Count().ToString();
            textBoxCustome.ReadOnly = true;
            textBoxCustome.Location = new System.Drawing.Point(160, 70);
            this.Controls.Add(textBoxCustome);

            Label labelTotalFile = new Label();
            labelTotalFile.Text = "Total File Scanned:";
            labelTotalFile.Location = new System.Drawing.Point(40, 100);
            this.Controls.Add(labelTotalFile);

            TextBox textTotalFile = new TextBox();
            textTotalFile.Text = _rssContext.Scans.Sum(x => x.ScannedFilesCount).ToString();
            textTotalFile.ReadOnly = true;
            textTotalFile.Location = new System.Drawing.Point(160, 100);
            this.Controls.Add(textTotalFile);

            Label labelVairusFile = new Label();
            labelVairusFile.Text = "Total Vairus File:";
            labelVairusFile.Location = new System.Drawing.Point(40, 130);
            this.Controls.Add(labelVairusFile);

            TextBox textVairusFile = new TextBox();
            textVairusFile.Text = _rssContext.Scans.Sum(x => x.VirusedFilesCount).ToString();
            textVairusFile.ReadOnly = true;
            textVairusFile.Location = new System.Drawing.Point(160, 130);
            this.Controls.Add(textVairusFile);
        }
    }
}
