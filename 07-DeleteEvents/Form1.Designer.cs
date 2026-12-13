namespace WinFormsDemo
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
            btnPlay = new Button();
            button1 = new Button();
            btnCancel = new Button();
            btnHello = new Button();
            BtnOpen = new Button();
            SuspendLayout();
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(324, 136);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(104, 43);
            btnPlay.TabIndex = 0;
            btnPlay.Text = "Play";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Location = new Point(501, 136);
            button1.Name = "button1";
            button1.Size = new Size(124, 43);
            button1.TabIndex = 1;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(324, 206);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 47);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "button2";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += ButtonCancelOperation_Click;
            // 
            // btnHello
            // 
            btnHello.Location = new Point(515, 244);
            btnHello.Name = "btnHello";
            btnHello.Size = new Size(103, 36);
            btnHello.TabIndex = 3;
            btnHello.Text = "Hello";
            btnHello.UseVisualStyleBackColor = true;
            // 
            // BtnOpen
            // 
            BtnOpen.Location = new Point(59, 203);
            BtnOpen.Name = "BtnOpen";
            BtnOpen.Size = new Size(114, 53);
            BtnOpen.TabIndex = 4;
            BtnOpen.Text = "button2";
            BtnOpen.UseVisualStyleBackColor = true;
            BtnOpen.Click += btnOpen_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(BtnOpen);
            Controls.Add(btnHello);
            Controls.Add(btnCancel);
            Controls.Add(button1);
            Controls.Add(btnPlay);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bank Application";
            ResumeLayout(false);
        }

        #endregion

        private Button btnPlay;
        private Button button1;
        private Button btnCancel;
        private Button btnHello;
        private Button BtnOpen;
    }
}
