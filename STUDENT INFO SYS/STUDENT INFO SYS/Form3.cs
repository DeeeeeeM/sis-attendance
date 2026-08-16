using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STUDENT_INFO_SYS
{
    public partial class Form3 : Form
    {

        public Form3()
        {
            InitializeComponent();
        }

        //FORCE CLOSING
        private void Form3_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.Close();
        }

        public void Login()
        {
            //FOR ERROR VALIDATION
            if (ValidateChildren(ValidationConstraints.Enabled))
            {
                //USER PASS CHECKER
                if (txtUser.Text == "admin" && txtPass.Text == "admin123")
                {
                    //1. SHOW MSG BOX
                    MessageBox.Show("Success");

                    //2. SHOW FORM2 / SYSTEM PAGE
                    //CREATE OBJECT FOR FORM 2 TO CONNECT
                    Form2 frm2 = new Form2();
                    frm2.Show();

                    //3. HIDE FORM3 / LOGIN PAGE
                    this.Hide();
                }

                //IF WRONG MSG BOX WILL APPEAR
                else
                {
                    MessageBox.Show("Error Try Again!");
                }
            }
            //IF WRONG MSG BOX WILL APPEAR
            else
            {
                MessageBox.Show("Please fill up the empty fields!");
            }
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login();
        }

        //VALIDATION
        private void txtPass_Validating(object sender, CancelEventArgs e)
        {
            //IF EMPTY, ERROR
            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                e.Cancel = true;
                errorProvider.SetError(txtPass, "This field should not be left blank!");
            }
            //IF NOT EMPTY PROGRAM WILL CONTINUE
            else
            {
                e.Cancel = false;
                errorProvider.SetError(txtPass, String.Empty);
            }
        }

        private void txtUser_Validating_1(object sender, CancelEventArgs e)
        {
            //IF EMPTY, ERROR
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                e.Cancel = true;
                errorProvider.SetError(txtUser, "This field should not be left blank!");
            }
            //IF NOT EMPTY PROGRAM WILL CONTINUE
            else
            {
                e.Cancel = false;
                errorProvider.SetError(txtUser, String.Empty);
            }
        }

        //RESTRICTION
        private void txtUser_KeyPress(object sender, KeyPressEventArgs e)
        {
            //ALLOW LETTER AND NUMBER ONLY
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtUser_Validating(object sender, CancelEventArgs e)
        {

        }

        private void txtUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                Login();
        }

        private void txtPass_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                Login();
        }
    }
}
