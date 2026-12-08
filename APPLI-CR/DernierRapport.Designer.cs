namespace APPLI_CR
{
    partial class DernierRapport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRechercheMedecin = new System.Windows.Forms.TextBox();
            this.btnAfficherRapport = new System.Windows.Forms.Button();
            this.btnRetour = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnExportXml = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpDateRapport = new System.Windows.Forms.DateTimePicker();
            this.txtMotifRapport = new System.Windows.Forms.TextBox();
            this.txtBilanRapport = new System.Windows.Forms.TextBox();
            this.txtVisiteurRapport = new System.Windows.Forms.TextBox();
            this.lstMedecins = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(200, 59);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dernier Rapport D\'un Médein";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(108, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nom / Prénom :";
            // 
            // txtRechercheMedecin
            // 
            this.txtRechercheMedecin.Location = new System.Drawing.Point(259, 143);
            this.txtRechercheMedecin.Name = "txtRechercheMedecin";
            this.txtRechercheMedecin.Size = new System.Drawing.Size(150, 22);
            this.txtRechercheMedecin.TabIndex = 2;
            // 
            // btnAfficherRapport
            // 
            this.btnAfficherRapport.Location = new System.Drawing.Point(89, 415);
            this.btnAfficherRapport.Name = "btnAfficherRapport";
            this.btnAfficherRapport.Size = new System.Drawing.Size(467, 50);
            this.btnAfficherRapport.TabIndex = 3;
            this.btnAfficherRapport.Text = "Voir le dernier rapport";
            this.btnAfficherRapport.UseVisualStyleBackColor = true;
            // 
            // btnRetour
            // 
            this.btnRetour.Location = new System.Drawing.Point(89, 471);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(367, 50);
            this.btnRetour.TabIndex = 4;
            this.btnRetour.Text = "Retour à l\'accueil";
            this.btnRetour.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtVisiteurRapport);
            this.groupBox1.Controls.Add(this.txtBilanRapport);
            this.groupBox1.Controls.Add(this.txtMotifRapport);
            this.groupBox1.Controls.Add(this.dtpDateRapport);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(630, 131);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(324, 314);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Détail du dernier rapport";
            // 
            // btnExportXml
            // 
            this.btnExportXml.Location = new System.Drawing.Point(630, 462);
            this.btnExportXml.Name = "btnExportXml";
            this.btnExportXml.Size = new System.Drawing.Size(324, 59);
            this.btnExportXml.TabIndex = 6;
            this.btnExportXml.Text = "Exporter en XML";
            this.btnExportXml.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Date :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 111);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Visiteur :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 168);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 16);
            this.label5.TabIndex = 2;
            this.label5.Text = "Motif :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(16, 230);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 16);
            this.label6.TabIndex = 3;
            this.label6.Text = "Bilan ;";
            // 
            // dtpDateRapport
            // 
            this.dtpDateRapport.Location = new System.Drawing.Point(75, 54);
            this.dtpDateRapport.Name = "dtpDateRapport";
            this.dtpDateRapport.Size = new System.Drawing.Size(200, 22);
            this.dtpDateRapport.TabIndex = 4;
            // 
            // txtMotifRapport
            // 
            this.txtMotifRapport.BackColor = System.Drawing.SystemColors.Window;
            this.txtMotifRapport.Location = new System.Drawing.Point(93, 165);
            this.txtMotifRapport.Name = "txtMotifRapport";
            this.txtMotifRapport.ReadOnly = true;
            this.txtMotifRapport.Size = new System.Drawing.Size(136, 22);
            this.txtMotifRapport.TabIndex = 5;
            // 
            // txtBilanRapport
            // 
            this.txtBilanRapport.BackColor = System.Drawing.SystemColors.Window;
            this.txtBilanRapport.Location = new System.Drawing.Point(93, 227);
            this.txtBilanRapport.Multiline = true;
            this.txtBilanRapport.Name = "txtBilanRapport";
            this.txtBilanRapport.ReadOnly = true;
            this.txtBilanRapport.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBilanRapport.Size = new System.Drawing.Size(182, 78);
            this.txtBilanRapport.TabIndex = 6;
            // 
            // txtVisiteurRapport
            // 
            this.txtVisiteurRapport.BackColor = System.Drawing.SystemColors.Window;
            this.txtVisiteurRapport.Location = new System.Drawing.Point(93, 108);
            this.txtVisiteurRapport.Name = "txtVisiteurRapport";
            this.txtVisiteurRapport.ReadOnly = true;
            this.txtVisiteurRapport.Size = new System.Drawing.Size(136, 22);
            this.txtVisiteurRapport.TabIndex = 7;
            // 
            // lstMedecins
            // 
            this.lstMedecins.FormattingEnabled = true;
            this.lstMedecins.ItemHeight = 16;
            this.lstMedecins.Location = new System.Drawing.Point(89, 186);
            this.lstMedecins.Name = "lstMedecins";
            this.lstMedecins.Size = new System.Drawing.Size(535, 212);
            this.lstMedecins.TabIndex = 7;
            // 
            // Accueil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1171, 553);
            this.Controls.Add(this.lstMedecins);
            this.Controls.Add(this.btnExportXml);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnRetour);
            this.Controls.Add(this.btnAfficherRapport);
            this.Controls.Add(this.txtRechercheMedecin);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Accueil";
            this.Text = "Accueil";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtRechercheMedecin;
        private System.Windows.Forms.Button btnAfficherRapport;
        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtBilanRapport;
        private System.Windows.Forms.TextBox txtMotifRapport;
        private System.Windows.Forms.DateTimePicker dtpDateRapport;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnExportXml;
        private System.Windows.Forms.TextBox txtVisiteurRapport;
        private System.Windows.Forms.ListBox lstMedecins;
    }
}