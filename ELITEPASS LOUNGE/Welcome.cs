using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ELITEPASS_LOUNGE
{
    public partial class Welcome : Form
    {
        public Welcome()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Login LForm = new Login();
            LForm.Show();

            this.Hide();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
