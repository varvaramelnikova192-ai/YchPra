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
    public partial class Rasp : Form
    {
        public Rasp()
        {
            InitializeComponent();
        }

        private void Rasp_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "центр_детского_творчестваDataSet.Расписание". При необходимости она может быть перемещена или удалена.
            this.расписаниеTableAdapter.Fill(this.центр_детского_творчестваDataSet.Расписание);

        }
    }
}
