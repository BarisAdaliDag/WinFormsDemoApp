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
            btnPlayAgain = new Button();
            btnNewRound = new Button();
            btnClose = new Button();
            SuspendLayout();
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(177, 162);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(104, 43);
            btnPlay.TabIndex = 0;
            btnPlay.Text = "Play";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnPlayAgain
            // 
            btnPlayAgain.Location = new Point(357, 104);
            btnPlayAgain.Name = "btnPlayAgain";
            btnPlayAgain.Size = new Size(104, 43);
            btnPlayAgain.TabIndex = 1;
            btnPlayAgain.Text = "Play Again";
            btnPlayAgain.UseVisualStyleBackColor = true;
            // 
            // btnNewRound
            // 
            btnNewRound.Location = new Point(357, 162);
            btnNewRound.Name = "btnNewRound";
            btnNewRound.Size = new Size(104, 43);
            btnNewRound.TabIndex = 2;
            btnNewRound.Text = "New Round";
            btnNewRound.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(357, 220);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(104, 43);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClose);
            Controls.Add(btnNewRound);
            Controls.Add(btnPlayAgain);
            Controls.Add(btnPlay);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bank Application";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnPlay;
        private Button btnPlayAgain;
        private Button btnNewRound;
        private Button btnClose;
    }
}
