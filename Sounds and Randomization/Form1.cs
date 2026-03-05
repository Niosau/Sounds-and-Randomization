using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sounds_and_Randomization
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculatePrice_Click(object sender, EventArgs e)
        {
            string item = txtItem.Text;
            int quantity;
            double price, totalPrice;


            price = Convert.ToDouble(txtPrice.Text);
            quantity = Convert.ToInt32(Quantity.Text);
            totalPrice = price * quantity;
            if (Double.TryParse(txtPrice.Text, out price))
            {
                
            }
            else
            {
                Console.WriteLine("Invalid input for quantity. Please enter a valid number.");
            }
            if (Double.TryParse(Quantity.Text, out price))
            {
                Console.WriteLine("It Worked");
            }
            else
            {
               Console.WriteLine("Invalid input for quantity. Please enter a valid number.");
            }
            lblTotalPrice.Text = "Total Price:" + totalPrice.ToString("0.00");
        }

        private void txtItem_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
