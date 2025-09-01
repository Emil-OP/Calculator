namespace calculadora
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            spltCBody = new SplitContainer();
            splitContainer3 = new SplitContainer();
            tableLayoutPanel3 = new TableLayoutPanel();
            lblEcuacion = new Label();
            lblTotal = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            btnIgual = new Button();
            btnSumar = new Button();
            btnDecimal = new Button();
            btn0 = new Button();
            btnNegativo = new Button();
            btnRestar = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btnMulti = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btnDividir = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btnBorrar = new Button();
            btnClear = new Button();
            btnRaiz = new Button();
            btnCuadrado = new Button();
            splitContainer2 = new SplitContainer();
            lblHistorial = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnHistorial4 = new Button();
            btnHistorial3 = new Button();
            btnHistorial2 = new Button();
            btnHistorial1 = new Button();
            splitContainer1 = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)spltCBody).BeginInit();
            spltCBody.Panel1.SuspendLayout();
            spltCBody.Panel2.SuspendLayout();
            spltCBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.Panel2.SuspendLayout();
            splitContainer3.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // spltCBody
            // 
            spltCBody.Dock = DockStyle.Fill;
            spltCBody.Location = new Point(0, 0);
            spltCBody.Name = "spltCBody";
            // 
            // spltCBody.Panel1
            // 
            spltCBody.Panel1.Controls.Add(splitContainer3);
            // 
            // spltCBody.Panel2
            // 
            spltCBody.Panel2.Controls.Add(splitContainer2);
            spltCBody.Size = new Size(800, 450);
            spltCBody.SplitterDistance = 462;
            spltCBody.TabIndex = 0;
            // 
            // splitContainer3
            // 
            splitContainer3.Dock = DockStyle.Fill;
            splitContainer3.Location = new Point(0, 0);
            splitContainer3.Name = "splitContainer3";
            splitContainer3.Orientation = Orientation.Horizontal;
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.Controls.Add(tableLayoutPanel3);
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.Controls.Add(tableLayoutPanel2);
            splitContainer3.Size = new Size(462, 450);
            splitContainer3.SplitterDistance = 192;
            splitContainer3.TabIndex = 0;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(lblEcuacion, 0, 0);
            tableLayoutPanel3.Controls.Add(lblTotal, 0, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 41.6666679F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 58.3333321F));
            tableLayoutPanel3.Size = new Size(462, 192);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // lblEcuacion
            // 
            lblEcuacion.Dock = DockStyle.Fill;
            lblEcuacion.Font = new Font("Segoe UI", 14F);
            lblEcuacion.ForeColor = Color.Silver;
            lblEcuacion.Location = new Point(3, 0);
            lblEcuacion.Name = "lblEcuacion";
            lblEcuacion.Padding = new Padding(0, 0, 10, 0);
            lblEcuacion.Size = new Size(456, 80);
            lblEcuacion.TabIndex = 0;
            lblEcuacion.TextAlign = ContentAlignment.BottomRight;
            // 
            // lblTotal
            // 
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Segoe UI", 28F);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(3, 80);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(456, 112);
            lblTotal.TabIndex = 1;
            lblTotal.TextAlign = ContentAlignment.TopRight;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 5;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.Controls.Add(btnIgual, 4, 0);
            tableLayoutPanel2.Controls.Add(btnSumar, 3, 4);
            tableLayoutPanel2.Controls.Add(btnDecimal, 2, 4);
            tableLayoutPanel2.Controls.Add(btn0, 1, 4);
            tableLayoutPanel2.Controls.Add(btnNegativo, 0, 4);
            tableLayoutPanel2.Controls.Add(btnRestar, 3, 3);
            tableLayoutPanel2.Controls.Add(btn3, 2, 3);
            tableLayoutPanel2.Controls.Add(btn2, 1, 3);
            tableLayoutPanel2.Controls.Add(btn1, 0, 3);
            tableLayoutPanel2.Controls.Add(btnMulti, 3, 2);
            tableLayoutPanel2.Controls.Add(btn6, 2, 2);
            tableLayoutPanel2.Controls.Add(btn5, 1, 2);
            tableLayoutPanel2.Controls.Add(btn4, 0, 2);
            tableLayoutPanel2.Controls.Add(btnDividir, 3, 1);
            tableLayoutPanel2.Controls.Add(btn9, 2, 1);
            tableLayoutPanel2.Controls.Add(btn8, 1, 1);
            tableLayoutPanel2.Controls.Add(btn7, 0, 1);
            tableLayoutPanel2.Controls.Add(btnBorrar, 3, 0);
            tableLayoutPanel2.Controls.Add(btnClear, 2, 0);
            tableLayoutPanel2.Controls.Add(btnRaiz, 1, 0);
            tableLayoutPanel2.Controls.Add(btnCuadrado, 0, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Font = new Font("Segoe UI", 18F);
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 5;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(462, 254);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // btnIgual
            // 
            btnIgual.BackColor = Color.FromArgb(152, 151, 147);
            btnIgual.Dock = DockStyle.Fill;
            btnIgual.FlatAppearance.BorderSize = 0;
            btnIgual.FlatStyle = FlatStyle.Flat;
            btnIgual.Font = new Font("Segoe UI", 18F);
            btnIgual.ForeColor = Color.WhiteSmoke;
            btnIgual.Location = new Point(371, 3);
            btnIgual.Name = "btnIgual";
            tableLayoutPanel2.SetRowSpan(btnIgual, 5);
            btnIgual.Size = new Size(88, 248);
            btnIgual.TabIndex = 21;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = false;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnSumar
            // 
            btnSumar.BackColor = Color.FromArgb(60, 60, 60);
            btnSumar.Dock = DockStyle.Fill;
            btnSumar.FlatAppearance.BorderSize = 0;
            btnSumar.FlatStyle = FlatStyle.Flat;
            btnSumar.Font = new Font("Segoe UI", 18F);
            btnSumar.ForeColor = Color.White;
            btnSumar.Location = new Point(279, 203);
            btnSumar.Name = "btnSumar";
            btnSumar.Size = new Size(86, 48);
            btnSumar.TabIndex = 20;
            btnSumar.Text = "+";
            btnSumar.UseVisualStyleBackColor = false;
            btnSumar.Click += btnSumar_Click;
            // 
            // btnDecimal
            // 
            btnDecimal.BackColor = Color.FromArgb(50, 50, 50);
            btnDecimal.Dock = DockStyle.Fill;
            btnDecimal.FlatAppearance.BorderSize = 0;
            btnDecimal.FlatStyle = FlatStyle.Flat;
            btnDecimal.Font = new Font("Segoe UI", 18F);
            btnDecimal.ForeColor = Color.White;
            btnDecimal.Location = new Point(187, 203);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(86, 48);
            btnDecimal.TabIndex = 19;
            btnDecimal.Text = ".";
            btnDecimal.UseVisualStyleBackColor = false;
            btnDecimal.Click += btnDecimal_Click;
            // 
            // btn0
            // 
            btn0.BackColor = Color.FromArgb(50, 50, 50);
            btn0.Dock = DockStyle.Fill;
            btn0.FlatAppearance.BorderSize = 0;
            btn0.FlatStyle = FlatStyle.Flat;
            btn0.Font = new Font("Segoe UI", 18F);
            btn0.ForeColor = Color.White;
            btn0.Location = new Point(95, 203);
            btn0.Name = "btn0";
            btn0.Size = new Size(86, 48);
            btn0.TabIndex = 18;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = false;
            btn0.Click += btn0_Click;
            // 
            // btnNegativo
            // 
            btnNegativo.BackColor = Color.FromArgb(50, 50, 50);
            btnNegativo.Dock = DockStyle.Fill;
            btnNegativo.FlatAppearance.BorderSize = 0;
            btnNegativo.FlatStyle = FlatStyle.Flat;
            btnNegativo.Font = new Font("Segoe UI", 18F);
            btnNegativo.ForeColor = Color.White;
            btnNegativo.Location = new Point(3, 203);
            btnNegativo.Name = "btnNegativo";
            btnNegativo.Size = new Size(86, 48);
            btnNegativo.TabIndex = 17;
            btnNegativo.Text = "+/-";
            btnNegativo.UseVisualStyleBackColor = false;
            btnNegativo.Click += btnNegativo_Click;
            // 
            // btnRestar
            // 
            btnRestar.BackColor = Color.FromArgb(60, 60, 60);
            btnRestar.Dock = DockStyle.Fill;
            btnRestar.FlatAppearance.BorderSize = 0;
            btnRestar.FlatStyle = FlatStyle.Flat;
            btnRestar.Font = new Font("Segoe UI", 18F);
            btnRestar.ForeColor = Color.White;
            btnRestar.Location = new Point(279, 153);
            btnRestar.Name = "btnRestar";
            btnRestar.Size = new Size(86, 44);
            btnRestar.TabIndex = 16;
            btnRestar.Text = "-";
            btnRestar.UseVisualStyleBackColor = false;
            btnRestar.Click += btnRestar_Click;
            // 
            // btn3
            // 
            btn3.BackColor = Color.FromArgb(50, 50, 50);
            btn3.Dock = DockStyle.Fill;
            btn3.FlatAppearance.BorderSize = 0;
            btn3.FlatStyle = FlatStyle.Flat;
            btn3.Font = new Font("Segoe UI", 18F);
            btn3.ForeColor = Color.White;
            btn3.Location = new Point(187, 153);
            btn3.Name = "btn3";
            btn3.Size = new Size(86, 44);
            btn3.TabIndex = 15;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = false;
            btn3.Click += btn3_Click;
            // 
            // btn2
            // 
            btn2.BackColor = Color.FromArgb(50, 50, 50);
            btn2.Dock = DockStyle.Fill;
            btn2.FlatAppearance.BorderSize = 0;
            btn2.FlatStyle = FlatStyle.Flat;
            btn2.Font = new Font("Segoe UI", 18F);
            btn2.ForeColor = Color.White;
            btn2.Location = new Point(95, 153);
            btn2.Name = "btn2";
            btn2.Size = new Size(86, 44);
            btn2.TabIndex = 14;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = false;
            btn2.Click += btn2_Click;
            // 
            // btn1
            // 
            btn1.BackColor = Color.FromArgb(50, 50, 50);
            btn1.Dock = DockStyle.Fill;
            btn1.FlatAppearance.BorderSize = 0;
            btn1.FlatStyle = FlatStyle.Flat;
            btn1.Font = new Font("Segoe UI", 18F);
            btn1.ForeColor = Color.White;
            btn1.Location = new Point(3, 153);
            btn1.Name = "btn1";
            btn1.Size = new Size(86, 44);
            btn1.TabIndex = 13;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = false;
            btn1.Click += btn1_Click;
            // 
            // btnMulti
            // 
            btnMulti.BackColor = Color.FromArgb(60, 60, 60);
            btnMulti.Dock = DockStyle.Fill;
            btnMulti.FlatAppearance.BorderSize = 0;
            btnMulti.FlatStyle = FlatStyle.Flat;
            btnMulti.Font = new Font("Segoe UI", 18F);
            btnMulti.ForeColor = Color.White;
            btnMulti.Location = new Point(279, 103);
            btnMulti.Name = "btnMulti";
            btnMulti.Size = new Size(86, 44);
            btnMulti.TabIndex = 12;
            btnMulti.Text = "x";
            btnMulti.UseVisualStyleBackColor = false;
            btnMulti.Click += btnMultiplicar_Click;
            // 
            // btn6
            // 
            btn6.BackColor = Color.FromArgb(50, 50, 50);
            btn6.Dock = DockStyle.Fill;
            btn6.FlatAppearance.BorderSize = 0;
            btn6.FlatStyle = FlatStyle.Flat;
            btn6.Font = new Font("Segoe UI", 18F);
            btn6.ForeColor = Color.White;
            btn6.Location = new Point(187, 103);
            btn6.Name = "btn6";
            btn6.Size = new Size(86, 44);
            btn6.TabIndex = 11;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = false;
            btn6.Click += btn6_Click;
            // 
            // btn5
            // 
            btn5.BackColor = Color.FromArgb(50, 50, 50);
            btn5.Dock = DockStyle.Fill;
            btn5.FlatAppearance.BorderSize = 0;
            btn5.FlatStyle = FlatStyle.Flat;
            btn5.Font = new Font("Segoe UI", 18F);
            btn5.ForeColor = Color.White;
            btn5.Location = new Point(95, 103);
            btn5.Name = "btn5";
            btn5.Size = new Size(86, 44);
            btn5.TabIndex = 10;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = false;
            btn5.Click += btn5_Click;
            // 
            // btn4
            // 
            btn4.BackColor = Color.FromArgb(50, 50, 50);
            btn4.Dock = DockStyle.Fill;
            btn4.FlatAppearance.BorderSize = 0;
            btn4.FlatStyle = FlatStyle.Flat;
            btn4.Font = new Font("Segoe UI", 18F);
            btn4.ForeColor = Color.White;
            btn4.Location = new Point(3, 103);
            btn4.Name = "btn4";
            btn4.Size = new Size(86, 44);
            btn4.TabIndex = 9;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = false;
            btn4.Click += btn4_Click;
            // 
            // btnDividir
            // 
            btnDividir.BackColor = Color.FromArgb(60, 60, 60);
            btnDividir.Dock = DockStyle.Fill;
            btnDividir.FlatAppearance.BorderSize = 0;
            btnDividir.FlatStyle = FlatStyle.Flat;
            btnDividir.Font = new Font("Segoe UI", 18F);
            btnDividir.ForeColor = Color.White;
            btnDividir.Location = new Point(279, 53);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(86, 44);
            btnDividir.TabIndex = 8;
            btnDividir.Text = "÷";
            btnDividir.UseVisualStyleBackColor = false;
            btnDividir.Click += btnDividir_Click;
            // 
            // btn9
            // 
            btn9.BackColor = Color.FromArgb(50, 50, 50);
            btn9.Dock = DockStyle.Fill;
            btn9.FlatAppearance.BorderSize = 0;
            btn9.FlatStyle = FlatStyle.Flat;
            btn9.Font = new Font("Segoe UI", 18F);
            btn9.ForeColor = Color.White;
            btn9.Location = new Point(187, 53);
            btn9.Name = "btn9";
            btn9.Size = new Size(86, 44);
            btn9.TabIndex = 7;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = false;
            btn9.Click += btn9_Click;
            // 
            // btn8
            // 
            btn8.BackColor = Color.FromArgb(50, 50, 50);
            btn8.Dock = DockStyle.Fill;
            btn8.FlatAppearance.BorderSize = 0;
            btn8.FlatStyle = FlatStyle.Flat;
            btn8.Font = new Font("Segoe UI", 18F);
            btn8.ForeColor = Color.White;
            btn8.Location = new Point(95, 53);
            btn8.Name = "btn8";
            btn8.Size = new Size(86, 44);
            btn8.TabIndex = 6;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = false;
            btn8.Click += btn8_Click;
            // 
            // btn7
            // 
            btn7.BackColor = Color.FromArgb(50, 50, 50);
            btn7.Dock = DockStyle.Fill;
            btn7.FlatAppearance.BorderSize = 0;
            btn7.FlatStyle = FlatStyle.Flat;
            btn7.Font = new Font("Segoe UI", 18F);
            btn7.ForeColor = Color.White;
            btn7.Location = new Point(3, 53);
            btn7.Name = "btn7";
            btn7.Size = new Size(86, 44);
            btn7.TabIndex = 5;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = false;
            btn7.Click += btn7_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.BackColor = Color.FromArgb(60, 60, 60);
            btnBorrar.Dock = DockStyle.Fill;
            btnBorrar.FlatAppearance.BorderSize = 0;
            btnBorrar.FlatStyle = FlatStyle.Flat;
            btnBorrar.Font = new Font("Segoe UI", 18F);
            btnBorrar.ForeColor = Color.White;
            btnBorrar.Location = new Point(279, 3);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(86, 44);
            btnBorrar.TabIndex = 4;
            btnBorrar.Text = "⌫";
            btnBorrar.UseVisualStyleBackColor = false;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(60, 60, 60);
            btnClear.Dock = DockStyle.Fill;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 18F);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(187, 3);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(86, 44);
            btnClear.TabIndex = 3;
            btnClear.Text = "C";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnRaiz
            // 
            btnRaiz.BackColor = Color.FromArgb(60, 60, 60);
            btnRaiz.Dock = DockStyle.Fill;
            btnRaiz.FlatAppearance.BorderSize = 0;
            btnRaiz.FlatStyle = FlatStyle.Flat;
            btnRaiz.Font = new Font("Segoe UI", 18F);
            btnRaiz.ForeColor = Color.White;
            btnRaiz.Location = new Point(95, 3);
            btnRaiz.Name = "btnRaiz";
            btnRaiz.Size = new Size(86, 44);
            btnRaiz.TabIndex = 2;
            btnRaiz.Text = "²√x";
            btnRaiz.UseVisualStyleBackColor = false;
            btnRaiz.Click += btnRaiz_Click;
            // 
            // btnCuadrado
            // 
            btnCuadrado.BackColor = Color.FromArgb(60, 60, 60);
            btnCuadrado.Dock = DockStyle.Fill;
            btnCuadrado.FlatAppearance.BorderSize = 0;
            btnCuadrado.FlatStyle = FlatStyle.Flat;
            btnCuadrado.Font = new Font("Segoe UI", 18F);
            btnCuadrado.ForeColor = Color.White;
            btnCuadrado.Location = new Point(3, 3);
            btnCuadrado.Name = "btnCuadrado";
            btnCuadrado.Size = new Size(86, 44);
            btnCuadrado.TabIndex = 1;
            btnCuadrado.Text = "x²";
            btnCuadrado.UseVisualStyleBackColor = false;
            btnCuadrado.Click += btnCuadrado_Click;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(lblHistorial);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(tableLayoutPanel1);
            splitContainer2.Size = new Size(334, 450);
            splitContainer2.SplitterDistance = 38;
            splitContainer2.TabIndex = 0;
            // 
            // lblHistorial
            // 
            lblHistorial.Dock = DockStyle.Fill;
            lblHistorial.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHistorial.ForeColor = Color.White;
            lblHistorial.Location = new Point(0, 0);
            lblHistorial.Name = "lblHistorial";
            lblHistorial.Size = new Size(334, 38);
            lblHistorial.TabIndex = 0;
            lblHistorial.Text = "Historial";
            lblHistorial.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(btnHistorial4, 0, 3);
            tableLayoutPanel1.Controls.Add(btnHistorial3, 0, 2);
            tableLayoutPanel1.Controls.Add(btnHistorial2, 0, 1);
            tableLayoutPanel1.Controls.Add(btnHistorial1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Size = new Size(334, 408);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // btnHistorial4
            // 
            btnHistorial4.BackColor = Color.FromArgb(30, 30, 30);
            btnHistorial4.Dock = DockStyle.Fill;
            btnHistorial4.FlatAppearance.BorderSize = 0;
            btnHistorial4.FlatStyle = FlatStyle.Flat;
            btnHistorial4.Font = new Font("Segoe UI", 14F);
            btnHistorial4.ForeColor = Color.Silver;
            btnHistorial4.Location = new Point(3, 309);
            btnHistorial4.Name = "btnHistorial4";
            btnHistorial4.Size = new Size(328, 96);
            btnHistorial4.TabIndex = 3;
            btnHistorial4.UseVisualStyleBackColor = false;
            btnHistorial4.Click += btnHistorial4_Click;
            // 
            // btnHistorial3
            // 
            btnHistorial3.BackColor = Color.FromArgb(30, 30, 30);
            btnHistorial3.Dock = DockStyle.Fill;
            btnHistorial3.FlatAppearance.BorderSize = 0;
            btnHistorial3.FlatStyle = FlatStyle.Flat;
            btnHistorial3.Font = new Font("Segoe UI", 14F);
            btnHistorial3.ForeColor = Color.Silver;
            btnHistorial3.Location = new Point(3, 207);
            btnHistorial3.Name = "btnHistorial3";
            btnHistorial3.Size = new Size(328, 96);
            btnHistorial3.TabIndex = 2;
            btnHistorial3.UseVisualStyleBackColor = false;
            btnHistorial3.Click += btnHistorial3_Click;
            // 
            // btnHistorial2
            // 
            btnHistorial2.BackColor = Color.FromArgb(30, 30, 30);
            btnHistorial2.Dock = DockStyle.Fill;
            btnHistorial2.FlatAppearance.BorderSize = 0;
            btnHistorial2.FlatStyle = FlatStyle.Flat;
            btnHistorial2.Font = new Font("Segoe UI", 14F);
            btnHistorial2.ForeColor = Color.Silver;
            btnHistorial2.Location = new Point(3, 105);
            btnHistorial2.Name = "btnHistorial2";
            btnHistorial2.Size = new Size(328, 96);
            btnHistorial2.TabIndex = 1;
            btnHistorial2.UseVisualStyleBackColor = false;
            btnHistorial2.Click += btnHistorial2_Click;
            // 
            // btnHistorial1
            // 
            btnHistorial1.BackColor = Color.FromArgb(30, 30, 30);
            btnHistorial1.Dock = DockStyle.Fill;
            btnHistorial1.FlatAppearance.BorderSize = 0;
            btnHistorial1.FlatStyle = FlatStyle.Flat;
            btnHistorial1.Font = new Font("Segoe UI", 14F);
            btnHistorial1.ForeColor = Color.Silver;
            btnHistorial1.Location = new Point(3, 3);
            btnHistorial1.Name = "btnHistorial1";
            btnHistorial1.Size = new Size(328, 96);
            btnHistorial1.TabIndex = 0;
            btnHistorial1.UseVisualStyleBackColor = false;
            btnHistorial1.Click += btnHistorial1_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            splitContainer1.Size = new Size(251, 450);
            splitContainer1.SplitterDistance = 31;
            splitContainer1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(800, 450);
            Controls.Add(spltCBody);
            ForeColor = Color.Black;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Calculadora Estandar";
            spltCBody.Panel1.ResumeLayout(false);
            spltCBody.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)spltCBody).EndInit();
            spltCBody.ResumeLayout(false);
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer spltCBody;
        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private Label lblHistorial;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnHistorial1;
        private Button btnHistorial4;
        private Button btnHistorial3;
        private Button btnHistorial2;
        private SplitContainer splitContainer3;
        private TableLayoutPanel tableLayoutPanel2;
        private Button btnBorrar;
        private Button btnClear;
        private Button btnRaiz;
        private Button btnCuadrado;
        private Button btnSumar;
        private Button btnDecimal;
        private Button btn0;
        private Button btnNegativo;
        private Button btnRestar;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btnMulti;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btnDividir;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private TableLayoutPanel tableLayoutPanel3;
        private Label lblEcuacion;
        private Label lblTotal;
        private Button btnIgual;
    }
}
