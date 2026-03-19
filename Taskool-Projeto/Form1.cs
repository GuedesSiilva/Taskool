using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taskool_Projeto
{
    public partial class autenticacao : Form
    {
        public autenticacao()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Login.Enabled = true;
            if (Control.IsKeyLocked(Keys.CapsLock))
            {
                MessageBox.Show("A tecla CAPSLOCK está ativada, desative para seguir!!");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void Login_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C || e.KeyCode == Keys.V || e.KeyCode == Keys.X)
            {
                e.SuppressKeyPress = true;
            }
        }
    }
}
