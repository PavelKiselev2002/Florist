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
    public partial class Order : Form
    {
        public Order()
        {
            InitializeComponent();
        }

        String sqlProduct = "select [Order].OrderID AS Номер,OrderDate AS [Дата заказа],CodeReceived AS Код, Product.ProductArticleNumber AS Артикул,Product.ProductName AS Название," +
            "Product.ProductManufacturer AS Производитель,Product.ProductCost AS Цена, Product.ProductQuantityInStock AS[Кол - во на складе],Product.ProductDiscountAmount AS Скидка, OrderProduct.OrderQuantity AS[Кол - во]," +
            "Product.ProductPhoto AS Фото from Product,OrderProduct,[Order] " +
            "WHERE OrderProduct.ProductArticleNumber=Product.ProductArticleNumber AND OrderProduct.OrderID=[Order].OrderID";
        
        string PickupPoint = "SELECT * from PickupPoint";
        
        ClassAdo classAdo = new ClassAdo();
        int OrderID = 0;
        private void Order_Load(object sender, EventArgs e)
        {
            classAdo.ComboBoxBind(PickupPoint, cbPickupPoint, "Address", "PickupPointID");
            OrderID = int.Parse(lblNOrder.Text);
            sqlProduct += " AND OrderProduct.OrderID=" + OrderID;
            classAdo.DataGridBind(sqlProduct, dgvProduct);

            //рассчет даты доставки
            int day = 3;
            int k = 0;
            for (int i = 0; i < dgvProduct.RowCount - 1; i++)
            {
                k = int.Parse(dgvProduct[7, i].Value.ToString());
                if (k < 3)
                {
                    day = 6;
                }
            }
            DateTime deliveryDate = DateTime.Now.AddDays(day);
            txtDataDelivery.Text = deliveryDate.ToShortDateString();

            //рассчет суммы
            dgvProduct[5, dgvProduct.RowCount - 1].Value = "Итого";
            double sum1 = 0, sum2 = 0;
            for (int i = 0; i < dgvProduct.RowCount - 1; i++)
            {
                sum1 += double.Parse(dgvProduct[6, i].Value.ToString());
                sum2 += double.Parse(dgvProduct[8, i].Value.ToString());
            }
            dgvProduct[6, dgvProduct.RowCount - 1].Value = sum1;
            dgvProduct[8, dgvProduct.RowCount - 1].Value = sum2;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlCommand command = classAdo.StProcExec("OrderS");
            
            command.Parameters.Add("@OrderDeliveryDate", SqlDbType.Date);
            command.Parameters.Add("@PickupPointID", SqlDbType.Int);
            command.Parameters.Add("@OrderID", SqlDbType.Int);

            command.Parameters["@OrderDeliveryDate"].Value = txtDataDelivery.Text;
            command.Parameters["@PickupPointID"].Value = cbPickupPoint.SelectedValue;
            command.Parameters["@OrderID"].Value=lblNOrder.Text;

            command.ExecuteNonQuery();
            MessageBox.Show($"Заказ сохранен.");

        }

        private void dgvProduct_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 9)
            {
                int k = int.Parse(dgvProduct.CurrentCell.Value.ToString());
                if (k == 0)
                {
                    if (MessageBox.Show("Вы действительно хотите удалить выбранный товар?", "Внимание:",
                            MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        SqlCommand sqlCommand = classAdo.StProcExec("DelOrderProduct");
                        sqlCommand.Parameters.Add("@OrderId", SqlDbType.Int);
                        sqlCommand.Parameters.Add("@ProductArticleNumber", SqlDbType.NChar, 100);

                        sqlCommand.Parameters["@OrderId"].Value = OrderID;
                        sqlCommand.Parameters["@ProductArticleNumber"].Value = dgvProduct[3, dgvProduct.CurrentRow.Index].Value;
                        sqlCommand.ExecuteNonQuery();

                        classAdo.DataGridBind(sqlProduct, dgvProduct);
                        //рассчет суммы
                        dgvProduct[5, dgvProduct.RowCount - 1].Value = "Итого";
                        double sum1 = 0, sum2 = 0;
                        for (int i = 0; i < dgvProduct.RowCount - 1; i++)
                        {
                            sum1 += double.Parse(dgvProduct[6, i].Value.ToString());
                            sum2 += double.Parse(dgvProduct[8, i].Value.ToString());
                        }
                        dgvProduct[6, dgvProduct.RowCount - 1].Value = sum1;
                        dgvProduct[8, dgvProduct.RowCount - 1].Value = sum2;
                    }
                }
            }
        }
    }
}
