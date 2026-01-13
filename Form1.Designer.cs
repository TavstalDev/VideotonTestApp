namespace Tavstal.VideotonTestApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            StartBtn = new Button();
            StopBtn = new Button();
            OutPutTB = new TextBox();
            SaveBtn = new Button();
            SuspendLayout();
            // 
            // StartBtn
            // 
            StartBtn.Location = new Point(12, 263);
            StartBtn.Name = "StartBtn";
            StartBtn.Size = new Size(98, 44);
            StartBtn.TabIndex = 0;
            StartBtn.Text = "Start";
            StartBtn.UseVisualStyleBackColor = true;
            StartBtn.Click += StartBtn_Click;
            // 
            // StopBtn
            // 
            StopBtn.Enabled = false;
            StopBtn.Location = new Point(220, 263);
            StopBtn.Name = "StopBtn";
            StopBtn.Size = new Size(98, 44);
            StopBtn.TabIndex = 1;
            StopBtn.Text = "Stop";
            StopBtn.UseVisualStyleBackColor = true;
            StopBtn.Click += StopBtn_Click;
            // 
            // OutPutTB
            // 
            OutPutTB.Location = new Point(12, 12);
            OutPutTB.Multiline = true;
            OutPutTB.Name = "OutPutTB";
            OutPutTB.ScrollBars = ScrollBars.Vertical;
            OutPutTB.Size = new Size(306, 232);
            OutPutTB.TabIndex = 2;
            // 
            // SaveBtn
            // 
            SaveBtn.Location = new Point(116, 263);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(98, 44);
            SaveBtn.TabIndex = 3;
            SaveBtn.Text = "Mentés";
            SaveBtn.UseVisualStyleBackColor = true;
            SaveBtn.Click += SaveBtn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(330, 319);
            Controls.Add(SaveBtn);
            Controls.Add(OutPutTB);
            Controls.Add(StopBtn);
            Controls.Add(StartBtn);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Álláshirdetés tesztfeladat";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button StartBtn;
        private Button StopBtn;
        private TextBox OutPutTB;
        private Button SaveBtn;
    }
}
