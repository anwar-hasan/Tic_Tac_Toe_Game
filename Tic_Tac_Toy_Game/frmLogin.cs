using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Game_Tic_Tac_Toy
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmStartGame frmStartGame = new frmStartGame(txtBxPlayer1.Text, txtBxPlayer2.Text);
            frmStartGame.Show();

        }

        private void txtBxPlayer1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBxPlayer1_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBxPlayer1.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtBxPlayer1, "Please put name's player1");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtBxPlayer1, "");
            }
        }

        private void textBox2_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBxPlayer2.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtBxPlayer2, "Please put name's player2");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtBxPlayer2, "");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
