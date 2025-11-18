namespace Projeto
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
            label1 = new Label();
            folderBrowserDialog1 = new FolderBrowserDialog();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            textLado = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label8 = new Label();
            label9 = new Label();
            textBase = new TextBox();
            textAltura = new TextBox();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AllowDrop = true;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(71, 24);
            label1.Name = "label1";
            label1.Size = new Size(327, 37);
            label1.TabIndex = 0;
            label1.Text = "CALCULADORA DE ÁREAS";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(40, 79);
            label2.Name = "label2";
            label2.Size = new Size(167, 28);
            label2.TabIndex = 1;
            label2.Text = "Área do Triângulo";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(56, 124);
            label3.Name = "label3";
            label3.Size = new Size(43, 20);
            label3.TabIndex = 2;
            label3.Text = "Base:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(47, 153);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 3;
            label4.Text = "Altura:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(105, 121);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(107, 154);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(36, 264);
            label5.Name = "label5";
            label5.Size = new Size(175, 28);
            label5.TabIndex = 6;
            label5.Text = "Área do Quadrado";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(36, 407);
            label6.Name = "label6";
            label6.Size = new Size(175, 28);
            label6.TabIndex = 7;
            label6.Text = "Área do Retângulo";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(47, 309);
            label7.Name = "label7";
            label7.Size = new Size(45, 20);
            label7.TabIndex = 8;
            label7.Text = "Lado:";
            // 
            // textLado
            // 
            textLado.Location = new Point(100, 306);
            textLado.Name = "textLado";
            textLado.Size = new Size(100, 23);
            textLado.TabIndex = 9;
            // 
            // button1
            // 
            button1.Location = new Point(100, 196);
            button1.Name = "button1";
            button1.Size = new Size(114, 28);
            button1.TabIndex = 10;
            button1.Text = "CALCULAR";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(97, 335);
            button2.Name = "button2";
            button2.Size = new Size(114, 28);
            button2.TabIndex = 11;
            button2.Text = "CALCULAR";
            button2.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(58, 450);
            label8.Name = "label8";
            label8.Size = new Size(43, 20);
            label8.TabIndex = 12;
            label8.Text = "Base:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(49, 485);
            label9.Name = "label9";
            label9.Size = new Size(52, 20);
            label9.TabIndex = 13;
            label9.Text = "Altura:";
            // 
            // textBase
            // 
            textBase.Location = new Point(105, 450);
            textBase.Name = "textBase";
            textBase.Size = new Size(100, 23);
            textBase.TabIndex = 14;
            // 
            // textAltura
            // 
            textAltura.Location = new Point(107, 482);
            textAltura.Name = "textAltura";
            textAltura.Size = new Size(100, 23);
            textAltura.TabIndex = 15;
            // 
            // button3
            // 
            button3.Location = new Point(97, 515);
            button3.Name = "button3";
            button3.Size = new Size(114, 28);
            button3.TabIndex = 16;
            button3.Text = "CALCULAR";
            button3.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(469, 559);
            Controls.Add(button3);
            Controls.Add(textAltura);
            Controls.Add(textBase);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textLado);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "  ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private FolderBrowserDialog folderBrowserDialog1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textLado;
        private Button button1;
        private Button button2;
        private Label label8;
        private Label label9;
        private TextBox textBase;
        private TextBox textAltura;
        private Button button3;
    }
}