using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace APPLI_CR
{
    public partial class DernierRapport : Form
    {
        private gsbrapportsEntities db = new gsbrapportsEntities();
        private rapport dernierRapport = null;

        public DernierRapport()
        {
            InitializeComponent();
            this.Load += (s, e) => ChargerMedecins();
            txtRechercheMedecin.TextChanged += (s, e) => ChargerMedecins();
            btnAfficherRapport.Click += btnAfficherRapport_Click;
            btnExportXml.Click += btnExportXml_Click;
            btnRetour.Click += (s, e) => this.Close();
        }

        private void ChargerMedecins()
        {
            string filtre = txtRechercheMedecin.Text;
            lstMedecins.DataSource = db.medecins
                .Where(m => m.nom.Contains(filtre) || m.prenom.Contains(filtre))
                .OrderBy(m => m.nom)
                .ToList();
            lstMedecins.DisplayMember = "nom";
        }

        private void btnAfficherRapport_Click(object sender, EventArgs e)
        {
            if (lstMedecins.SelectedItem is medecin m)
            {
                dernierRapport = db.rapports
                    .Where(r => r.idMedecin == m.id)
                    .OrderByDescending(r => r.date)
                    .FirstOrDefault();

                if (dernierRapport != null)
                {
                    if (dernierRapport.date.HasValue) dtpDateRapport.Value = dernierRapport.date.Value;
                    var v = db.visiteurs.Find(dernierRapport.idVisiteur);
                    txtVisiteurRapport.Text = v != null ? v.nom + " " + v.prenom : "";
                    txtMotifRapport.Text = dernierRapport.motif;
                    txtBilanRapport.Text = dernierRapport.bilan;
                }
                else
                {
                    txtVisiteurRapport.Clear();
                    txtMotifRapport.Clear();
                    txtBilanRapport.Clear();
                    MessageBox.Show("Aucun rapport pour ce médecin.");
                }
            }
        }

        private void btnExportXml_Click(object sender, EventArgs e)
        {
            if (dernierRapport == null) return;

            SaveFileDialog sfd = new SaveFileDialog { Filter = "Fichier XML|*.xml", FileName = "rapport.xml" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                new XDocument(
                    new XElement("Rapport",
                        new XElement("Date", dtpDateRapport.Value.ToShortDateString()),
                        new XElement("Visiteur", txtVisiteurRapport.Text),
                        new XElement("Motif", txtMotifRapport.Text),
                        new XElement("Bilan", txtBilanRapport.Text)
                    )
                ).Save(sfd.FileName);

                MessageBox.Show("Export XML réussi !");
            }
        }
    }
}
