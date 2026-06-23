
namespace ImageResizer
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
            this.btnChoose = new System.Windows.Forms.Button();
            this.lst = new System.Windows.Forms.ListBox();
            this.btnResize = new System.Windows.Forms.Button();
            this.prg = new System.Windows.Forms.ProgressBar();
            this.bgw = new System.ComponentModel.BackgroundWorker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nmrWidth = new System.Windows.Forms.NumericUpDown();
            this.nmrHeight = new System.Windows.Forms.NumericUpDown();
            this.lblCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nmrWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nmrHeight)).BeginInit();
            this.SuspendLayout();
            // 
            // btnChoose
            // 
            this.btnChoose.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChoose.BackColor = System.Drawing.Color.Teal;
            this.btnChoose.FlatAppearance.BorderSize = 0;
            this.btnChoose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnChoose.ForeColor = System.Drawing.Color.White;
            this.btnChoose.Location = new System.Drawing.Point(12, 12);
            this.btnChoose.Name = "btnChoose";
            this.btnChoose.Size = new System.Drawing.Size(792, 42);
            this.btnChoose.TabIndex = 0;
            this.btnChoose.Text = "Choose Images";
            this.btnChoose.UseVisualStyleBackColor = false;
            this.btnChoose.Click += new System.EventHandler(this.btnChoose_Click);
            // 
            // lst
            // 
            this.lst.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lst.BackColor = System.Drawing.SystemColors.Info;
            this.lst.FormattingEnabled = true;
            this.lst.ItemHeight = 28;
            this.lst.Location = new System.Drawing.Point(12, 60);
            this.lst.Name = "lst";
            this.lst.Size = new System.Drawing.Size(792, 284);
            this.lst.TabIndex = 1;
            this.lst.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lst_KeyDown);
            // 
            // btnResize
            // 
            this.btnResize.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnResize.BackColor = System.Drawing.Color.SeaGreen;
            this.btnResize.FlatAppearance.BorderSize = 0;
            this.btnResize.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnResize.ForeColor = System.Drawing.Color.White;
            this.btnResize.Location = new System.Drawing.Point(12, 420);
            this.btnResize.Name = "btnResize";
            this.btnResize.Size = new System.Drawing.Size(792, 42);
            this.btnResize.TabIndex = 2;
            this.btnResize.Text = "Resize Images";
            this.btnResize.UseVisualStyleBackColor = false;
            this.btnResize.Click += new System.EventHandler(this.btnResize_Click);
            // 
            // prg
            // 
            this.prg.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.prg.Location = new System.Drawing.Point(12, 473);
            this.prg.Name = "prg";
            this.prg.Size = new System.Drawing.Size(792, 23);
            this.prg.TabIndex = 3;
            // 
            // bgw
            // 
            this.bgw.WorkerReportsProgress = true;
            this.bgw.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgw_DoWork);
            this.bgw.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgw_ProgressChanged);
            this.bgw.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgw_RunWorkerCompleted);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(176, 382);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 28);
            this.label1.TabIndex = 5;
            this.label1.Text = "Width";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(430, 382);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 28);
            this.label2.TabIndex = 6;
            this.label2.Text = "Height";
            // 
            // nmrWidth
            // 
            this.nmrWidth.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nmrWidth.Location = new System.Drawing.Point(261, 378);
            this.nmrWidth.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nmrWidth.Name = "nmrWidth";
            this.nmrWidth.Size = new System.Drawing.Size(120, 36);
            this.nmrWidth.TabIndex = 7;
            this.nmrWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nmrWidth.Value = new decimal(new int[] {
            70,
            0,
            0,
            0});
            // 
            // nmrHeight
            // 
            this.nmrHeight.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nmrHeight.Location = new System.Drawing.Point(521, 378);
            this.nmrHeight.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nmrHeight.Name = "nmrHeight";
            this.nmrHeight.Size = new System.Drawing.Size(120, 36);
            this.nmrHeight.TabIndex = 9;
            this.nmrHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nmrHeight.Value = new decimal(new int[] {
            70,
            0,
            0,
            0});
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Arial", 12F);
            this.lblCount.ForeColor = System.Drawing.Color.Crimson;
            this.lblCount.Location = new System.Drawing.Point(12, 347);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(165, 23);
            this.lblCount.TabIndex = 10;
            this.lblCount.Text = "0 Image Selected";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.ClientSize = new System.Drawing.Size(816, 508);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.nmrHeight);
            this.Controls.Add(this.nmrWidth);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.prg);
            this.Controls.Add(this.btnResize);
            this.Controls.Add(this.lst);
            this.Controls.Add(this.btnChoose);
            this.Font = new System.Drawing.Font("Arial", 15F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Image Resizer";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nmrWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nmrHeight)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnChoose;
        private System.Windows.Forms.ListBox lst;
        private System.Windows.Forms.Button btnResize;
        private System.Windows.Forms.ProgressBar prg;
        private System.ComponentModel.BackgroundWorker bgw;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nmrWidth;
        private System.Windows.Forms.NumericUpDown nmrHeight;
        private System.Windows.Forms.Label lblCount;
    }
}

