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

namespace MusicApp
{
    public partial class Form1 : Form
    {
        private DriveInfo[] drives;
        public Form1()
        {
            InitializeComponent();
            loadDrive();
        }

        private void loadDrive()
        {
            drives = DriveInfo.GetDrives();
            foreach(DriveInfo d in drives)
            {
                cb_drive.Items.Add(d.Name);
            }
        }

        private void cb_drive_SelectedIndexChanged(object sender, EventArgs e)
        {
            cb_folder.Items.Clear();
            if (cb_drive.SelectedIndex == -1) return;

            DirectoryInfo directory = new DirectoryInfo(cb_drive.Text);
            DirectoryInfo[] directories = directory.GetDirectories("*.*");
            FileInfo[] files = directory.GetFiles();
            foreach(DirectoryInfo d in directories)
            {
                cb_folder.Items.Add(d.Name);
            }
        }

        private void cb_folder_SelectedIndexChanged(object sender, EventArgs e)
        {
            lb_file.Items.Clear();
            if(cb_folder.SelectedIndex == -1) return;

            string[] files = Directory.GetFiles(cb_drive.Text + cb_folder.Text);
            foreach(string file in files)
            {
                lb_file.Items.Add(file);
            }
        }

        private void lb_file_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lb_file.SelectedIndex == -1) return;

            string filePath = lb_file.SelectedItem.ToString();

            WMP.URL = filePath;
            WMP.Ctlcontrols.play();

            string lyricPath = Path.ChangeExtension(filePath, ".txt");
            if(File.Exists(lyricPath))
            {
                using (FileStream fs = new FileStream(lyricPath, FileMode.Open, FileAccess.Read))
                using (StreamReader rd = new StreamReader(fs, Encoding.UTF8))
                {
                    string val = rd.ReadToEnd();
                    rtxt_lyrics.Text = val;
                }
            }
            else
            {
                rtxt_lyrics.Text = "Không tìm thấy file lời bài hát";
            }
        }

        
    }
}
