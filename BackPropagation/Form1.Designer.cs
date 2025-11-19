namespace BackPropagation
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label1 = new Label();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            textBox9 = new TextBox();
            textBox10 = new TextBox();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 15F);
            textBox1.Location = new Point(59, 121);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(175, 34);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 15F);
            textBox2.Location = new Point(59, 169);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(175, 34);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 15F);
            textBox3.Location = new Point(308, 150);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(175, 34);
            textBox3.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(36, 248);
            button1.Name = "button1";
            button1.Size = new Size(157, 70);
            button1.TabIndex = 3;
            button1.Text = "create BPNN";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(211, 248);
            button2.Name = "button2";
            button2.Size = new Size(157, 70);
            button2.TabIndex = 4;
            button2.Text = "Train";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(392, 248);
            button3.Name = "button3";
            button3.Size = new Size(157, 70);
            button3.TabIndex = 5;
            button3.Text = "Test";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(215, 44);
            label1.Name = "label1";
            label1.Size = new Size(157, 45);
            label1.TabIndex = 6;
            label1.Text = "OR GATE";
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI", 15F);
            textBox4.Location = new Point(644, 103);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(175, 34);
            textBox4.TabIndex = 7;
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Segoe UI", 15F);
            textBox5.Location = new Point(644, 150);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(175, 34);
            textBox5.TabIndex = 8;
            // 
            // textBox6
            // 
            textBox6.Font = new Font("Segoe UI", 15F);
            textBox6.Location = new Point(644, 200);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(175, 34);
            textBox6.TabIndex = 9;
            // 
            // textBox7
            // 
            textBox7.Font = new Font("Segoe UI", 15F);
            textBox7.Location = new Point(644, 248);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(175, 34);
            textBox7.TabIndex = 10;
            // 
            // textBox8
            // 
            textBox8.Font = new Font("Segoe UI", 15F);
            textBox8.Location = new Point(871, 150);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(175, 34);
            textBox8.TabIndex = 11;
            textBox8.Text = "2";
            // 
            // textBox9
            // 
            textBox9.Font = new Font("Segoe UI", 15F);
            textBox9.Location = new Point(871, 220);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(175, 34);
            textBox9.TabIndex = 12;
            textBox9.Text = "100";
            // 
            // textBox10
            // 
            textBox10.Font = new Font("Segoe UI", 15F);
            textBox10.Location = new Point(1074, 180);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(175, 34);
            textBox10.TabIndex = 13;
            // 
            // button4
            // 
            button4.Location = new Point(1052, 324);
            button4.Name = "button4";
            button4.Size = new Size(157, 70);
            button4.TabIndex = 16;
            button4.Text = "Test";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(871, 324);
            button5.Name = "button5";
            button5.Size = new Size(157, 70);
            button5.TabIndex = 15;
            button5.Text = "Train";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(696, 324);
            button6.Name = "button6";
            button6.Size = new Size(157, 70);
            button6.TabIndex = 14;
            button6.Text = "create BPNN";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 24.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(871, 44);
            label2.Name = "label2";
            label2.Size = new Size(183, 45);
            label2.TabIndex = 17;
            label2.Text = "AND GATE";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(925, 123);
            label3.Name = "label3";
            label3.Size = new Size(53, 17);
            label3.TabIndex = 18;
            label3.Text = "Hidden";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(927, 197);
            label4.Name = "label4";
            label4.Size = new Size(51, 17);
            label4.TabIndex = 19;
            label4.Text = "Epochs";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1289, 445);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(button6);
            Controls.Add(textBox10);
            Controls.Add(textBox9);
            Controls.Add(textBox8);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label1;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
        private TextBox textBox9;
        private TextBox textBox10;
        private Button button4;
        private Button button5;
        private Button button6;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}
