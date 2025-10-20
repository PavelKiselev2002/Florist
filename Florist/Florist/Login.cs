using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Florist
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        String str = "";
        private void button1_Click(object sender, EventArgs e)
        {
            ClassAdo classAdo = new ClassAdo();
            String sqlUler = "Select * FROM [User],Role WHERE [User].UserRole=Role.RoleID AND UserLogin =" + "'" + txtLogin.Text + "'" + "AND UserPassword=" + "'" + txtPassword.Text + "'";
            //MessageBox.Show(sqlUler);
            DataSet ds = classAdo.GetDataSet(sqlUler);

            if (ds.Tables[0].Rows.Count == 0)
            {
                MessageBox.Show("Пользователь не найден!");
                button1.Visible = false;    
                groupCaptcha.Visible = true;
                Captcha captcha = new Captcha();
                pictureBox11.Image = captcha.CreateImage(pictureBox1.Width, pictureBox1.Height, ref str);
                


            }
            else
            {
                string userName = ds.Tables[0].Rows[0][1].ToString() + " " + ds.Tables[0].Rows[0][2].ToString() + " " + ds.Tables[0].Rows[0][8].ToString();
                string role = ds.Tables[0].Rows[0][8].ToString();
                MessageBox.Show(role + " " + userName + ", добро пожаловать в систему");

                Products products = new Products();
                products.lblUser.Text = userName;

                if (role == "Менеджер")
                {
                    products.groupOrder.Visible = true;
                    products.groupProduct.Visible = false;
                    
                }
                if (role == "Администратор")
                {
                    products.groupOrder.Visible = true;
                    products.btnAllOrder.Visible = true;;
                }
                products.Text = "Список товаров." + role;
                products.ShowDialog();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtCaptcha.Text == str)
            {
                MessageBox.Show("Верно! Введите логин и пароль!");
                button1.Enabled = true;
                groupCaptcha.Visible = false;
            }
            else
            {
                MessageBox.Show("Не верно!попробуйте снова!");
                groupCaptcha.Visible = true;
                Captcha captcha = new Captcha();
                pictureBox11.Image = captcha.CreateImage(pictureBox11.Width, pictureBox11.Height, ref str);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Products products = new Products();
            products.lblUser.Text = "Гость";
            products.ShowDialog();
        }
    }
}
