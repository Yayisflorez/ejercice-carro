namespace ejercice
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
            this.btnGuardar = new System.Windows.Forms.Button();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblModelo = new System.Windows.Forms.Label();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtColor = new System.Windows.Forms.TextBox();
            this.btnDarMarca = new System.Windows.Forms.Button();
            this.btnCambiarMarca = new System.Windows.Forms.Button();
            this.btnCambiarModelo = new System.Windows.Forms.Button();
            this.btnDarModelo = new System.Windows.Forms.Button();
            this.btnCambiarColor = new System.Windows.Forms.Button();
            this.btnDarColor = new System.Windows.Forms.Button();
            this.lblRespuesta = new System.Windows.Forms.Label();
            this.btnInformacion = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnGuardar
            // 
            this.btnGuardar.Font = new System.Drawing.Font("Microsoft Yi Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.Location = new System.Drawing.Point(47, 250);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(116, 47);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // txtMarca
            // 
            this.txtMarca.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMarca.Location = new System.Drawing.Point(47, 56);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(100, 24);
            this.txtMarca.TabIndex = 1;
            this.txtMarca.TextChanged += new System.EventHandler(this.txtMarca_TextChanged);
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(59, 40);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(77, 13);
            this.lblMarca.TabIndex = 2;
            this.lblMarca.Text = "Digita la marca";
            this.lblMarca.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Location = new System.Drawing.Point(59, 113);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(82, 13);
            this.lblModelo.TabIndex = 4;
            this.lblModelo.Text = "Digite el modelo";
            // 
            // txtModelo
            // 
            this.txtModelo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtModelo.Location = new System.Drawing.Point(47, 129);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.Size = new System.Drawing.Size(100, 24);
            this.txtModelo.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(59, 177);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Digita el color";
            // 
            // txtColor
            // 
            this.txtColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColor.Location = new System.Drawing.Point(47, 193);
            this.txtColor.Name = "txtColor";
            this.txtColor.Size = new System.Drawing.Size(100, 24);
            this.txtColor.TabIndex = 5;
            // 
            // btnDarMarca
            // 
            this.btnDarMarca.Font = new System.Drawing.Font("Microsoft Yi Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDarMarca.Location = new System.Drawing.Point(255, 42);
            this.btnDarMarca.Name = "btnDarMarca";
            this.btnDarMarca.Size = new System.Drawing.Size(116, 47);
            this.btnDarMarca.TabIndex = 7;
            this.btnDarMarca.Text = "dar Marca";
            this.btnDarMarca.UseVisualStyleBackColor = true;
            this.btnDarMarca.Click += new System.EventHandler(this.btnDarMarca_Click);
            // 
            // btnCambiarMarca
            // 
            this.btnCambiarMarca.Font = new System.Drawing.Font("Microsoft Yi Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCambiarMarca.Location = new System.Drawing.Point(409, 42);
            this.btnCambiarMarca.Name = "btnCambiarMarca";
            this.btnCambiarMarca.Size = new System.Drawing.Size(116, 47);
            this.btnCambiarMarca.TabIndex = 8;
            this.btnCambiarMarca.Text = "Cambiar Marca";
            this.btnCambiarMarca.UseVisualStyleBackColor = true;
            this.btnCambiarMarca.Click += new System.EventHandler(this.btnCambiarMarca_Click);
            // 
            // btnCambiarModelo
            // 
            this.btnCambiarModelo.Font = new System.Drawing.Font("Microsoft Yi Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCambiarModelo.Location = new System.Drawing.Point(409, 115);
            this.btnCambiarModelo.Name = "btnCambiarModelo";
            this.btnCambiarModelo.Size = new System.Drawing.Size(116, 47);
            this.btnCambiarModelo.TabIndex = 10;
            this.btnCambiarModelo.Text = "Cambiar Modelo";
            this.btnCambiarModelo.UseVisualStyleBackColor = true;
            this.btnCambiarModelo.Click += new System.EventHandler(this.btnCambiarModelo_Click);
            // 
            // btnDarModelo
            // 
            this.btnDarModelo.Font = new System.Drawing.Font("Microsoft Yi Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDarModelo.Location = new System.Drawing.Point(255, 115);
            this.btnDarModelo.Name = "btnDarModelo";
            this.btnDarModelo.Size = new System.Drawing.Size(116, 47);
            this.btnDarModelo.TabIndex = 9;
            this.btnDarModelo.Text = "dar Modelo";
            this.btnDarModelo.UseVisualStyleBackColor = true;
            this.btnDarModelo.Click += new System.EventHandler(this.btnDarModelo_Click);
            // 
            // btnCambiarColor
            // 
            this.btnCambiarColor.Font = new System.Drawing.Font("Microsoft Yi Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCambiarColor.Location = new System.Drawing.Point(409, 177);
            this.btnCambiarColor.Name = "btnCambiarColor";
            this.btnCambiarColor.Size = new System.Drawing.Size(116, 47);
            this.btnCambiarColor.TabIndex = 12;
            this.btnCambiarColor.Text = "Cambiar Color";
            this.btnCambiarColor.UseVisualStyleBackColor = true;
            this.btnCambiarColor.Click += new System.EventHandler(this.btnCambiarColor_Click);
            // 
            // btnDarColor
            // 
            this.btnDarColor.Font = new System.Drawing.Font("Microsoft Yi Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDarColor.Location = new System.Drawing.Point(255, 177);
            this.btnDarColor.Name = "btnDarColor";
            this.btnDarColor.Size = new System.Drawing.Size(116, 47);
            this.btnDarColor.TabIndex = 11;
            this.btnDarColor.Text = "dar Color";
            this.btnDarColor.UseVisualStyleBackColor = true;
            this.btnDarColor.Click += new System.EventHandler(this.btnDarColor_Click);
            // 
            // lblRespuesta
            // 
            this.lblRespuesta.AutoSize = true;
            this.lblRespuesta.Location = new System.Drawing.Point(94, 332);
            this.lblRespuesta.Name = "lblRespuesta";
            this.lblRespuesta.Size = new System.Drawing.Size(19, 13);
            this.lblRespuesta.TabIndex = 13;
            this.lblRespuesta.Text = "☺";
            // 
            // btnInformacion
            // 
            this.btnInformacion.Font = new System.Drawing.Font("Microsoft Yi Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInformacion.Location = new System.Drawing.Point(323, 250);
            this.btnInformacion.Name = "btnInformacion";
            this.btnInformacion.Size = new System.Drawing.Size(116, 47);
            this.btnInformacion.TabIndex = 14;
            this.btnInformacion.Text = "Informacion";
            this.btnInformacion.UseVisualStyleBackColor = true;
            this.btnInformacion.Click += new System.EventHandler(this.btnInformacion_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Thistle;
            this.ClientSize = new System.Drawing.Size(671, 395);
            this.Controls.Add(this.btnInformacion);
            this.Controls.Add(this.lblRespuesta);
            this.Controls.Add(this.btnCambiarColor);
            this.Controls.Add(this.btnDarColor);
            this.Controls.Add(this.btnCambiarModelo);
            this.Controls.Add(this.btnDarModelo);
            this.Controls.Add(this.btnCambiarMarca);
            this.Controls.Add(this.btnDarMarca);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtColor);
            this.Controls.Add(this.lblModelo);
            this.Controls.Add(this.txtModelo);
            this.Controls.Add(this.lblMarca);
            this.Controls.Add(this.txtMarca);
            this.Controls.Add(this.btnGuardar);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtColor;
        private System.Windows.Forms.Button btnDarMarca;
        private System.Windows.Forms.Button btnCambiarMarca;
        private System.Windows.Forms.Button btnCambiarModelo;
        private System.Windows.Forms.Button btnDarModelo;
        private System.Windows.Forms.Button btnCambiarColor;
        private System.Windows.Forms.Button btnDarColor;
        private System.Windows.Forms.Label lblRespuesta;
        private System.Windows.Forms.Button btnInformacion;
    }
}

