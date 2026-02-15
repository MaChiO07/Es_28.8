using NoleggioLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NoleggioWinForms
{
    public partial class FormAddNoleggio : Form
    {
        private GestioneNoleggi gestione;

        public FormAddNoleggio(GestioneNoleggi g)
        {
            InitializeComponent();
            gestione = g;

            cmbVeicoli.DataSource = gestione.Veicoli;
            cmbVeicoli.DisplayMember = "Targa";

            cmbClienti.DataSource = gestione.Clienti;
            cmbClienti.DisplayMember = "CodiceFiscale";
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtGiorni.Text, out int giorni))
            {
                MessageBox.Show("Numero giorni non valido!");
                return;
            }

            var veicolo = (Veicolo)cmbVeicoli.SelectedItem;
            var cliente = (Cliente)cmbClienti.SelectedItem;

            gestione.Noleggi.Add(new Noleggio
            {
                Id = gestione.Noleggi.Count + 1,
                Veicolo = veicolo,
                Cliente = cliente,
                DataInizio = dtpData.Value,
                NumeroGiorni = giorni
            });

            MessageBox.Show("Noleggio aggiunto!");
            Close();
        }
    }
}
