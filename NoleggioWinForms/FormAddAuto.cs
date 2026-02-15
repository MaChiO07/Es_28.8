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
    public partial class FormAddAuto : Form
    {

        private GestioneNoleggi gestione;
        public FormAddAuto(GestioneNoleggi g)
        {
            InitializeComponent();
            gestione = g;
        }


        private void btnSalva_Click(object sender, EventArgs e)
        {
            gestione.Veicoli.Add(new Automobile
            {
                Targa = txtTarga.Text,
                Modello = txtModello.Text,
                TariffaGiornaliera = decimal.Parse(txtTariffa.Text),
                NumeroPosti = int.Parse(txtPosti.Text)
            });

            MessageBox.Show("Auto aggiunta!");
            Close();
        }
    }
}
