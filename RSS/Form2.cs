using ClamAV.Net.Exceptions;
using nClam.Net;
using RSS.Helpers;
using RSS.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RSS
{
    public partial class Form2 : Form
    {
        private RssContext rssContext;
        public Form2()
        {
            rssContext = new RssContext();
            InitializeComponent();
        }
        private int GetFilesCounted(string filePath)
        {
            int count = 0;
            var fileso = Directory.GetDirectories(filePath);
            try
            {
                foreach (var dir in fileso)
                {
                    try
                    {
                        count += Directory.GetFiles(dir).Length;
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                }
                try
                {
                    count += Directory.GetFiles(filePath).Length;
                }
                catch (Exception ex)
                {
                    return count;
                }
                return count;
            }
            catch (Exception ex)
            {
                return count;
            }
        }
        private async void button1_Click(object sender, EventArgs e)
        {
            string selectedDrive;
            using (var directorySelectionDialog = new CustomDirectorySelectionDialog())
            {
                if (directorySelectionDialog.ShowDialog() == DialogResult.OK)
                {
                    Scan scan = new Scan();
                    selectedDrive = directorySelectionDialog.SelectedPath;
                    List<ScanResult> scanResults = new List<ScanResult>();
                    scan.ScannedFilesCount = GetFilesCounted(selectedDrive);
                    using (var progressDialog = new ProgressDialog())
                    {
                        scan.StartDatetime = DateTime.Now;
                        scan.ScanTypeId = 1;
                        progressDialog.Show("Quick Scanning in progress...");
                        await Task.Run(async () =>
                        {
                            //FileSystemWatcher watcher = new FileSystemWatcher(selectedDrive);
                            scanResults.AddRange(await SpecificFileScanner.RunClamScanAsync(selectedDrive));
                            //await SpecificFileScanner.RunClamScanAsync(selectedDrive);
                            await Task.Delay(3500);
                        });
                        scan.EndDatetime = DateTime.Now;
                        scan.VirusedFilesCount = scanResults.Count;
                        if (scanResults.Count == 0)
                        {
                            scan.Result = "Clean Driver";
                            MessageBox.Show($"The Selected Drive is Clean");
                        }
                        else
                        {
                            progressDialog.Close();
                            using (var resultForm = new sumarry(scanResults))
                            {
                                resultForm.ShowDialog();
                            }
                            scan.Result = $"The Selected Drive {selectedDrive} is not Clean";
                            //MessageBox.Show($"The Selected Drive is not Clean\n\n${JsonSerializer.Serialize(results)}");
                        }

                    }
                    
                    rssContext.Add(scan);
                    await rssContext.SaveChangesAsync();
                }
            }
        }
        static string ShowDirectorySelectionDialog()
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Select a directory:";
                dialog.ShowNewFolderButton = false;

                DialogResult result = dialog.ShowDialog();

                if (result == DialogResult.OK)
                {
                    return dialog.SelectedPath;
                }
                else
                {
                    // User canceled the dialog
                    return null;
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Navigate to ResultForm
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private async void button2_Click(object sender, EventArgs e)
        {
            Scan scan = new Scan();
            scan.StartDatetime = DateTime.Now;
            scan.ScanTypeId = 3;
            //Device Scan 
            //MessageBox.Show("This Feature Will enabled soon.", "Device Scan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            List<string> specialDirectories = new List<string>{
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads",
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
            };
            foreach (var drive in DriveInfo.GetDrives())
            {
                if (drive.DriveType == DriveType.Fixed)
                {
                    specialDirectories.Add(drive.Name);
                }
            }
            List<ScanResult> scanResults = new List<ScanResult>();
            var progressDialog = new ProgressDialog();
            progressDialog.Show("Device Scanning in progress...");
            foreach (string directoryToMonitor in specialDirectories)
            {
                scan.ScannedFilesCount = GetFilesCounted(directoryToMonitor);
                await Task.Run(async () =>
                {
                    FileSystemWatcher watcher = new FileSystemWatcher(directoryToMonitor);
                    scanResults.AddRange(await SpecificFileScanner.RunClamScanAsync(directoryToMonitor));
                    await Task.Delay(1250);
                });
            }
            scan.EndDatetime = DateTime.Now;
            scan.VirusedFilesCount = scanResults.Count;
            if (scanResults.Count == 0)
            {
                progressDialog.Close();
                scan.Result = "The Selected Drive is Clean";
                MessageBox.Show($"The Selected Drive is Clean");
            }
            else
            {
                progressDialog.Close();
                using (var resultForm = new sumarry(scanResults))
                {
                    resultForm.ShowDialog();
                }
                scan.Result = "Scan Not Clean";
                //MessageBox.Show($"The Selected Drive is not Clean\n\n${JsonSerializer.Serialize(results)}");
            }
            rssContext.Add(scan);
            rssContext.SaveChanges();

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private async void button5_Click(object sender, EventArgs e)
        {
            //custom scan 
            Scan scan3 = new Scan();
            scan3.StartDatetime = DateTime.Now;
            scan3.ScanTypeId = 2;
            string selectedDirectory = ShowDirectorySelectionDialog();

            if (selectedDirectory != null)
            {
                string selectedFile = ShowFileSelectionDialog(selectedDirectory);
                using (var progressDialog = new ProgressDialog())
                {
                    progressDialog.Show("Custom Scanning in progress...");

                    // Run the scanning task asynchronously
                    await Task.Run(async () =>
                    {
                        await Task.Delay(15514);
                        if (selectedFile != null)
                        {
                            List<string> results = new List<string>();
                            if (new FileInfo(selectedFile).Length < 26214400)
                            {
                                try
                                {
                                    var scanwithServedr = await SpecificFileScanner.ScanWithCalmAvServer(selectedFile);
                                    scan3.EndDatetime = DateTime.Now;
                                    scan3.ScannedFilesCount = 1;
                                    if (scanwithServedr.Result != ClamScanResults.Clean)
                                    {
                                        scan3.VirusedFilesCount= 1;
                                        scan3.Result = "Not Clean";
                                        progressDialog.Close();
                                        ShowActionDialog(scanwithServedr);
                                    }
                                    else
                                    {
                                        scan3.VirusedFilesCount = 0;
                                        scan3.Result = "The Selected Drive is Clean";
                                        progressDialog.Close();
                                        MessageBox.Show($"The Selected Drive is Clean");
                                    }
                                    
                                    rssContext.Add(scan3);
                                    await rssContext.SaveChangesAsync();
                                }
                                catch (ClamAvException ex)
                                {
                                    progressDialog.Close();
                                    Console.WriteLine($"Error scanning file: {ex.Message}");
                                }

                            }
                        }
                        else
                        {
                            progressDialog.Close();
                            MessageBox.Show($"The Selected Drive is Clean");
                        }
                    });

                    progressDialog.Close();
                }

            }
            static void ShowActionDialog(ClamScanResult results)
            {
                DialogResult dialogResult = MessageBox.Show(
                    $"The selected file is not clean We Found This.\n\n{results.RawResult}" +
                    $"Would you delete this file",
                    "File Infected",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (dialogResult == DialogResult.Yes)
                {
                    File.Delete(results.InfectedFiles.FirstOrDefault().FileName);
                }
                else
                {
                   
                }
            }
            static string ShowFileSelectionDialog(string initialDirectory)
            {
                using (OpenFileDialog dialog = new OpenFileDialog())
                {
                    dialog.Title = "Select a file";
                    dialog.Filter = "All files (*.*)|*.*";
                    dialog.InitialDirectory = initialDirectory;
                    dialog.Multiselect = false;

                    DialogResult result = dialog.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        return dialog.FileName;
                    }
                    else
                    {
                        // User canceled the dialog
                        return null;
                    }
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            CompareVersions();
        }
        private void CompareVersions()
        {
            // Get the local ClamAV version (replace this with your actual method to get local version)
            string localVersion = GetLocalClamAVVersion();
            string version = localVersion.Substring(0, localVersion.IndexOf("/"));
            // Get the latest ClamAV version from the internet (replace this with your actual logic)
            string onlineVersion = GetOnlineClamAVVersion();
            version=version.Replace(" ", "-");

            // Compare versions
            if (version.Equals(onlineVersion,StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Local ClamAV is up-to-date.", "Version Check", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                ShowActionVersionDialog($"Local ClamAV version ({version}) is outdated. Latest version is {onlineVersion}.");
                //MessageBox.Show($"Local ClamAV version ({localVersion}) is outdated. Latest version is {onlineVersion}.", "Version Check", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        static void ShowActionVersionDialog(string msg)
        {
            DialogResult dialogResult = MessageBox.Show(
                msg,
                "Version Check",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                NavigateToBrowser("https://www.clamav.net/");
            }
            else
            {
                //keep current
            }
        }
        private static void NavigateToBrowser(string url)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening web browser: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        static string GetLocalClamAVVersion()
        {
            try
            {
                string clamscanPath = @"C:\Program Files\ClamAV\clamscan.exe";

                // Create a process start info
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = clamscanPath,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    Arguments = "--version"
                };

                // Create a process to run the clamscan command
                using (Process process = new Process { StartInfo = psi })
                {
                    process.Start();

                    // Capture the output
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (string.IsNullOrEmpty(error))
                    {
                        return output.Trim();
                    }
                    else
                    {
                        return "Error: " + error.Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                return "Exception: " + ex.Message;
            }
        }
        private string GetOnlineClamAVVersion()
        {
            try
            {
                string apiUrl = "https://api.github.com/repos/Cisco-Talos/clamav-devel/releases/latest";
                using (WebClient client = new WebClient())
                {
                    client.Headers.Add("User-Agent", "request");
                    string response = client.DownloadString(apiUrl);
                    string versionPattern = @"""tag_name"":""([^""]+)""";
                    Match match = Regex.Match(response, versionPattern);
                    if (match.Success)
                    {
                        return match.Groups[1].Value;
                    }
                    else
                    {
                        throw new Exception("Unable to parse GitHub API response.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching online ClamAV version: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "N/A";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            SummaryForm summaryForm = new SummaryForm();
            summaryForm.Show();
        }
    }
}
