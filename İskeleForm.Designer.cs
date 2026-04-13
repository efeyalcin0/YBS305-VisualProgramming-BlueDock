namespace _20220305048_BlueDock_V2
{
    partial class İskeleForm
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


        private void InitializeComponent()
        {
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.Lime;
            button1.Location = new Point(131, 24);
            button1.Name = "button1";
            button1.Size = new Size(75, 181);
            button1.TabIndex = 0;
            button1.Text = "İskele1";
            button1.UseVisualStyleBackColor = false;
            button1.Click += Iskele1_Basildi;
            // 
            // button2
            // 
            button2.BackColor = Color.Lime;
            button2.Location = new Point(229, 24);
            button2.Name = "button2";
            button2.Size = new Size(75, 181);
            button2.TabIndex = 1;
            button2.Text = "İskele2";
            button2.UseVisualStyleBackColor = false;
            button2.Click += Iskele2_Basildi;
            // 
            // button3
            // 
            button3.BackColor = Color.Lime;
            button3.Location = new Point(339, 24);
            button3.Name = "button3";
            button3.Size = new Size(75, 181);
            button3.TabIndex = 2;
            button3.Text = "İskele3";
            button3.UseVisualStyleBackColor = false;
            button3.Click += Iskele3_Basildi;
            // 
            // button4
            // 
            button4.BackColor = Color.Lime;
            button4.Location = new Point(450, 24);
            button4.Name = "button4";
            button4.Size = new Size(75, 181);
            button4.TabIndex = 3;
            button4.Text = "İskele4";
            button4.UseVisualStyleBackColor = false;
            button4.Click += Iskele4_Basildi;
            // 
            // button5
            // 
            button5.BackColor = Color.Lime;
            button5.Location = new Point(571, 24);
            button5.Name = "button5";
            button5.Size = new Size(75, 181);
            button5.TabIndex = 4;
            button5.Text = "İskele5";
            button5.UseVisualStyleBackColor = false;
            button5.Click += Iskele5_Basildi;
            // 
            // İskeleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 255, 255);
            ClientSize = new Size(800, 450);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "İskeleForm";
            Text = "İskeleForm";
            ResumeLayout(false);
        }

        // event handler sınıf içinde tek kez:
        private void button1_Click(object sender, EventArgs e)
        {

            throw new NotImplementedException();



            if (button1.BackColor == Color.Lime || button1.BackColor == Color.Green)

            {

                button1.BackColor = Color.Red;

                MessageBox.Show("İskele 1 rezerve edildi ve doldu!");

            }



            else

            {

                button1.BackColor = Color.Lime;

                MessageBox.Show("İskele 1 boşaltıldı, tekrar müsait.");

            }

        }

        

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        
        
}
}