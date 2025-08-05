using System;
using System.Windows.Forms;

class ProgressDialog : IDisposable
{
    private Form form;
    private Label label;
    private System.Windows.Forms.Timer timer;
    private int secondsElapsed;

    public ProgressDialog()
    {
        form = new Form
        {
            Size = new System.Drawing.Size(450, 300),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterScreen,
            MaximizeBox = true,
            MinimizeBox = true,
            ControlBox = true
        };

        label = new Label
        {
            Text = "Scanning...",
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill
        };

        timer = new System.Windows.Forms.Timer
        {
            Interval = 1000  // Set the timer interval to 1 second (1000 milliseconds)
        };

        timer.Tick += Timer_Tick;

        form.Controls.Add(label);
    }

    public void Show(string message)
    {
        label.Text = message;
        secondsElapsed = 0;  // Reset the timer
        timer.Start();  // Start the timer
        form.Show();
        Application.DoEvents();
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        secondsElapsed++;
        UpdateMessage();
    }

    private void UpdateMessage()
    {
        label.Text = $"Scanning... Elapsed Time: {secondsElapsed} seconds";
    }

    public void Close()
    {
        timer.Stop();  // Stop the timer before closing the form
        //form.Close();
        //form.Dispose();
    }

    public void Dispose()
    {
        form.Dispose();
    }
}
