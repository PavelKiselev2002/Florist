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
    public partial class ZAK : Form
    {
        public ZAK()
        {
            InitializeComponent();
        }
        ClassAdo classAdo = new ClassAdo();
        string ord = "SELECT * FROM [Order]";
        string PickupPoint = "SELECT * FROM PickupPoint";
        private void ZAK_Load(object sender, EventArgs e)
        {
            classAdo.DataGridBind(ord, dgvOrder);
            classAdo.ComboBoxBind(PickupPoint, cbP2, "PickupPointID", "PickupPointID");
            
        }

        private void button4_Click(object sender, EventArgs e)
        {

            SqlCommand command = classAdo.StProcExec("UpdOrderManager");

            int nRow = dgvOrder.CurrentRow.Index;
            command.Parameters.Add("@OrderDeliveryDate", SqlDbType.Date);
            command.Parameters.Add("@OrderPickupPoint", SqlDbType.NChar, 250);
            command.Parameters.Add("@OrderID", SqlDbType.Int);

            command.Parameters["@OrderDeliveryDate"].Value = dd.Value;
            command.Parameters["@OrderPickupPoint"].Value = cbP2.SelectedValue;
            command.Parameters["@OrderID"].Value = int.Parse(dgvOrder[0, nRow].Value.ToString());

            command.ExecuteNonQuery();
            MessageBox.Show($"Внесены изменения в заказ.");
            classAdo.DataGridBind(ord, dgvOrder);
        }
    }
}
