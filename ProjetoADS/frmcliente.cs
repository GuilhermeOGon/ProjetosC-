using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoADS
{
    public partial class frmcliente : Form
    {
        public frmcliente()
        {
            InitializeComponent();
            DesabilitarCampos();
        }

        private void btnnovo_Click(object sender, EventArgs e)
        {
            HabilitarCampos();
        }

        public void DesabilitarCampos()
        {
            txtcodigo.Enabled = false;
            txtidade.Enabled = false;
            txtnome.Enabled = false;
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtcodigo.Clear();
            txtidade.Clear();
            txtnome.Clear();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            frmmenuprincipal abrir = new frmmenuprincipal();
            abrir.Show();
            this.Hide();
        }

        public void HabilitarCampos()
        {
            txtcodigo.Enabled = true;
            txtidade.Enabled = true;
            txtnome.Enabled = true;
        }
    }
}
