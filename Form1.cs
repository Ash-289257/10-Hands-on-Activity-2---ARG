using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using ItemNamespace;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItem : Form
    {
        DiscountedItem item;
        public frmPurchaseDiscountedItem()
        {

            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" ||
                textBox2.Text == "" ||
                textBox3.Text == "" ||
                textBox4.Text == "")
            {
                MessageBox.Show("Please complete the details.");

                return;
            }

            string name;
            double price;
            int quantity;
            double discount;

            name = textBox1.Text;

            price = Convert.ToDouble(textBox3.Text);

            quantity = Convert.ToInt32(textBox4.Text);

            discount = Convert.ToDouble(textBox2.Text);

            item = new DiscountedItem(
                name,
                price,
                quantity,
                discount);

            textBox5.Text =
                item.getTotalPrice().ToString("0.00");
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox6.Text == "")
            {
                MessageBox.Show("Enter payment first.");

                return;
            }

            double payment;

            payment =
                Convert.ToDouble(textBox6.Text);

            item.setPayment(payment);

            textBox7.Text =
                item.getChange().ToString("0.00");
        }

        private void logoutToolStripMenuItem_Click(
    object sender,
    EventArgs e)
        {
            frmLoginAccount frm =
                new frmLoginAccount();

            frm.Show();

            this.Hide();
        }

        private void exitApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
