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
    public partial class Accueil : Form
    {
        public Accueil()
        {
            InitializeComponent();

            btnGestionMedecins.Click += btnGestionMedecins_Click;
            btnDernierRapport.Click += btnDernierRapport_Click;
            btnQuitter.Click += btnQuitter_Click;
        }

        private void Connexion_Load(object sender, EventArgs e)
        {
            // Conservé vide car référencé dans Accueil.Designer.cs
        }

        private void btnGestionMedecins_Click(object sender, EventArgs e)
        {
            GestionMédecin formMedecin = new GestionMédecin();
            formMedecin.FormClosed += (s, args) => this.Show();
            formMedecin.Show();
            this.Hide();
        }

        private void btnDernierRapport_Click(object sender, EventArgs e)
        {
            DernierRapport formRapport = new DernierRapport();
            formRapport.FormClosed += (s, args) => this.Show();
            formRapport.Show();
            this.Hide();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
