using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace Florist
{
    public partial class Products : Form
    {
        public Products()
        {
            InitializeComponent();
            groupOrder.Visible = false;
            groupProduct.Visible = false;
        }
        int numAllRec = 0;
        ClassAdo classAdo = new ClassAdo();
        String sqlProduct = "SELECT ProductArticleNumber,ProductName,ProductDescription,ProductManufacturer,ProductCost,ProductDiscountAmount,СurrentDiscount,ProductPhoto from Product where 1=1";
        String sqlNow = "";
        string order = "SELECT * FROM [Order]";

        public void getDgvProduct(DataSet ds)
        {
            int NowNumRec = ds.Tables[0].Rows.Count;
            textBox2.Text = NowNumRec.ToString() + "/" + numAllRec.ToString();
            dgvProduct.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvProduct.Rows.Clear();
            dgvProduct.Columns.Clear();
            DataGridViewImageColumn imgColumn = new DataGridViewImageColumn();
            imgColumn.Name = "ProductPhoto";
            dgvProduct.Columns.Add(imgColumn);
            dgvProduct.Columns.Add("ProductArticleNumber", "ProductArticleNumber");
            dgvProduct.Columns.Add("ProductName", "ProductName");
            dgvProduct.Columns.Add("ProductCost", "ProductCost");
            dgvProduct.Columns["ProductPhoto"].Width = 150;
            dgvProduct.Columns["ProductArticleNumber"].Width = 5;
            dgvProduct.Columns["ProductName"].Width = 300;
            dgvProduct.Columns["ProductCost"].Width = 150;

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                dgvProduct.Rows.Add();
                dgvProduct.Rows[i].Height = 100;
                String imgFile = "";
                if (ds.Tables[0].Rows[i][7].ToString() != "")
                {
                    imgFile = ds.Tables[0].Rows[i][7].ToString();
                }
                else
                {
                    imgFile = "picture.png";
                }
                imgFile = "img/" + imgFile;

                Image image = new Bitmap(imgFile);
                Bitmap result = new Bitmap(image, 150, 150);

                dgvProduct.Rows[i].Cells["ProductPhoto"].Value = result;



                dgvProduct.Rows[i].Cells["ProductArticleNumber"].Value = ds.Tables[0].Rows[i][0];
                String str = "Наиминование товара: " + ds.Tables[0].Rows[i][1].ToString() + "\n" +
                "Описание товара:" + ds.Tables[0].Rows[i][2].ToString() + "\n" +
                "Производитель:" + ds.Tables[0].Rows[i][3].ToString() +
                "\n" + "Цена:" + ds.Tables[0].Rows[i][4].ToString();

                dgvProduct.Rows[i].Cells["ProductName"].Value = str;
                dgvProduct.Rows[i].Cells["ProductCost"].Value = "Размер скидки: " + ds.Tables[0].Rows[i][5] + "%";

                decimal cost = decimal.Parse(ds.Tables[0].Rows[i][4].ToString());

                decimal proc = int.Parse(ds.Tables[0].Rows[i][6].ToString());
                decimal newCost = cost - (cost * proc / 100);
                dgvProduct.Rows[i].Cells["ProductName"].Value = str + "\n" + "Новая цена:" + newCost.ToString();



            }

        }

        private void Products_Load(object sender, EventArgs e)
        {
            sqlNow = sqlProduct;
            DataSet ds = classAdo.GetDataSet(sqlNow);
            numAllRec = ds.Tables[0].Rows.Count;
            getDgvProduct(ds);
        }
        public void addOrder(String sqlNom)
        {
            sqlNow = sqlProduct;
            if (rbVazrast.Checked)
            {
                sqlNow += " ORDER BY ProductCost ASC";
            }
            if (rbUbiv.Checked)
            {
                sqlNow += " ORDER BY ProductCost DESC";
            }
            DataSet ds = classAdo.GetDataSet(sqlNom);
            getDgvProduct(ds);
        }
        private void rbVazrast_CheckedChanged(object sender, EventArgs e)
        {
            addOrder(sqlNow);
        }

        private void rbUbiv_CheckedChanged(object sender, EventArgs e)
        {
            addOrder(sqlNow);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            sqlNow = sqlProduct;
            if(cbFilter.SelectedIndex==1)
            {
                sqlNow += " AND ProductDiscountAmount<" + "10";
            }
            else if (cbFilter.SelectedIndex==2)
            {
                sqlNow += " AND ProductDiscountAmount BETWEEN " + "10 AND 15";
            }
            else if (cbFilter.SelectedIndex == 3)
            {
                sqlNow += " AND ProductDiscountAmount>=" + "15";
            }
            addOrder(sqlNow);
        }
        int OrderID = 0;
        private void btnOrder_Click(object sender, EventArgs e)
        {
            Order order = new Order();
            order.lblNOrder.Text = OrderID.ToString();
            order.lblUser.Text = lblUser.Text;
            order.ShowDialog();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            sqlNow = sqlProduct;
            if (txtSearch.Text != "")
            {
                sqlNow += " AND ProductName Like " + "'" + txtSearch.Text + "%" + "'";
            }
            else
            {
                sqlNow = sqlProduct;
            }
            addOrder(sqlNow);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            
        }
        
        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (OrderID == 0)
            {
                SqlCommand command = classAdo.StProcExec("AddOrder");

                //int nRowStucture = dgvProduct.CurrentRow.Index;

                //command.Parameters.Add("@OrderStructure", SqlDbType.NVarChar,100);
                command.Parameters.Add("@OrderDate", SqlDbType.Date);
                command.Parameters.Add("@FIO", SqlDbType.NVarChar,100);
                command.Parameters.Add("@CodeReceived", SqlDbType.Int);
                command.Parameters.Add("@OrderStatus", SqlDbType.NChar, 250);

                //command.Parameters["@OrderStructure"].Value = int.Parse(dgvProduct[1, nRowStucture].Value.ToString());
                command.Parameters["@OrderDate"].Value = DateTime.Now.ToShortDateString();                                
                command.Parameters["@FIO"].Value = lblUser.Text;
                

                command.Parameters.Add("@OrderID", SqlDbType.Int);

                Random rnd = new Random();
                int code = rnd.Next(100, 999);
                command.Parameters["@CodeReceived"].Value = (code + 1);

                command.Parameters["@OrderStatus"].Value = "Новый";

                command.Parameters["@OrderID"].Direction = ParameterDirection.Output;
                command.ExecuteNonQuery();
                OrderID = int.Parse(command.Parameters["@OrderID"].Value.ToString());
                MessageBox.Show($"Добавлен новый заказ.");
            }
            int nRow = dgvProduct.CurrentRow.Index;
            String productArticle = dgvProduct[1, nRow].Value.ToString();

            SqlCommand command1 = classAdo.StProcExec("AddOrderProduct");

            command1.Parameters.Add("@OrderID", SqlDbType.Int);
            command1.Parameters.Add("@ProductArticleNumber", SqlDbType.NChar, 100);
            command1.Parameters.Add("@OrderQuantity", SqlDbType.Int);

            command1.Parameters["@OrderId"].Value = OrderID;
            command1.Parameters["@ProductArticleNumber"].Value = productArticle;
            command1.Parameters["@OrderQuantity"].Value = 1;
            
            command1.ExecuteNonQuery();
            MessageBox.Show($"Продукт" + productArticle + " добавлен в заказ" + OrderID);
            btnOrder.Visible = true;
            groupOrder.Visible = true;
        }

        private void btnAllOrder_Click(object sender, EventArgs e)
        {
            ZAK zak = new ZAK();
            zak.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            newProduct newPr = new newProduct();
            newPr.ShowDialog();          
        }

        private void button4_Click(object sender, EventArgs e)
        {
            newProduct newPr = new newProduct();
            newPr.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            newProduct newPr = new newProduct();
            newPr.ShowDialog();
        }

        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

