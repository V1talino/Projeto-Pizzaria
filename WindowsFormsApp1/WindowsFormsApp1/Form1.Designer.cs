namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtMassa = new System.Windows.Forms.TextBox();
            this.txtQueijo = new System.Windows.Forms.TextBox();
            this.txtMolho = new System.Windows.Forms.TextBox();
            this.txtQuantPizzas = new System.Windows.Forms.TextBox();
            this.lblMassa = new System.Windows.Forms.Label();
            this.lblQueijo = new System.Windows.Forms.Label();
            this.lblmolho = new System.Windows.Forms.Label();
            this.lblPizzas = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCustoTotal = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblQtdQueijo = new System.Windows.Forms.Label();
            this.lblQtdMolho = new System.Windows.Forms.Label();
            this.lblQtdMassa = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnfechar = new System.Windows.Forms.Button();
            this.btnlimpar = new System.Windows.Forms.Button();
            this.btncalcular = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtMassa);
            this.groupBox1.Controls.Add(this.txtQueijo);
            this.groupBox1.Controls.Add(this.txtMolho);
            this.groupBox1.Controls.Add(this.txtQuantPizzas);
            this.groupBox1.Controls.Add(this.lblMassa);
            this.groupBox1.Controls.Add(this.lblQueijo);
            this.groupBox1.Controls.Add(this.lblmolho);
            this.groupBox1.Controls.Add(this.lblPizzas);
            this.groupBox1.Location = new System.Drawing.Point(46, 40);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(315, 234);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Entrada";
            // 
            // txtMassa
            // 
            this.txtMassa.Location = new System.Drawing.Point(141, 167);
            this.txtMassa.Name = "txtMassa";
            this.txtMassa.Size = new System.Drawing.Size(100, 20);
            this.txtMassa.TabIndex = 7;
            // 
            // txtQueijo
            // 
            this.txtQueijo.Location = new System.Drawing.Point(141, 130);
            this.txtQueijo.Name = "txtQueijo";
            this.txtQueijo.Size = new System.Drawing.Size(100, 20);
            this.txtQueijo.TabIndex = 6;
            // 
            // txtMolho
            // 
            this.txtMolho.Location = new System.Drawing.Point(141, 89);
            this.txtMolho.Name = "txtMolho";
            this.txtMolho.Size = new System.Drawing.Size(100, 20);
            this.txtMolho.TabIndex = 5;
            // 
            // txtQuantPizzas
            // 
            this.txtQuantPizzas.Location = new System.Drawing.Point(141, 44);
            this.txtQuantPizzas.Name = "txtQuantPizzas";
            this.txtQuantPizzas.Size = new System.Drawing.Size(100, 20);
            this.txtQuantPizzas.TabIndex = 4;
            // 
            // lblMassa
            // 
            this.lblMassa.AutoSize = true;
            this.lblMassa.BackColor = System.Drawing.Color.White;
            this.lblMassa.Location = new System.Drawing.Point(7, 167);
            this.lblMassa.Name = "lblMassa";
            this.lblMassa.Size = new System.Drawing.Size(122, 13);
            this.lblMassa.TabIndex = 3;
            this.lblMassa.Text = "Valor unitário da massa :";
            // 
            // lblQueijo
            // 
            this.lblQueijo.AutoSize = true;
            this.lblQueijo.BackColor = System.Drawing.Color.White;
            this.lblQueijo.Location = new System.Drawing.Point(6, 130);
            this.lblQueijo.Name = "lblQueijo";
            this.lblQueijo.Size = new System.Drawing.Size(123, 13);
            this.lblQueijo.TabIndex = 2;
            this.lblQueijo.Text = "Valor do quilo do queijo :";
            // 
            // lblmolho
            // 
            this.lblmolho.AutoSize = true;
            this.lblmolho.BackColor = System.Drawing.Color.White;
            this.lblmolho.Location = new System.Drawing.Point(7, 89);
            this.lblmolho.Name = "lblmolho";
            this.lblmolho.Size = new System.Drawing.Size(123, 13);
            this.lblmolho.TabIndex = 1;
            this.lblmolho.Text = "Valor do quilo do molho :";
            // 
            // lblPizzas
            // 
            this.lblPizzas.AutoSize = true;
            this.lblPizzas.BackColor = System.Drawing.Color.White;
            this.lblPizzas.Location = new System.Drawing.Point(14, 47);
            this.lblPizzas.Name = "lblPizzas";
            this.lblPizzas.Size = new System.Drawing.Size(115, 13);
            this.lblPizzas.TabIndex = 0;
            this.lblPizzas.Text = "Quantidade de pizzas :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.lblCustoTotal);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.lblQtdQueijo);
            this.groupBox2.Controls.Add(this.lblQtdMolho);
            this.groupBox2.Controls.Add(this.lblQtdMassa);
            this.groupBox2.Location = new System.Drawing.Point(450, 40);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(338, 234);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Saída";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(-3, 189);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(4);
            this.label4.Size = new System.Drawing.Size(120, 21);
            this.label4.TabIndex = 7;
            this.label4.Text = "Total de ingredientes :";
            // 
            // lblCustoTotal
            // 
            this.lblCustoTotal.AutoSize = true;
            this.lblCustoTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustoTotal.Location = new System.Drawing.Point(123, 179);
            this.lblCustoTotal.Name = "lblCustoTotal";
            this.lblCustoTotal.Size = new System.Drawing.Size(0, 31);
            this.lblCustoTotal.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(3, 140);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(4);
            this.label3.Size = new System.Drawing.Size(108, 21);
            this.label3.TabIndex = 5;
            this.label3.Text = "Custo Total Queijo :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(3, 89);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(3);
            this.label2.Size = new System.Drawing.Size(105, 19);
            this.label2.TabIndex = 4;
            this.label2.Text = "Custo Total Molho :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(1, 41);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(3);
            this.label1.Size = new System.Drawing.Size(107, 19);
            this.label1.TabIndex = 3;
            this.label1.Text = "Custo Total Massa :";
            // 
            // lblQtdQueijo
            // 
            this.lblQtdQueijo.AutoSize = true;
            this.lblQtdQueijo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtdQueijo.Location = new System.Drawing.Point(123, 130);
            this.lblQtdQueijo.Name = "lblQtdQueijo";
            this.lblQtdQueijo.Size = new System.Drawing.Size(0, 31);
            this.lblQtdQueijo.TabIndex = 2;
            // 
            // lblQtdMolho
            // 
            this.lblQtdMolho.AutoSize = true;
            this.lblQtdMolho.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtdMolho.Location = new System.Drawing.Point(123, 78);
            this.lblQtdMolho.Name = "lblQtdMolho";
            this.lblQtdMolho.Size = new System.Drawing.Size(0, 31);
            this.lblQtdMolho.TabIndex = 1;
            // 
            // lblQtdMassa
            // 
            this.lblQtdMassa.AutoSize = true;
            this.lblQtdMassa.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQtdMassa.Location = new System.Drawing.Point(123, 29);
            this.lblQtdMassa.Name = "lblQtdMassa";
            this.lblQtdMassa.Size = new System.Drawing.Size(0, 31);
            this.lblQtdMassa.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnfechar);
            this.groupBox3.Controls.Add(this.btnlimpar);
            this.groupBox3.Controls.Add(this.btncalcular);
            this.groupBox3.Location = new System.Drawing.Point(46, 296);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(697, 142);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Comandos";
            // 
            // btnfechar
            // 
            this.btnfechar.Image = global::WindowsFormsApp1.Properties.Resources.close;
            this.btnfechar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnfechar.Location = new System.Drawing.Point(461, 47);
            this.btnfechar.Name = "btnfechar";
            this.btnfechar.Size = new System.Drawing.Size(121, 53);
            this.btnfechar.TabIndex = 2;
            this.btnfechar.Text = "Fechar";
            this.btnfechar.UseVisualStyleBackColor = true;
            this.btnfechar.Click += new System.EventHandler(this.btnfechar_Click);
            // 
            // btnlimpar
            // 
            this.btnlimpar.BackColor = System.Drawing.Color.White;
            this.btnlimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnlimpar.Image = global::WindowsFormsApp1.Properties.Resources.bin_closed;
            this.btnlimpar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnlimpar.Location = new System.Drawing.Point(273, 47);
            this.btnlimpar.Name = "btnlimpar";
            this.btnlimpar.Size = new System.Drawing.Size(121, 53);
            this.btnlimpar.TabIndex = 1;
            this.btnlimpar.Text = "Limpar";
            this.btnlimpar.UseVisualStyleBackColor = false;
            this.btnlimpar.Click += new System.EventHandler(this.btnlimpar_Click);
            // 
            // btncalcular
            // 
            this.btncalcular.BackColor = System.Drawing.Color.White;
            this.btncalcular.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btncalcular.Image = global::WindowsFormsApp1.Properties.Resources.calculator;
            this.btncalcular.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btncalcular.Location = new System.Drawing.Point(77, 47);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(121, 53);
            this.btncalcular.TabIndex = 0;
            this.btncalcular.Text = "Calcular";
            this.btncalcular.UseVisualStyleBackColor = false;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "Form1";
            this.Text = "Pizzaria";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblMassa;
        private System.Windows.Forms.Label lblQueijo;
        private System.Windows.Forms.Label lblmolho;
        private System.Windows.Forms.Label lblPizzas;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtMassa;
        private System.Windows.Forms.TextBox txtQueijo;
        private System.Windows.Forms.TextBox txtMolho;
        private System.Windows.Forms.TextBox txtQuantPizzas;
        private System.Windows.Forms.Label lblQtdQueijo;
        private System.Windows.Forms.Label lblQtdMolho;
        private System.Windows.Forms.Label lblQtdMassa;
        private System.Windows.Forms.Button btnfechar;
        private System.Windows.Forms.Button btnlimpar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCustoTotal;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btncalcular;
    }
}

