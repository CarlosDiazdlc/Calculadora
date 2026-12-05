namespace Calculadora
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
            tableLayoutPanel1 = new TableLayoutPanel();
            btnClear = new Button();
            btnBorrar = new Button();
            btnPotencia = new Button();
            btnRaiz = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnDivision = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnMultiplicacion = new Button();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnResta = new Button();
            btnPunto = new Button();
            btnIgual = new Button();
            btnSuma = new Button();
            btn0 = new Button();
            panel1 = new Panel();
            txtPantalla = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnClear, 0, 0);
            tableLayoutPanel1.Controls.Add(btnBorrar, 1, 0);
            tableLayoutPanel1.Controls.Add(btnPotencia, 2, 0);
            tableLayoutPanel1.Controls.Add(btnRaiz, 3, 0);
            tableLayoutPanel1.Controls.Add(btn1, 0, 1);
            tableLayoutPanel1.Controls.Add(btn2, 1, 1);
            tableLayoutPanel1.Controls.Add(btn3, 2, 1);
            tableLayoutPanel1.Controls.Add(btnDivision, 3, 1);
            tableLayoutPanel1.Controls.Add(btn4, 0, 2);
            tableLayoutPanel1.Controls.Add(btn5, 1, 2);
            tableLayoutPanel1.Controls.Add(btn6, 2, 2);
            tableLayoutPanel1.Controls.Add(btnMultiplicacion, 3, 2);
            tableLayoutPanel1.Controls.Add(btn7, 0, 3);
            tableLayoutPanel1.Controls.Add(btn8, 1, 3);
            tableLayoutPanel1.Controls.Add(btn9, 2, 3);
            tableLayoutPanel1.Controls.Add(btnResta, 3, 3);
            tableLayoutPanel1.Controls.Add(btnPunto, 1, 4);
            tableLayoutPanel1.Controls.Add(btnIgual, 2, 4);
            tableLayoutPanel1.Controls.Add(btnSuma, 3, 4);
            tableLayoutPanel1.Controls.Add(btn0, 0, 4);
            tableLayoutPanel1.Location = new Point(12, 97);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(370, 271);
            tableLayoutPanel1.TabIndex = 1;
            tableLayoutPanel1.Click += tableLayoutPanel1_Click;
            // 
            // btnClear
            // 
            btnClear.Dock = DockStyle.Fill;
            btnClear.Location = new Point(3, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(86, 48);
            btnClear.TabIndex = 0;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Dock = DockStyle.Fill;
            btnBorrar.Location = new Point(95, 3);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(86, 48);
            btnBorrar.TabIndex = 1;
            btnBorrar.Text = "DE";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnPotencia
            // 
            btnPotencia.Dock = DockStyle.Fill;
            btnPotencia.Location = new Point(187, 3);
            btnPotencia.Name = "btnPotencia";
            btnPotencia.Size = new Size(86, 48);
            btnPotencia.TabIndex = 2;
            btnPotencia.Text = "^";
            btnPotencia.UseVisualStyleBackColor = true;
            btnPotencia.Click += btnOperadores_Click;
            // 
            // btnRaiz
            // 
            btnRaiz.Dock = DockStyle.Fill;
            btnRaiz.Location = new Point(279, 3);
            btnRaiz.Name = "btnRaiz";
            btnRaiz.Size = new Size(88, 48);
            btnRaiz.TabIndex = 3;
            btnRaiz.Text = "√";
            btnRaiz.UseVisualStyleBackColor = true;
            btnRaiz.Click += btnRaiz_Click;
            // 
            // btn1
            // 
            btn1.Dock = DockStyle.Fill;
            btn1.Location = new Point(3, 57);
            btn1.Name = "btn1";
            btn1.Size = new Size(86, 48);
            btn1.TabIndex = 4;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += BotonNumero_Click;
            // 
            // btn2
            // 
            btn2.Dock = DockStyle.Fill;
            btn2.Location = new Point(95, 57);
            btn2.Name = "btn2";
            btn2.Size = new Size(86, 48);
            btn2.TabIndex = 5;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += BotonNumero_Click;
            // 
            // btn3
            // 
            btn3.Dock = DockStyle.Fill;
            btn3.Location = new Point(187, 57);
            btn3.Name = "btn3";
            btn3.Size = new Size(86, 48);
            btn3.TabIndex = 6;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += BotonNumero_Click;
            // 
            // btnDivision
            // 
            btnDivision.Dock = DockStyle.Fill;
            btnDivision.Location = new Point(279, 57);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(88, 48);
            btnDivision.TabIndex = 7;
            btnDivision.Text = "÷";
            btnDivision.UseVisualStyleBackColor = true;
            btnDivision.Click += btnOperadores_Click;
            // 
            // btn4
            // 
            btn4.Dock = DockStyle.Fill;
            btn4.Location = new Point(3, 111);
            btn4.Name = "btn4";
            btn4.Size = new Size(86, 48);
            btn4.TabIndex = 8;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += BotonNumero_Click;
            // 
            // btn5
            // 
            btn5.Dock = DockStyle.Fill;
            btn5.Location = new Point(95, 111);
            btn5.Name = "btn5";
            btn5.Size = new Size(86, 48);
            btn5.TabIndex = 9;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += BotonNumero_Click;
            // 
            // btn6
            // 
            btn6.Dock = DockStyle.Fill;
            btn6.Location = new Point(187, 111);
            btn6.Name = "btn6";
            btn6.Size = new Size(86, 48);
            btn6.TabIndex = 10;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += BotonNumero_Click;
            // 
            // btnMultiplicacion
            // 
            btnMultiplicacion.Dock = DockStyle.Fill;
            btnMultiplicacion.Location = new Point(279, 111);
            btnMultiplicacion.Name = "btnMultiplicacion";
            btnMultiplicacion.Size = new Size(88, 48);
            btnMultiplicacion.TabIndex = 11;
            btnMultiplicacion.Text = "X";
            btnMultiplicacion.UseVisualStyleBackColor = true;
            btnMultiplicacion.Click += btnOperadores_Click;
            // 
            // btn7
            // 
            btn7.Dock = DockStyle.Fill;
            btn7.Location = new Point(3, 165);
            btn7.Name = "btn7";
            btn7.Size = new Size(86, 48);
            btn7.TabIndex = 12;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += BotonNumero_Click;
            // 
            // btn8
            // 
            btn8.Dock = DockStyle.Fill;
            btn8.Location = new Point(95, 165);
            btn8.Name = "btn8";
            btn8.Size = new Size(86, 48);
            btn8.TabIndex = 13;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += BotonNumero_Click;
            // 
            // btn9
            // 
            btn9.Dock = DockStyle.Fill;
            btn9.Location = new Point(187, 165);
            btn9.Name = "btn9";
            btn9.Size = new Size(86, 48);
            btn9.TabIndex = 14;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += BotonNumero_Click;
            // 
            // btnResta
            // 
            btnResta.Dock = DockStyle.Fill;
            btnResta.Location = new Point(279, 165);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(88, 48);
            btnResta.TabIndex = 15;
            btnResta.Text = "-";
            btnResta.UseVisualStyleBackColor = true;
            btnResta.Click += btnOperadores_Click;
            // 
            // btnPunto
            // 
            btnPunto.Dock = DockStyle.Fill;
            btnPunto.Location = new Point(95, 219);
            btnPunto.Name = "btnPunto";
            btnPunto.Size = new Size(86, 49);
            btnPunto.TabIndex = 17;
            btnPunto.Text = ".";
            btnPunto.UseVisualStyleBackColor = true;
            btnPunto.Click += btnPunto_Click;
            // 
            // btnIgual
            // 
            btnIgual.Dock = DockStyle.Fill;
            btnIgual.Location = new Point(187, 219);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(86, 49);
            btnIgual.TabIndex = 18;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = true;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnSuma
            // 
            btnSuma.Dock = DockStyle.Fill;
            btnSuma.Location = new Point(279, 219);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(88, 49);
            btnSuma.TabIndex = 19;
            btnSuma.Text = "+";
            btnSuma.UseVisualStyleBackColor = true;
            btnSuma.Click += btnOperadores_Click;
            // 
            // btn0
            // 
            btn0.Dock = DockStyle.Fill;
            btn0.Location = new Point(3, 219);
            btn0.Name = "btn0";
            btn0.Size = new Size(86, 49);
            btn0.TabIndex = 20;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += BotonNumero_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtPantalla);
            panel1.Location = new Point(15, 40);
            panel1.Name = "panel1";
            panel1.Size = new Size(364, 51);
            panel1.TabIndex = 2;
            // 
            // txtPantalla
            // 
            txtPantalla.Dock = DockStyle.Fill;
            txtPantalla.Font = new Font("Segoe UI", 24F);
            txtPantalla.Location = new Point(0, 0);
            txtPantalla.Name = "txtPantalla";
            txtPantalla.ReadOnly = true;
            txtPantalla.Size = new Size(364, 50);
            txtPantalla.TabIndex = 0;
            txtPantalla.TabStop = false;
            txtPantalla.Text = "0";
            txtPantalla.TextAlign = HorizontalAlignment.Right;
            txtPantalla.TextChanged += textBox1_TextChanged_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(394, 412);
            Controls.Add(panel1);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnClear;
        private Button btnBorrar;
        private Button btnPotencia;
        private Button btnRaiz;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnDivision;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnMultiplicacion;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnResta;
        private Button btnPunto;
        private Button btnIgual;
        private Button btnSuma;
        private Button btn0;
        private Panel panel1;
        private TextBox txtPantalla;
    }
}
