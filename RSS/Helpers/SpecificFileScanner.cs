using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ClamAV.Net;
using ClamAV.Net.Client;
using ClamAV.Net.Exceptions;
using Microsoft.EntityFrameworkCore.Metadata;
using nClam.Net;
using RSS.Models;


namespace RSS.Helpers
{
    public class SpecificFileScanner
    {
        public static async Task<List<ScanResult>> RunClamScanAsync(string folderPath)
        {
            List<ScanResult> scanResults = new List<ScanResult>();
            try
            {
                if (Directory.GetDirectories(folderPath).Length > 0)
                {
                    var subfloders = Directory.GetDirectories(folderPath);

                    foreach (var dir in subfloders)
                    {
                        if (Directory.Exists(dir))
                        {
                            try
                            {
                                var files = Directory.GetFiles(dir);
                                foreach (var file in files)
                                {
                                    try
                                    {
                                        FileAttributes attributes = File.GetAttributes(file);
                                        await Task.Delay(250);
                                        if ((attributes & FileAttributes.Temporary) != FileAttributes.Temporary
                                             && (attributes & FileAttributes.Hidden) != FileAttributes.Hidden
                                             && (attributes & FileAttributes.System) != FileAttributes.System)
                                        {
                                            FileInfo info = new FileInfo(file);
                                            if (info.Length < 26214400)
                                            {
                                                try
                                                {
                                                    var scanwithServedr = await ScanWithCalmAvServer(file);
                                                    if (scanwithServedr.Result != ClamScanResults.Clean)
                                                    {
                                                        scanResults.Add(new ScanResult()
                                                        {
                                                            FileName = info.Name,
                                                            FilePath = file,
                                                            VirusName = scanwithServedr.RawResult

                                                        });
                                                    }
                                                }
                                                catch (ClamAvException ex)
                                                {
                                                    Console.WriteLine($"Error scanning file: {ex.Message}");
                                                }
                                            }
                                        }

                                    }
                                    catch (Exception ex)
                                    {
                                        continue;
                                    }

                                }

                            }
                            catch(Exception ex)
                            {
                                continue;
                            }
                            

                            
                        }


                    }
                    var files1 = Directory.GetFiles(folderPath);
                    foreach (var file in files1)
                    {
                        FileInfo info = new FileInfo(file);
                        if (info.Length < 26214400)
                        {
                            try
                            {
                                FileAttributes attributes = File.GetAttributes(file);
                                await Task.Delay(650);
                                if ((attributes & FileAttributes.Temporary) != FileAttributes.Temporary
                                    && (attributes & FileAttributes.Hidden) != FileAttributes.Hidden
                                    && (attributes & FileAttributes.System) != FileAttributes.System
                                    && (attributes & FileAttributes.Archive) != FileAttributes.Temporary)
                                {

                                    var scanwithServedr = await ScanWithCalmAvServer(file);
                                    if (scanwithServedr.Result != ClamScanResults.Clean)
                                    {
                                        scanResults.Add(new ScanResult()
                                        {
                                            FileName = info.Name,
                                            FilePath = file,
                                            VirusName = scanwithServedr.RawResult

                                        });
                                        //results.Add(scanwithServedr);
                                    }

                                }

                            }
                            catch (ClamAvException ex)
                            {
                                Console.WriteLine($"Error scanning file: {ex.Message}");
                            }
                        }
                    }
                }
                else
                {
                    var files = Directory.GetFiles(folderPath);

                    foreach (var file in files)
                    {
                        FileInfo info = new FileInfo(file);
                        if (info.Length < 26214400)
                        {
                            try
                            {
                                FileAttributes attributes = File.GetAttributes(file);
                                await Task.Delay(650);
                                if ((attributes & FileAttributes.Temporary) != FileAttributes.Temporary
                                    && (attributes & FileAttributes.Hidden) != FileAttributes.Hidden
                                    && (attributes & FileAttributes.System) != FileAttributes.System
                                    && (attributes & FileAttributes.Archive) != FileAttributes.Temporary)
                                {

                                    var scanwithServedr = await ScanWithCalmAvServer(file);
                                    if (scanwithServedr.Result != ClamScanResults.Clean)
                                    {
                                        scanResults.Add(new ScanResult()
                                        {
                                            FileName = info.Name,
                                            FilePath = file,
                                            VirusName = scanwithServedr.RawResult

                                        });
                                        //results.Add(scanwithServedr);
                                    }

                                }

                            }
                            catch (ClamAvException ex)
                            {
                                Console.WriteLine($"Error scanning file: {ex.Message}");
                            }
                        }
                    }
                }

                return scanResults;
            }
            catch (Exception ex)
            {
                return null;
                //MessageBox.Show($"Error running ClamAV: {ex.Message}");
            }
        }
        public static async Task<ClamScanResult> ScanWithCalmAvServer(string file)
        {
            var clam = new ClamClient("127.0.0.1", 3310);
            var scanResult = await clam.SendAndScanFileAsync(file);
            return (scanResult);
        }
    }
}
