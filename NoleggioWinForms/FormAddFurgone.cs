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
using NoleggioLibrary;

namespace NoleggioWinForms
{
    public partial class FormAddFurgone : Form
    {
        private GestioneNoleggi gestione;

        public FormAddFurgone(GestioneNoleggi g)
        {
            InitializeComponent();
            gestione = g;
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtTariffa.Text, out decimal tariffa) ||
                !int.TryParse(txtCapacita.Text, out int capacita))
            {
                MessageBox.Show("Dati numerici non validi!");
                return;
            }

            gestione.Veicoli.Add(new Furgone
            {
                Targa = txtTarga.Text,
                Modello = txtModello.Text,
                TariffaGiornaliera = tariffa,
                CapacitaCaricoKg = capacita
            });

            MessageBox.Show("Furgone aggiunto!");
            Close();
        }
    }
}
