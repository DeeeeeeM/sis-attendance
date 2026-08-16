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
    public partial class Form2 : Form
    {
        int index;
        public Form2()
        {
            InitializeComponent();

            dgvStudents.ColumnCount = 20;
            dgvStudents.Columns[0].Name = "Lastname";
            dgvStudents.Columns[1].Name = "Firstname";
            dgvStudents.Columns[2].Name = "Middlename";
            dgvStudents.Columns[3].Name = "Email";
            dgvStudents.Columns[4].Name = "Student Number";
            dgvStudents.Columns[5].Name = "Year Level";
            dgvStudents.Columns[6].Name = "Age";
            dgvStudents.Columns[7].Name = "Birthday";
            dgvStudents.Columns[8].Name = "Contact No.";
            dgvStudents.Columns[9].Name = "Sex";
            dgvStudents.Columns[10].Name = "Address";
            dgvStudents.Columns[11].Name = "Mothers Name";
            dgvStudents.Columns[12].Name = "Occupation";
            dgvStudents.Columns[13].Name = "Contact Number";
            dgvStudents.Columns[14].Name = "Fathers Name";
            dgvStudents.Columns[15].Name = "Occupation";
            dgvStudents.Columns[16].Name = "Contact Number";
            dgvStudents.Columns[17].Name = "Skill 1";
            dgvStudents.Columns[18].Name = "Skill 2";
            dgvStudents.Columns[19].Name = "Skill 3";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            DataGridViewImageColumn dgvImage = new DataGridViewImageColumn();
            dgvImage.HeaderText = "1x1";
            dgvImage.ImageLayout = DataGridViewImageCellLayout.Stretch;
            dgvStudents.Columns.Add(dgvImage);

            DataGridViewImageColumn dgvImage1 = new DataGridViewImageColumn();
            dgvImage1.HeaderText = "F138";
            dgvImage1.ImageLayout = DataGridViewImageCellLayout.Stretch;
            dgvStudents.Columns.Add(dgvImage1);

            DataGridViewImageColumn dgvImage2 = new DataGridViewImageColumn();
            dgvImage2.HeaderText = "Birth Cert.";
            dgvImage2.ImageLayout = DataGridViewImageCellLayout.Stretch;
            dgvStudents.Columns.Add(dgvImage2);

            DataGridViewImageColumn dgvImage3 = new DataGridViewImageColumn();
            dgvImage3.HeaderText = "Diploma";
            dgvImage3.ImageLayout = DataGridViewImageCellLayout.Stretch;
            dgvStudents.Columns.Add(dgvImage3);
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Do you really want to exit?", "Dialog Title", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    Form3 frm3 = new Form3();
                    frm3.Show();
                }
                else
                {
                    e.Cancel = true;
                }
            }
            else
            {
                e.Cancel = true;
            }
        }

        //ADD BUTTON
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Form1 frm1 = new Form1(this);
            frm1.Show();
        }

        //UPDATE BUTTON
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //CONNECTION TO FORM1_1 or UPDATE FORM
                Form1_1 frm1_1 = new Form1_1(this);

            //INSERT VALUE IN TEXTBOX / NUM UP AND DOWN / COMBOBOX etc...
                frm1_1.txtLname.Text = dgvStudents.CurrentRow.Cells[0].Value.ToString();
                frm1_1.txtFname.Text = dgvStudents.CurrentRow.Cells[1].Value.ToString();
                frm1_1.txtMname.Text = dgvStudents.CurrentRow.Cells[2].Value.ToString();
                frm1_1.txtEmail.Text = dgvStudents.CurrentRow.Cells[3].Value.ToString();
                frm1_1.txtSnum.Text = dgvStudents.CurrentRow.Cells[4].Value.ToString();

                frm1_1.cmbYearLvl.SelectedItem = dgvStudents.CurrentRow.Cells[5].Value;

                frm1_1.numAge.Value = Convert.ToDecimal(dgvStudents.CurrentRow.Cells[6].Value);
                frm1_1.dtpBday.Value = Convert.ToDateTime(dgvStudents.CurrentRow.Cells[7].Value);

                frm1_1.txtContactNum.Text = dgvStudents.CurrentRow.Cells[8].Value.ToString();

            //RADIO BUTTON CHECKER
                string sex = dgvStudents.CurrentRow.Cells[9].Value.ToString();
                if (sex == "Male")
                {
                    frm1_1.rbMale.Checked = true;
                }
                else if (sex == "Female")
                {
                    frm1_1.rbFemale.Checked = true;
                }

                frm1_1.txtAddress.Text = dgvStudents.CurrentRow.Cells[10].Value.ToString();
                frm1_1.txtMotherName.Text = dgvStudents.CurrentRow.Cells[11].Value.ToString();
                frm1_1.txtMotherOccupation.Text = dgvStudents.CurrentRow.Cells[12].Value.ToString();
                frm1_1.txtMotherNum.Text = dgvStudents.CurrentRow.Cells[13].Value.ToString();
                frm1_1.txtFatherName.Text = dgvStudents.CurrentRow.Cells[14].Value.ToString();
                frm1_1.txtFatherOccupation.Text = dgvStudents.CurrentRow.Cells[15].Value.ToString();
                frm1_1.txtFatherNum.Text = dgvStudents.CurrentRow.Cells[16].Value.ToString();

                frm1_1.cmbSkill1.SelectedItem = dgvStudents.CurrentRow.Cells[17].Value;
                frm1_1.cmbSkill2.SelectedItem = dgvStudents.CurrentRow.Cells[18].Value;
                frm1_1.cmbSkill3.SelectedItem = dgvStudents.CurrentRow.Cells[19].Value;

            //INSERT PICTURE IN PICTURE BOX
                MemoryStream ms = new MemoryStream((byte[])dgvStudents.CurrentRow.Cells[20].Value);
                frm1_1.picImage.Image = Image.FromStream(ms);

                MemoryStream ms1 = new MemoryStream((byte[])dgvStudents.CurrentRow.Cells[21].Value);
                frm1_1.picImage1.Image = Image.FromStream(ms1);

                MemoryStream ms2 = new MemoryStream((byte[])dgvStudents.CurrentRow.Cells[22].Value);
                frm1_1.picImage2.Image = Image.FromStream(ms2);

                MemoryStream ms3 = new MemoryStream((byte[])dgvStudents.CurrentRow.Cells[23].Value);
                frm1_1.picImage3.Image = Image.FromStream(ms3);

            //SHOW FORM1_1 OR UPDATE FORM
                frm1_1.ShowDialog();
        }

        //DELETE BUTTON
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Do you want to delete this record?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int rowIndex = dgvStudents.CurrentCell.RowIndex;
                dgvStudents.Rows.RemoveAt(rowIndex);
            }
            else
            {
                MessageBox.Show("Record not Deleted", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

       
    }
}
