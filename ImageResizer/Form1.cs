using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImageResizer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Icon = Icon.ExtractAssociatedIcon(AppDomain.CurrentDomain.FriendlyName);
        }

        private void btnChoose_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Multiselect = true;
            ofd.Filter = "Images|*.jpg;*.jpeg;*.png;";

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            lst.Items.Clear();

            foreach (string file in ofd.FileNames)
                lst.Items.Add(file);

            lblCount.Text = lst.Items.Count + " Image Selected";
        }

        private void btnResize_Click(object sender, EventArgs e)
        {
            if (lst.Items.Count <= 0)
            {
                btnChoose.PerformClick();
                return;
            }

            btnChoose.Enabled = false;
            lst.Enabled = false;

            prg.Maximum = lst.Items.Count;
            prg.Value = 0;

            if (!bgw.IsBusy)
                bgw.RunWorkerAsync();
        }

        private void bgw_DoWork(object sender, DoWorkEventArgs e)
        {
            int width = Convert.ToInt32(nmrWidth.Value);
            int height = Convert.ToInt32(nmrHeight.Value);
            string outputDir = "Images";

            if (!Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            for (int i = 0; i < lst.Items.Count; i++)
            {
                string fileName = Path.GetFileName(lst.Items[i] + "");
                string outputFile = Path.Combine(outputDir, fileName);

                using (Image image = Image.FromFile(lst.Items[i] + ""))
                using (Image newImage = new Bitmap(width, height))
                using (Graphics graphics = Graphics.FromImage(newImage))
                {
                    graphics.DrawImage(image, 0, 0, width, height);
                    newImage.Save(outputFile);
                }

                bgw.ReportProgress(i + 1);
            }
        }

        private void bgw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            prg.Value = e.ProgressPercentage;
        }

        private void bgw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            btnChoose.Enabled = true;
            lst.Enabled = true;
            MessageBox.Show("process completed successfully !", "congratulation", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lst_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                if (lst.SelectedIndex >= 0)
                {
                    lst.Items.RemoveAt(lst.SelectedIndex);
                    lblCount.Text = lst.Items.Count + " Image Selected";
                }
            }
        }
    }
}
