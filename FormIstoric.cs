using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proiect
{
    public partial class FormIstoric : Form
    {  
        public FormIstoric(List<Tranzactie> istoricClient, string numeClient)
        {
            InitializeComponent();

            this.Text = "Istoric rezervări pentru: " + numeClient;

            BindingSource bs = new BindingSource();
            bs.DataSource = istoricClient;

            dgvIstoric.DataSource = bs;
        }
        private void FormIstoric_Load(object sender, EventArgs e) { }
        private void btnInchide_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
