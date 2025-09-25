namespace MusicApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.cb_drive = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cb_folder = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lb_file = new System.Windows.Forms.ListBox();
            this.rtxt_lyrics = new System.Windows.Forms.RichTextBox();
            this.WMP = new AxWMPLib.AxWindowsMediaPlayer();
            ((System.ComponentModel.ISupportInitialize)(this.WMP)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label1.Location = new System.Drawing.Point(36, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ổ đĩa";
            // 
            // cb_drive
            // 
            this.cb_drive.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cb_drive.FormattingEnabled = true;
            this.cb_drive.Location = new System.Drawing.Point(131, 30);
            this.cb_drive.Name = "cb_drive";
            this.cb_drive.Size = new System.Drawing.Size(200, 28);
            this.cb_drive.TabIndex = 1;
            this.cb_drive.SelectedIndexChanged += new System.EventHandler(this.cb_drive_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label2.Location = new System.Drawing.Point(36, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Thư mục";
            // 
            // cb_folder
            // 
            this.cb_folder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cb_folder.FormattingEnabled = true;
            this.cb_folder.Location = new System.Drawing.Point(131, 87);
            this.cb_folder.Name = "cb_folder";
            this.cb_folder.Size = new System.Drawing.Size(200, 28);
            this.cb_folder.TabIndex = 2;
            this.cb_folder.SelectedIndexChanged += new System.EventHandler(this.cb_folder_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.label3.Location = new System.Drawing.Point(36, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 24);
            this.label3.TabIndex = 4;
            this.label3.Text = "Tập tin";
            // 
            // lb_file
            // 
            this.lb_file.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lb_file.FormattingEnabled = true;
            this.lb_file.ItemHeight = 20;
            this.lb_file.Location = new System.Drawing.Point(40, 192);
            this.lb_file.Name = "lb_file";
            this.lb_file.Size = new System.Drawing.Size(296, 244);
            this.lb_file.TabIndex = 3;
            this.lb_file.SelectedIndexChanged += new System.EventHandler(this.lb_file_SelectedIndexChanged);
            // 
            // rtxt_lyrics
            // 
            this.rtxt_lyrics.Location = new System.Drawing.Point(399, 30);
            this.rtxt_lyrics.Name = "rtxt_lyrics";
            this.rtxt_lyrics.ReadOnly = true;
            this.rtxt_lyrics.Size = new System.Drawing.Size(367, 647);
            this.rtxt_lyrics.TabIndex = 7;
            this.rtxt_lyrics.Text = "";
            // 
            // WMP
            // 
            this.WMP.Enabled = true;
            this.WMP.Location = new System.Drawing.Point(31, 367);
            this.WMP.Name = "WMP";
            this.WMP.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("WMP.OcxState")));
            this.WMP.Size = new System.Drawing.Size(224, 222);
            this.WMP.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(810, 780);
            this.Controls.Add(this.rtxt_lyrics);
            this.Controls.Add(this.WMP);
            this.Controls.Add(this.lb_file);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cb_folder);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cb_drive);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.WMP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cb_drive;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cb_folder;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox lb_file;
        private AxWMPLib.AxWindowsMediaPlayer WMP;
        private System.Windows.Forms.RichTextBox rtxt_lyrics;
    }
}

