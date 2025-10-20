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
    public partial class newProduct : Form
    {
        public newProduct()
        {
            InitializeComponent();
        }
        ClassAdo classAdo = new ClassAdo();
        string newProd = "SELECT * FROM [Product]";
        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand command1 = classAdo.StProcExec("AddProduct");

            command1.Parameters.Add("@ProductArticleNumber", SqlDbType.NVarChar,100);
            command1.Parameters.Add("@ProductName", SqlDbType.NVarChar,250);
            command1.Parameters.Add("@ProductUnit", SqlDbType.NVarChar, 250);
            command1.Parameters.Add("@ProductCost", SqlDbType.Decimal);
            command1.Parameters.Add("@ProductDiscountAmount", SqlDbType.TinyInt);
            command1.Parameters.Add("@ProductManufacturer", SqlDbType.NVarChar, 250);
            command1.Parameters.Add("@ProductProvider", SqlDbType.NVarChar, 250);
            command1.Parameters.Add("@ProductCategory", SqlDbType.NVarChar, 250);
            command1.Parameters.Add("@СurrentDiscount", SqlDbType.TinyInt);
            command1.Parameters.Add("@ProductQuantityInStock", SqlDbType.Int);
            command1.Parameters.Add("@ProductDescription", SqlDbType.NVarChar, 250);

            command1.Parameters["@ProductArticleNumber"].Value = txtProductArticleNumber.Text;
            command1.Parameters["@ProductName"].Value = txtProductName.Text;
            command1.Parameters["@ProductUnit"].Value = txtProductUnit.Text;
            command1.Parameters["@ProductCost"].Value = txtProductCost.Text;
            command1.Parameters["@ProductDiscountAmount"].Value = txtProductDiscountAmount.Text;
            command1.Parameters["@ProductManufacturer"].Value = txtProductManufacturer.Text;
            command1.Parameters["@ProductProvider"].Value = txtProductProvider.Text;
            command1.Parameters["@ProductCategory"].Value = txtProductCategory.Text;
            command1.Parameters["@СurrentDiscount"].Value = txtСurrentDiscount.Text;
            command1.Parameters["@ProductQuantityInStock"].Value = txtProductQuantityInStock.Text;
            command1.Parameters["@ProductDescription"].Value = txtProductDescription.Text;
           
            command1.ExecuteNonQuery();
            MessageBox.Show($"Новый продукт добавлен в базу");
            classAdo.DataGridBind(newProd, dgvNewProduct);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand command1 = classAdo.StProcExec("UpdProduct");

            int nRow = dgvNewProduct1.CurrentRow.Index;

            command1.Parameters.Add("@ProductArticleNumber", SqlDbType.NVarChar, 100);
            command1.Parameters.Add("@ProductName", SqlDbType.NVarChar, 250);
            command1.Parameters.Add("@ProductUnit", SqlDbType.NVarChar, 250);
            command1.Parameters.Add("@ProductCost", SqlDbType.Decimal);
            command1.Parameters.Add("@ProductDiscountAmount", SqlDbType.TinyInt);
            command1.Parameters.Add("@ProductManufacturer", SqlDbType.NVarChar, 250);
            command1.Parameters.Add("@ProductProvider", SqlDbType.NVarChar, 250);
            command1.Parameters.Add("@ProductCategory", SqlDbType.NVarChar, 250);
            command1.Parameters.Add("@СurrentDiscount", SqlDbType.TinyInt);
            command1.Parameters.Add("@ProductQuantityInStock", SqlDbType.Int);
            command1.Parameters.Add("@ProductDescription", SqlDbType.NVarChar, 250);

            command1.Parameters["@ProductArticleNumber"].Value = dgvNewProduct1[0, nRow].Value.ToString();
            command1.Parameters["@ProductName"].Value = txtProductName.Text;
            command1.Parameters["@ProductUnit"].Value = txtProductUnit.Text;
            command1.Parameters["@ProductCost"].Value = txtProductCost.Text;
            command1.Parameters["@ProductDiscountAmount"].Value = txtProductDiscountAmount.Text;
            command1.Parameters["@ProductManufacturer"].Value = txtProductManufacturer.Text;
            command1.Parameters["@ProductProvider"].Value = txtProductProvider.Text;
            command1.Parameters["@ProductCategory"].Value = txtProductCategory.Text;
            command1.Parameters["@СurrentDiscount"].Value = txtСurrentDiscount.Text;
            command1.Parameters["@ProductQuantityInStock"].Value = txtProductQuantityInStock.Text;
            command1.Parameters["@ProductDescription"].Value = txtProductDescription.Text;

            command1.ExecuteNonQuery();
            MessageBox.Show($"Изменения сохранены");
            classAdo.DataGridBind(newProd, dgvNewProduct1);
        }

        private void newProduct_Load(object sender, EventArgs e)
        {
            classAdo.DataGridBind(newProd, dgvNewProduct);
            classAdo.DataGridBind(newProd, dgvNewProduct1);
            classAdo.DataGridBind(newProd, dgvNewProduct2);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand command1 = classAdo.StProcExec("DelProduct");

            int nRow = dgvNewProduct2.CurrentRow.Index;

            command1.Parameters.Add("@ProductArticleNumber", SqlDbType.NVarChar, 100);
           
            command1.Parameters["@ProductArticleNumber"].Value = dgvNewProduct2[0, nRow].Value.ToString();

            command1.ExecuteNonQuery();
            MessageBox.Show($"Данные удалены");
            classAdo.DataGridBind(newProd, dgvNewProduct2);
        }
    }
}
