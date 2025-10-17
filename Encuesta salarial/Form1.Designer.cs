namespace Encuesta_salarial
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
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            btnCalcularEntradaSalarial = new Button();
            btnMostrarTotal = new Button();
            textBox3 = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Location = new Point(24, 37);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 0;
            label1.Text = "Enter Sales:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Location = new Point(24, 139);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 1;
            label2.Text = "Salario Total";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Location = new Point(12, 258);
            label3.Name = "label3";
            label3.Size = new Size(149, 15);
            label3.TabIndex = 2;
            label3.Text = "Resultados De La Encuesta:";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Location = new Point(110, 35);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 3;
            textBox1.TextAlign = HorizontalAlignment.Right;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.ScrollBar;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Location = new Point(109, 137);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(100, 23);
            textBox2.TabIndex = 4;
            textBox2.TextAlign = HorizontalAlignment.Right;
            // 
            // btnCalcularEntradaSalarial
            // 
            btnCalcularEntradaSalarial.FlatStyle = FlatStyle.Flat;
            btnCalcularEntradaSalarial.Location = new Point(90, 84);
            btnCalcularEntradaSalarial.Name = "btnCalcularEntradaSalarial";
            btnCalcularEntradaSalarial.Size = new Size(91, 26);
            btnCalcularEntradaSalarial.TabIndex = 5;
            btnCalcularEntradaSalarial.Text = "Calcular";
            btnCalcularEntradaSalarial.UseVisualStyleBackColor = true;
            // 
            // btnMostrarTotal
            // 
            btnMostrarTotal.FlatStyle = FlatStyle.Flat;
            btnMostrarTotal.Location = new Point(90, 190);
            btnMostrarTotal.Name = "btnMostrarTotal";
            btnMostrarTotal.Size = new Size(91, 30);
            btnMostrarTotal.TabIndex = 6;
            btnMostrarTotal.Text = "MostrarTotal";
            btnMostrarTotal.UseVisualStyleBackColor = true;
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.Location = new Point(52, 288);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(190, 249);
            textBox3.TabIndex = 7;
            textBox3.TextAlign = HorizontalAlignment.Right;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(329, 574);
            Controls.Add(textBox3);
            Controls.Add(btnMostrarTotal);
            Controls.Add(btnCalcularEntradaSalarial);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Encuesta salarial";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button btnCalcularEntradaSalarial;
        private Button btnMostrarTotal;
        private TextBox textBox3;
    }
}
