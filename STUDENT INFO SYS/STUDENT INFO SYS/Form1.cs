using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace STUDENT_INFO_SYS
{
    public partial class Form1 : Form
    {
        //CONNECTION TO FORM 2
        Form2 fgrid;
        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
      
        public Form1(Form2 fg)
        {
            InitializeComponent();
            this.fgrid = fg;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string sex = " ";

            if (rbMale.Checked)
            {
                sex = "Male";
            }
            else if (rbFemale.Checked)
            {
                sex = "Female";
            }

            if (ValidateChildren(ValidationConstraints.Enabled))
            {
                MemoryStream ms = new MemoryStream();
                picImage.Image.Save(ms, picImage.Image.RawFormat);
                byte[] img = ms.ToArray();

                MemoryStream ms1 = new MemoryStream();
                picImage1.Image.Save(ms1, picImage1.Image.RawFormat);
                byte[] img1 = ms1.ToArray();

                MemoryStream ms2 = new MemoryStream();
                picImage2.Image.Save(ms2, picImage2.Image.RawFormat);
                byte[] img2 = ms2.ToArray();

                MemoryStream ms3 = new MemoryStream();
                picImage3.Image.Save(ms3, picImage3.Image.RawFormat);
                byte[] img3 = ms3.ToArray();

                fgrid.dgvStudents.Rows.Add(txtLname.Text, txtFname.Text, txtMname.Text, txtEmail.Text, txtSnum.Text,
                cmbYearLvl.SelectedItem, numAge.Value, dtpBday.Value, txtContactNum.Text, sex, txtAddress.Text, txtMotherName.Text,
                txtMotherOccupation.Text, txtMotherNum.Text, txtFatherName.Text, txtFatherOccupation.Text, txtFatherNum.Text,
                cmbSkill1.SelectedItem, cmbSkill2.SelectedItem, cmbSkill3.SelectedItem, img, img1, img2, img3);

                this.Close();
            }

            else
            {
                MessageBox.Show("Fill up the empty fields!");
            }

        }


        //UPLOAD BUTTONS
            private void btnUpload_Click(object sender, EventArgs e)
            {
                OpenFileDialog openfile = new OpenFileDialog();
                openfile.Filter = "Choose image (*.jpg; *.png; *.gif;) | *.jpg; *.png; *.gif;";
                if (openfile.ShowDialog() == DialogResult.OK)
                picImage.Image = Image.FromFile(openfile.FileName);
            }
            private void btnUpload1_Click(object sender, EventArgs e)
            {
                OpenFileDialog openfile1 = new OpenFileDialog();
                openfile1.Filter = "Choose image (*.jpg; *.png; *.gif;) | *.jpg; *.png; *.gif;";
                if (openfile1.ShowDialog() == DialogResult.OK)
                    picImage1.Image = Image.FromFile(openfile1.FileName);
            }
            private void btnUpload2_Click(object sender, EventArgs e)
            {
                OpenFileDialog openfile2 = new OpenFileDialog();
                openfile2.Filter = "Choose image (*.jpg; *.png; *.gif;) | *.jpg; *.png; *.gif;";
                if (openfile2.ShowDialog() == DialogResult.OK)
                    picImage2.Image = Image.FromFile(openfile2.FileName);
            }
            private void btnUpload3_Click(object sender, EventArgs e)
            {
                OpenFileDialog openfile3 = new OpenFileDialog();
                openfile3.Filter = "Choose image (*.jpg; *.png; *.gif;) | *.jpg; *.png; *.gif;";
                if (openfile3.ShowDialog() == DialogResult.OK)
                    picImage3.Image = Image.FromFile(openfile3.FileName);
            }


        //VALIDATIONS
            private void txtLname_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtLname.Text))
                {
                    e.Cancel = true;
                    txtLname.Focus();
                    errorProvider.SetError(txtLname, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtLname, String.Empty);
                }
            }

            private void txtFname_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtFname.Text))
                {
                    e.Cancel = true;
                    txtFname.Focus();
                    errorProvider.SetError(txtFname, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtFname, String.Empty);
                }
            }

            private void txtMname_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtMname.Text))
                {
                    e.Cancel = true;
                    txtMname.Focus();
                    errorProvider.SetError(txtMname, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtMname, String.Empty);
                }
            }

            private void txtEmail_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    e.Cancel = true;
                    txtEmail.Focus();
                    errorProvider.SetError(txtEmail, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtEmail, String.Empty);
                }
            }

            private void txtSnum_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtSnum.Text))
                {
                    e.Cancel = true;
                    txtSnum.Focus();
                    errorProvider.SetError(txtSnum, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtSnum, String.Empty);
                }
            }

            private void txtContactNum_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtContactNum.Text))
                {
                    e.Cancel = true;
                    txtContactNum.Focus();
                    errorProvider.SetError(txtContactNum, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtContactNum, String.Empty);
                }
            }

            private void cmbYearLvl_Validating(object sender, CancelEventArgs e)
            {
                if (cmbYearLvl.SelectedItem == null)
                {
                    e.Cancel = true;
                    cmbYearLvl.Focus();
                    errorProvider.SetError(cmbYearLvl, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(cmbYearLvl, String.Empty);
                }
            }

            private void numAge_Validating(object sender, CancelEventArgs e)
            {
                if (numAge.Value < 15)
                {
                    e.Cancel = true;
                    errorProvider.SetError(numAge, "Your age cannot be 15 below!");
                }
                else if (numAge.Value > 150)
                {
                    e.Cancel = true;
                    errorProvider.SetError(numAge, "Your age cannot be this higher!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(numAge, String.Empty);
                }
            }

            private void txtAddress_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    e.Cancel = true;
                    txtAddress.Focus();
                    errorProvider.SetError(txtAddress, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtAddress, String.Empty);
                }
            }

            private void txtMotherName_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtMotherName.Text))
                {
                    e.Cancel = true;
                    txtMotherName.Focus();
                    errorProvider.SetError(txtMotherName, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtMotherName, String.Empty);
                }
            }

            private void txtMotherOccupation_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtMotherOccupation.Text))
                {
                    e.Cancel = true;
                    txtMotherOccupation.Focus();
                    errorProvider.SetError(txtMotherOccupation, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtMotherOccupation, String.Empty);
                }
            }

            private void txtMotherNum_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtMotherNum.Text))
                {
                    e.Cancel = true;
                    txtMotherNum.Focus();
                    errorProvider.SetError(txtMotherNum, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtMotherNum, String.Empty);
                }
            }

            private void txtFatherName_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtFatherName.Text))
                {
                    e.Cancel = true;
                    txtFatherName.Focus();
                    errorProvider.SetError(txtFatherName, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtFatherName, String.Empty);
                }
            }

            private void txtFatherOccupation_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtFatherOccupation.Text))
                {
                    e.Cancel = true;
                    txtFatherOccupation.Focus();
                    errorProvider.SetError(txtFatherOccupation, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtFatherOccupation, String.Empty);
                }
            }

            private void txtFatherNum_Validating(object sender, CancelEventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtFatherNum.Text))
                {
                    e.Cancel = true;
                    txtFatherNum.Focus();
                    errorProvider.SetError(txtFatherNum, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(txtFatherNum, String.Empty);
                }
            }

            private void cmbSkill1_Validating(object sender, CancelEventArgs e)
            {
                if (cmbSkill1.SelectedItem == null)
                {
                    e.Cancel = true;
                    cmbSkill1.Focus();
                    errorProvider.SetError(cmbSkill1, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(cmbSkill1, String.Empty);
                }
            }

            private void cmbSkill2_Validating(object sender, CancelEventArgs e)
            {
                if (cmbSkill2.SelectedItem == null)
                {
                    e.Cancel = true;
                    cmbSkill2.Focus();
                    errorProvider.SetError(cmbSkill2, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(cmbSkill2, String.Empty);
                }
            }

            private void cmbSkill3_Validating(object sender, CancelEventArgs e)
            {
                if (cmbSkill3.SelectedItem == null)
                {
                    e.Cancel = true;
                    cmbSkill3.Focus();
                    errorProvider.SetError(cmbSkill3, "This field should not be left blank!");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider.SetError(cmbSkill3, String.Empty);
                }
            }


        //RESTRICTIONS
            private void txtLname_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            private void txtFname_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            private void txtMname_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '/')
                {
                    e.Handled = true;
                }
            }

            private void txtEmail_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '@' && e.KeyChar != '.' && e.KeyChar != '_')
                {
                    e.Handled = true;
                }
            }

            private void txtSnum_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            private void txtContactNum_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            private void txtAddress_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '#' && e.KeyChar != ',' && e.KeyChar != '-' && e.KeyChar != ' ' && e.KeyChar != '.')
                {
                    e.Handled = true;
                }
            }

            private void txtMotherName_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            private void txtMotherOccupation_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            private void txtMotherNum_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            private void txtFatherName_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            private void txtFatherOccupation_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }

            private void txtFatherNum_KeyPress(object sender, KeyPressEventArgs e)
            {
                //ALLOW LETTER AND NUMBER ONLY
                if (!char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            }


        //CLEAR METHOD
            public void ClearText()
            {
                txtLname.Clear();
                txtFname.Clear();
                txtMname.Clear();
                txtEmail.Clear();
                txtSnum.Clear();
                txtContactNum.Clear();
                txtAddress.Clear();
                txtMotherName.Clear();
                txtMotherOccupation.Clear();
                txtMotherNum.Clear();
                txtFatherName.Clear();
                txtFatherOccupation.Clear();
                txtFatherNum.Clear();
                cmbYearLvl.SelectedIndex = -1;
                cmbSkill1.SelectedIndex = -1;
                cmbSkill2.SelectedIndex = -1;
                cmbSkill3.SelectedIndex = -1;
                picImage.Image = null;
                picImage1.Image = null;
                picImage2.Image = null;
                picImage3.Image = null;
                rbMale.Checked = false;
                rbFemale.Checked = false;
                numAge.Value = 15;
                dtpBday.ResetText();
            }

            private void btnClear_Click(object sender, EventArgs e)
            {
                ClearText();
            }
    }
}