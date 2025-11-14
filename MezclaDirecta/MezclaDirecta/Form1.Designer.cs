namespace MezclaDirecta
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtOrdenar = new System.Windows.Forms.Button();
            this.lblResul = new System.Windows.Forms.Label();
            this.txtTamaño = new System.Windows.Forms.TextBox();
            this.lstOriginal = new System.Windows.Forms.ListBox();
            this.lstOrdenado = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtOrdenar
            // 
            this.txtOrdenar.BackColor = System.Drawing.Color.Transparent;
            this.txtOrdenar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.txtOrdenar.ForeColor = System.Drawing.Color.Black;
            this.txtOrdenar.Location = new System.Drawing.Point(903, 184);
            this.txtOrdenar.Name = "txtOrdenar";
            this.txtOrdenar.Size = new System.Drawing.Size(102, 36);
            this.txtOrdenar.TabIndex = 0;
            this.txtOrdenar.Text = "Ordenar";
            this.txtOrdenar.UseVisualStyleBackColor = false;
            this.txtOrdenar.Click += new System.EventHandler(this.txtOrdenar_Click);
            // 
            // lblResul
            // 
            this.lblResul.AutoSize = true;
            this.lblResul.BackColor = System.Drawing.Color.Transparent;
            this.lblResul.Location = new System.Drawing.Point(636, 192);
            this.lblResul.Name = "lblResul";
            this.lblResul.Size = new System.Drawing.Size(129, 16);
            this.lblResul.TabIndex = 1;
            this.lblResul.Text = "Tamaño Del Arreglo";
            // 
            // txtTamaño
            // 
            this.txtTamaño.ForeColor = System.Drawing.Color.Black;
            this.txtTamaño.Location = new System.Drawing.Point(786, 189);
            this.txtTamaño.Name = "txtTamaño";
            this.txtTamaño.Size = new System.Drawing.Size(100, 22);
            this.txtTamaño.TabIndex = 2;
            // 
            // lstOriginal
            // 
            this.lstOriginal.FormattingEnabled = true;
            this.lstOriginal.ItemHeight = 16;
            this.lstOriginal.Location = new System.Drawing.Point(130, 169);
            this.lstOriginal.Name = "lstOriginal";
            this.lstOriginal.Size = new System.Drawing.Size(441, 260);
            this.lstOriginal.TabIndex = 5;
            // 
            // lstOrdenado
            // 
            this.lstOrdenado.FormattingEnabled = true;
            this.lstOrdenado.ItemHeight = 16;
            this.lstOrdenado.Location = new System.Drawing.Point(639, 254);
            this.lstOrdenado.Name = "lstOrdenado";
            this.lstOrdenado.Size = new System.Drawing.Size(357, 180);
            this.lstOrdenado.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(127, 138);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Original";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(636, 235);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Ordenado";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::MezclaDirecta.Properties.Resources.Una_imagen_sobre__un_porgrama_en_c__que_me_de_espacio_para_poner_1_boton__2_list_box__para_mostrar_datos;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1147, 566);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstOrdenado);
            this.Controls.Add(this.lstOriginal);
            this.Controls.Add(this.txtTamaño);
            this.Controls.Add(this.lblResul);
            this.Controls.Add(this.txtOrdenar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button txtOrdenar;
        private System.Windows.Forms.Label lblResul;
        private System.Windows.Forms.TextBox txtTamaño;
        private System.Windows.Forms.ListBox lstOriginal;
        private System.Windows.Forms.ListBox lstOrdenado;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

