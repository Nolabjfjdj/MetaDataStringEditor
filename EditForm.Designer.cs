namespace MetaDataStringEditor {
    partial class Modifier une chaîne {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.Enregistrer = new System.Windows.Forms.Button();
            this.Annuler = new System.Windows.Forms.Button();
            this.Rétablir l’original = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(13, 13);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(332, 203);
            this.textBox1.TabIndex = 0;
            // 
            // Enregistrer
            // 
            this.Enregistrer.Location = new System.Drawing.Point(270, 230);
            this.Enregistrer.Name = "Enregistrer";
            this.Enregistrer.Size = new System.Drawing.Size(75, 23);
            this.Enregistrer.TabIndex = 1;
            this.Enregistrer.Text = "Enregistrer";
            this.Enregistrer.UseVisualStyleBackColor = true;
            this.Enregistrer.Click += new System.EventHandler(this.Enregistrer_Click);
            // 
            // Annuler
            // 
            this.Annuler.Location = new System.Drawing.Point(173, 230);
            this.Annuler.Name = "Annuler";
            this.Annuler.Size = new System.Drawing.Size(91, 23);
            this.Annuler.TabIndex = 2;
            this.Annuler.Text = "Annuler";
            this.Annuler.UseVisualStyleBackColor = true;
            this.Annuler.Click += new System.EventHandler(this.Annuler_Click);
            // 
            // Rétablir l’original
            // 
            this.Rétablir l’original.Location = new System.Drawing.Point(62, 230);
            this.Rétablir l’original.Name = "Rétablir l’original";
            this.Rétablir l’original.Size = new System.Drawing.Size(105, 23);
            this.Rétablir l’original.TabIndex = 3;
            this.Rétablir l’original.Text = "Rétablir l’original";
            this.Rétablir l’original.UseVisualStyleBackColor = true;
            this.Rétablir l’original.Click += new System.EventHandler(this.Rétablir l’original_Click);
            // 
            // Modifier une chaîne
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(357, 265);
            this.Controls.Add(this.Rétablir l’original);
            this.Controls.Add(this.Annuler);
            this.Controls.Add(this.Enregistrer);
            this.Controls.Add(this.textBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Modifier une chaîne";
            this.ShowIcon = false;
            this.Text = "Modifier une chaîne";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button Enregistrer;
        private System.Windows.Forms.Button Annuler;
        private System.Windows.Forms.Button Rétablir l’original;
    }
}