using NoleggioLibrary;
namespace NoleggioWinForms
{
    public partial class MainForm : Form
    {
        private GestioneNoleggi gestione = new GestioneNoleggi();

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnAuto_Click(object sender, EventArgs e)
        {
            var form = new FormAddAuto(gestione);
            form.ShowDialog();
        }

        private void btnFurgone_Click(object sender, EventArgs e)
        {
            var form = new FormAddFurgone(gestione);
            form.ShowDialog();
        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            var form = new FormAddCliente(gestione);
            form.ShowDialog();
        }

        private void btnNoleggio_Click(object sender, EventArgs e)
        {
            var form = new FormAddNoleggio(gestione);
            form.ShowDialog();
        }

        private void btnVisualizza_Click(object sender, EventArgs e)
        {
            var form = new FormVisualizzaNoleggi(gestione);
            form.ShowDialog();
        }

        private void btnDettaglio_Click(object sender, EventArgs e)
        {
            var form = new FormDettaglioNoleggio(gestione);
            form.ShowDialog();
        }

        private void btnSalva_Click(object sender, EventArgs e)
        {
            CsvManager.SalvaTutto(gestione);
            MessageBox.Show("File CSV salvati!");
        }
    }
}
