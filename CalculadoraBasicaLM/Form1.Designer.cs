namespace CalculadoraBasicaLM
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
            components = new System.ComponentModel.Container();
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            btnSumar = new Button();
            btnRestar = new Button();
            btnMultiplicar = new Button();
            btnDividir = new Button();
            errorEncontrado = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorEncontrado).BeginInit();
            SuspendLayout();
            //
            // txtNum1
            //
            txtNum1.Location = new Point(97, 103);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(194, 23);
            txtNum1.TabIndex = 0;
            //
            // txtNum2
            //
            txtNum2.Location = new Point(97, 175);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(194, 23);
            txtNum2.TabIndex = 1;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(97, 85);
            label1.Name = "label1";
            label1.Size = new Size(70, 15);
            label1.TabIndex = 2;
            label1.Text = "1er Número";
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Location = new Point(97, 157);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 3;
            label2.Text = "2do. Número";
            //
            // btnSumar
            //
            btnSumar.Location = new Point(338, 65);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(92, 23);
            btnSumar.TabIndex = 4;
            btnSumar.Text = "SUMAR";
            btnSumar.UseVisualStyleBackColor = true;
            btnSumar.Click += btnSumar_Click;
            //
            // btnRestar
            //
            btnRestar.Location = new Point(338, 103);
            btnRestar.Name = "btnRestar";
            btnRestar.Size = new Size(92, 23);
            btnRestar.TabIndex = 5;
            btnRestar.Text = "RESTAR";
            btnRestar.UseVisualStyleBackColor = true;
            btnRestar.Click += btnRestar_Click;
            //
            // btnMultiplicar
            //
            btnMultiplicar.Location = new Point(338, 149);
            btnMultiplicar.Name = "btnMultiplicar";
            btnMultiplicar.Size = new Size(92, 23);
            btnMultiplicar.TabIndex = 6;
            btnMultiplicar.Text = "MULTIPLICAR";
            btnMultiplicar.UseVisualStyleBackColor = true;
            btnMultiplicar.Click += btnMultiplicar_Click;
            //
            // btnDividir
            //
            btnDividir.Location = new Point(338, 190);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(92, 23);
            btnDividir.TabIndex = 7;
            btnDividir.Text = "DIVIDIR";
            btnDividir.UseVisualStyleBackColor = true;
            btnDividir.Click += btnDividir_Click;
            //
            // errorEncontrado
            //
            errorEncontrado.ContainerControl = this;
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(528, 313);
            Controls.Add(btnDividir);
            Controls.Add(btnMultiplicar);
            Controls.Add(btnRestar);
            Controls.Add(btnSumar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            Name = "Form1";
            Text = "Calculadora";
            ((System.ComponentModel.ISupportInitialize)errorEncontrado).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNum1;
        private TextBox txtNum2;
        private Label label1;
        private Label label2;
        private Button btnSumar;
        private Button btnRestar;
        private Button btnMultiplicar;
        private Button btnDividir;
        private ErrorProvider errorEncontrado;
    }
}
