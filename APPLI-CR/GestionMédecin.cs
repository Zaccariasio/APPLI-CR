using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APPLI_CR
{
    public partial class GestionMédecin : Form
        {
            private gsbrapportsEntities db = new gsbrapportsEntities();

            public GestionMédecin()
            {
                InitializeComponent();
                this.Load += GestionMédecin_Load;
                btnRechercher.Click += btnRechercher_Click;
                dgvMedecins.CellClick += dgvMedecins_CellClick;
                btnAjouter.Click += btnAjouter_Click;
                btnModifier.Click += btnModifier_Click;
                btnRetour.Click += (s, e) => this.Close();
            }

            private void GestionMédecin_Load(object sender, EventArgs e)
            {
            cbFiltreDep.Items.Add("Tous");
            cbFiltreDep.Items.AddRange(db.medecins.Select(m => m.departement).Distinct().OrderBy(d => d).ToList().Cast<object>().ToArray());
            cbFiltreDep.SelectedIndex = 0;

                ActualiserTableau();
            }

            private void ActualiserTableau()
            {
                var liste = db.medecins.AsQueryable();

                if (!string.IsNullOrWhiteSpace(txtFiltreNom.Text))
                    liste = liste.Where(m => m.nom.Contains(txtFiltreNom.Text));

                if (cbFiltreDep.SelectedIndex > 0)
                {
                    int dep = (int)cbFiltreDep.SelectedItem;
                    liste = liste.Where(m => m.departement == dep);
                }

                dgvMedecins.DataSource = liste.OrderBy(m => m.nom).ToList();
                if (dgvMedecins.Columns["rapport"] != null)
                    dgvMedecins.Columns["rapport"].Visible = false;
            }

            private void btnRechercher_Click(object sender, EventArgs e) => ActualiserTableau();

            private void dgvMedecins_CellClick(object sender, DataGridViewCellEventArgs e)
            {
                if (dgvMedecins.CurrentRow?.DataBoundItem is medecin m)
                {
                    txtNom.Text = m.nom;
                    txtPrenom.Text = m.prenom;
                    txtAdresse.Text = m.adresse;
                    txtTel.Text = m.tel;
                    txtSpecialite.Text = m.specialiteComplementaire;
                    txtDepartement.Text = m.departement.ToString();
                }
            }

            private void btnAjouter_Click(object sender, EventArgs e)
            {
                if (!int.TryParse(txtDepartement.Text, out int dep)) return;

                db.medecins.Add(new medecin
                {
                    id = db.medecins.Any() ? db.medecins.Max(m => m.id) + 1 : 1,
                    nom = txtNom.Text,
                    prenom = txtPrenom.Text,
                    adresse = txtAdresse.Text,
                    tel = txtTel.Text,
                    specialiteComplementaire = txtSpecialite.Text,
                    departement = dep
                });

                db.SaveChanges();
                ActualiserTableau();
                MessageBox.Show("Médecin ajouté !");
            }

            private void btnModifier_Click(object sender, EventArgs e)
            {
                if (dgvMedecins.CurrentRow?.DataBoundItem is medecin m && int.TryParse(txtDepartement.Text, out int dep))
                {
                    m.nom = txtNom.Text;
                    m.prenom = txtPrenom.Text;
                    m.adresse = txtAdresse.Text;
                    m.tel = txtTel.Text;
                    m.specialiteComplementaire = txtSpecialite.Text;
                    m.departement = dep;

                    db.SaveChanges();
                    ActualiserTableau();
                    MessageBox.Show("Médecin modifié !");
                }
            }

            // Bouton Supprimer (relié à button4_Click dans le Designer)
            private void button4_Click(object sender, EventArgs e)
            {
                if (dgvMedecins.CurrentRow?.DataBoundItem is medecin m)
                {
                    try
                    {
                        db.medecins.Remove(m);
                        db.SaveChanges();
                        ActualiserTableau();
                        MessageBox.Show("Médecin supprimé !");
                    }
                    catch
                    {
                        MessageBox.Show("Impossible : ce médecin a déjà des rapports.");
                    }
                }
            }
        }
}
