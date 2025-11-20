namespace FocoC_Arduino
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
            picEstado = new PictureBox();
            btnOn = new Button();
            btnOff = new Button();
            btnConectar = new Button();
            cmbPuertos = new ComboBox();
            textBox1 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)picEstado).BeginInit();
            SuspendLayout();
            // 
            // picEstado
            // 
            picEstado.Location = new Point(253, 12);
            picEstado.Name = "picEstado";
            picEstado.Size = new Size(275, 444);
            picEstado.TabIndex = 0;
            picEstado.TabStop = false;
            // 
            // btnOn
            // 
            btnOn.Location = new Point(253, 491);
            btnOn.Name = "btnOn";
            btnOn.Size = new Size(75, 23);
            btnOn.TabIndex = 1;
            btnOn.Text = "ON";
            btnOn.UseVisualStyleBackColor = true;
            btnOn.Click += btnOn_Click;
            // 
            // btnOff
            // 
            btnOff.Location = new Point(453, 491);
            btnOff.Name = "btnOff";
            btnOff.Size = new Size(75, 23);
            btnOff.TabIndex = 2;
            btnOff.Text = "OFF";
            btnOff.UseVisualStyleBackColor = true;
            btnOff.Click += btnOff_Click;
            // 
            // btnConectar
            // 
            btnConectar.Location = new Point(351, 572);
            btnConectar.Name = "btnConectar";
            btnConectar.Size = new Size(75, 23);
            btnConectar.TabIndex = 3;
            btnConectar.Text = "Conectar";
            btnConectar.UseVisualStyleBackColor = true;
            btnConectar.Click += btnConectar_Click;
            // 
            // cmbPuertos
            // 
            cmbPuertos.FormattingEnabled = true;
            cmbPuertos.Location = new Point(12, 41);
            cmbPuertos.Name = "cmbPuertos";
            cmbPuertos.Size = new Size(121, 23);
            cmbPuertos.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 247);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(235, 23);
            textBox1.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 633);
            Controls.Add(textBox1);
            Controls.Add(cmbPuertos);
            Controls.Add(btnConectar);
            Controls.Add(btnOff);
            Controls.Add(btnOn);
            Controls.Add(picEstado);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picEstado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picEstado;
        private Button btnOn;
        private Button btnOff;
        private Button btnConectar;
        private ComboBox cmbPuertos;
        private TextBox textBox1;
    }
}
