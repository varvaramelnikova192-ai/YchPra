using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ЦДТ
{
    public partial class CDT : Form
    {
        public CDT()
        {
            InitializeComponent();
        }
        private void btnOpenDeti_Click(object sender, EventArgs e)
        {
            Deti detiForm = new Deti();

            detiForm.Show();
        }
        private void btnOpenRoditeli_Click(object sender, EventArgs e)
        {
            Roditeli roditeliForm = new Roditeli();

            roditeliForm.Show();
        }
        private void btnOpenMaterial_Click(object sender, EventArgs e)
        {
            Material Material = new Material();

            Material.Show();
        }
        private void btnOpenRaspForm_Click(object sender, EventArgs e)
        {
            Rasp Rasp = new Rasp();

            Rasp.Show();
        }
    }
}

