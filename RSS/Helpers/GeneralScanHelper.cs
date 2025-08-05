using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace RSS.Helpers
{
    public class GeneralScanHelper
    {
        public static void CallRssScanner()
        {
            static void Main()
            {
                // Adjust the path to the clamscan executable based on your system
                string clamscanPath = "/usr/bin/clamscan";  // Example path for Linux, adjust for Windows
                string outputPath = "scan_results.txt";

                RunClamScan(clamscanPath, outputPath);
            }

        }
        public static void ScanFileWithClamAV(string filePath)
        {
            string command = $"clamscan --detect-pua --detect-structured {filePath}";

            using (Process process = new Process())
            {
                process.StartInfo.FileName = "bash"; // Use the appropriate shell (e.g., cmd.exe on Windows)
                process.StartInfo.Arguments = $"-c \"{command}\"";
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;

                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                // Process the output as needed
                Console.WriteLine(output);
            }
        }
        public static void RunClamScan(string clamscanPath, string outputPath)
        {
            try
            {
                using (Process process = new Process())
                {
                    process.StartInfo.FileName = clamscanPath;
                    process.StartInfo.Arguments = $"--recursive / > {outputPath}";
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.RedirectStandardOutput = true;

                    process.Start();
                    process.WaitForExit();

                    Console.WriteLine("Scan completed. Results saved to " + outputPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error running ClamAV: {ex.Message}");
            }
        }
    }
}
