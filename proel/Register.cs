using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proel
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }
        REGISTRATIONDataContext db = new REGISTRATIONDataContext();

        private void Register_Load(object sender, EventArgs e)
        {
            BorderRadius br = new BorderRadius();
            br.Radius(this);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearPlaceholder();
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            bool emailCheck = db.USER_INFOs.Any(u => u.EMAIL == txtEmail.Text);

            DateTime date = dtpBirthday.Value;
            Error(txtFirstname, "Input Firstname");
            Error(txtLastname, "Input Lastname");
            Error(txtAddress, "Input Address");
            Error(txtPhoneNumber, "Input Phone Number");
            Error(txtUsername, "Input Username");
            Error(txtPassword, "Input Password");

            
            if(!EmailValidation(txtEmail.Text) ||string.IsNullOrEmpty(txtEmail.Text))
            {
                txtEmail.Clear();
                txtEmail.PlaceholderText = "Invalid Email";
                txtEmail.PlaceholderForeColor = Color.Red;
            }
            else if (emailCheck)
            {
                txtEmail.Clear();
                txtEmail.PlaceholderText = "Email already taken";
                txtEmail.PlaceholderForeColor = Color.Red;
                return;
            }
            else if (!PasswordValidation(txtPassword.Text))
            {
                txtPassword.Clear();
                txtPassword.PlaceholderText = "Invalid Password";
                txtPassword.PlaceholderForeColor = Color.Red;
            }
            else if (txtConfirmP.Text != txtPassword.Text && string.IsNullOrEmpty(txtConfirmP.Text))
            {
                txtConfirmP.Clear();
                txtConfirmP.PlaceholderText = "Match the Password";
                txtConfirmP.PlaceholderForeColor = Color.Red;
            }
            else
            {
                db.SP_REGISTER(txtFirstname.Text,
                    txtLastname.Text,
                    Gender(),
                    date,
                    txtAddress.Text,
                    txtEmail.Text,
                    txtPhoneNumber.Text,
                    txtUsername.Text,
                    txtConfirmP.Text);
                ClearPlaceholder();
                MessageBox.Show("Successfully Registered");
            }
        }

        public bool EmailValidation(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            string emailPattern = @"^[^@\s]+@[^@\s]+\.(com|net|org|gov)$";
            return Regex.IsMatch(email, emailPattern, RegexOptions.IgnoreCase);
        }

        public bool PasswordValidation(string password)
        {
            string passwordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[-+_!@#$%^&*.,?]).+$";
            return Regex.IsMatch(password, passwordPattern,RegexOptions.IgnoreCase);
        }

        public void ClearPlaceholder()
        {

            foreach (Control m in Controls)
            {
                if (m is Guna2TextBox u)
                {
                    txtFirstname.Clear();
                    txtLastname.Clear();
                    cmbGender.SelectedIndex = -1;
                    txtAddress.Clear();
                    txtPhoneNumber.Clear();
                    txtEmail.Clear();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtConfirmP.Clear();

                    txtFirstname.Focus();
                    u.PlaceholderText = "";
                }
            }
        }
        public string Gender()
        {
            string gender = "";
            if(cmbGender.Text == "Male")
            {
                gender = cmbGender.Text;
            }
            else if(cmbGender.Text == "Female")
            {
                gender = cmbGender.Text;
            }
            else if (cmbGender.Text == "Unspecified")
            {
                gender = cmbGender.Text;
            }
            return gender;
        }
        public  void Error(Control m,  string msg)
        {
            if (m is Guna2TextBox txt)
            {
                if (string.IsNullOrEmpty(txt.Text))
                {
                    txt.PlaceholderText = msg;
                    txt.PlaceholderForeColor = Color.Red;
                }
            }
        }
    }
}
