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
    public partial class frmSplashs : Form
    {
        public frmSplashs()
        {
            InitializeComponent();
        }

        private void tmtSplash_Tick(object sender, EventArgs e)
        {
            if(pgbSplash.Value < 100)
            {
                pgbSplash.Value = pgbSplash.Value + 1;
                lblnumero.Text = pgbSplash.Value.ToString() + " % ";
            }
            else
            {
                tmtSplash.Enabled = false;
                frmlogin abrir = new frmlogin();
                abrir.Show();
                this.Hide();
            }
        }
    }
}
