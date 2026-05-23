using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserAccountNamespace;


namespace CashierApplication
{
    public partial class frmLoginAccount : Form
    {
        Cashier cashier;
        public frmLoginAccount()
        {
            InitializeComponent();
            cashier = new Cashier(
                "Ash Guanio",
                "Finance",
                "Cashier01",
                "123456");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username;
            string password;

            username = textBox1.Text;
            password = textBox2.Text;

            if (cashier.validateLogin(username, password))
            {
                MessageBox.Show(
                    "Welcome " +
                    cashier.getFullName() +
                    " of " +
                    cashier.getDepartment());

                frmPurchaseDiscountedItem frm =
                    new frmPurchaseDiscountedItem();

                frm.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }
        }
}
