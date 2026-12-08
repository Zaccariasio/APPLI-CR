namespace APPLI_CR
{
    partial class Accueil
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnGestionMedecins = new System.Windows.Forms.Button();
            this.btnDernierRapport = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(69, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "GSB - Espace Secrétariat";
            // 
            // btnGestionMedecins
            // 
            this.btnGestionMedecins.Location = new System.Drawing.Point(160, 145);
            this.btnGestionMedecins.Name = "btnGestionMedecins";
            this.btnGestionMedecins.Size = new System.Drawing.Size(376, 79);
            this.btnGestionMedecins.TabIndex = 1;
            this.btnGestionMedecins.Text = "Gestion des médecins";
            this.btnGestionMedecins.UseVisualStyleBackColor = true;
            // 
            // btnDernierRapport
            // 
            this.btnDernierRapport.Location = new System.Drawing.Point(160, 246);
            this.btnDernierRapport.Name = "btnDernierRapport";
            this.btnDernierRapport.Size = new System.Drawing.Size(376, 82);
            this.btnDernierRapport.TabIndex = 2;
            this.btnDernierRapport.Text = "Voir le dernier rapport d\'un médecin";
            this.btnDernierRapport.UseVisualStyleBackColor = true;
            // 
            // btnQuitter
            // 
            this.btnQuitter.Location = new System.Drawing.Point(160, 346);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(376, 83);
            this.btnQuitter.TabIndex = 3;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            // 
            // Connexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(754, 502);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.btnDernierRapport);
            this.Controls.Add(this.btnGestionMedecins);
            this.Controls.Add(this.label1);
            this.Name = "Connexion";
            this.Text = "Connexion";
            this.Load += new System.EventHandler(this.Connexion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnGestionMedecins;
        private System.Windows.Forms.Button btnDernierRapport;
        private System.Windows.Forms.Button btnQuitter;
    }
}

