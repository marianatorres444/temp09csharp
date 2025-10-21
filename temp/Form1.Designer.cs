namespace temp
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
            this.lblimite = new System.Windows.Forms.Label();
            this.lbconexion = new System.Windows.Forms.Label();
            this.lbTitulotemp = new System.Windows.Forms.Label();
            this.btnconectar = new System.Windows.Forms.Button();
            this.btndesconectar = new System.Windows.Forms.Button();
            this.tblimite = new System.Windows.Forms.TextBox();
            this.lbTemperatura = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblimite
            // 
            this.lblimite.AutoSize = true;
            this.lblimite.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblimite.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblimite.Location = new System.Drawing.Point(84, 29);
            this.lblimite.Name = "lblimite";
            this.lblimite.Size = new System.Drawing.Size(339, 33);
            this.lblimite.TabIndex = 0;
            this.lblimite.Text = "Limite de Temperatura:";
            // 
            // lbconexion
            // 
            this.lbconexion.AutoSize = true;
            this.lbconexion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbconexion.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lbconexion.Location = new System.Drawing.Point(104, 200);
            this.lbconexion.Name = "lbconexion";
            this.lbconexion.Size = new System.Drawing.Size(119, 20);
            this.lbconexion.TabIndex = 1;
            this.lbconexion.Text = "Sin Conexión";
            // 
            // lbTitulotemp
            // 
            this.lbTitulotemp.AutoSize = true;
            this.lbTitulotemp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitulotemp.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lbTitulotemp.Location = new System.Drawing.Point(452, 97);
            this.lbTitulotemp.Name = "lbTitulotemp";
            this.lbTitulotemp.Size = new System.Drawing.Size(115, 20);
            this.lbTitulotemp.TabIndex = 2;
            this.lbTitulotemp.Text = "Temperatura";
            // 
            // btnconectar
            // 
            this.btnconectar.BackColor = System.Drawing.Color.LawnGreen;
            this.btnconectar.Location = new System.Drawing.Point(108, 253);
            this.btnconectar.Name = "btnconectar";
            this.btnconectar.Size = new System.Drawing.Size(116, 59);
            this.btnconectar.TabIndex = 3;
            this.btnconectar.Text = "Conectar";
            this.btnconectar.UseVisualStyleBackColor = false;
            this.btnconectar.Click += new System.EventHandler(this.btnconectar_Click);
            // 
            // btndesconectar
            // 
            this.btndesconectar.BackColor = System.Drawing.Color.Crimson;
            this.btndesconectar.Location = new System.Drawing.Point(455, 253);
            this.btndesconectar.Name = "btndesconectar";
            this.btndesconectar.Size = new System.Drawing.Size(113, 59);
            this.btndesconectar.TabIndex = 4;
            this.btndesconectar.Text = "Desconectar";
            this.btndesconectar.UseVisualStyleBackColor = false;
            this.btndesconectar.Click += new System.EventHandler(this.btndesconectar_Click);
            // 
            // tblimite
            // 
            this.tblimite.Location = new System.Drawing.Point(90, 95);
            this.tblimite.Name = "tblimite";
            this.tblimite.Size = new System.Drawing.Size(133, 22);
            this.tblimite.TabIndex = 5;
            // 
            // lbTemperatura
            // 
            this.lbTemperatura.AutoSize = true;
            this.lbTemperatura.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lbTemperatura.Location = new System.Drawing.Point(482, 136);
            this.lbTemperatura.Name = "lbTemperatura";
            this.lbTemperatura.Size = new System.Drawing.Size(38, 16);
            this.lbTemperatura.TabIndex = 6;
            this.lbTemperatura.Text = "00.00";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbTemperatura);
            this.Controls.Add(this.tblimite);
            this.Controls.Add(this.btndesconectar);
            this.Controls.Add(this.btnconectar);
            this.Controls.Add(this.lbTitulotemp);
            this.Controls.Add(this.lbconexion);
            this.Controls.Add(this.lblimite);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblimite;
        private System.Windows.Forms.Label lbconexion;
        private System.Windows.Forms.Label lbTitulotemp;
        private System.Windows.Forms.Button btnconectar;
        private System.Windows.Forms.Button btndesconectar;
        private System.Windows.Forms.TextBox tblimite;
        private System.Windows.Forms.Label lbTemperatura;
    }
}

