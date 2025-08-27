using Session5_PromotionsApp.Database;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Session5_PromotionsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            formBindingSource.Clear();
            productBindingSource.Clear();
            tableBindingSource.Clear();

            panel1.Visible = false;
            minimumOrderValueNumericUpDown.Maximum = decimal.MaxValue;
            discountValueNumericUpDown.Maximum = decimal.MaxValue;
            priorityNumericUpDown.Maximum = decimal.MaxValue;

            productBindingSource.DataSource = Helper.db.Products.ToList();
            tableBindingSource.DataSource = Helper.db.Promotions.AsNoTracking().ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            formBindingSource.Clear();
            formBindingSource.AddNew();
            applicableProductsListBox.ClearSelected();
            panel1.Visible = true;
            startDateDateTimePicker.Value = DateTime.Today;
            endDateDateTimePicker.Value = DateTime.Today;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (formBindingSource.Current is Promotion promotion)
            {
                promotion.Products = applicableProductsListBox.SelectedItems.Cast<Product>().ToList();

                if (string.IsNullOrEmpty(promotion.PromotionName))
                {
                    MessageBox.Show("Promotion name cannot be empty");
                    return;
                }

                if (string.IsNullOrEmpty(promotion.DiscountType))
                {
                    MessageBox.Show("Discount type cannot be empty");
                    return;
                }

                if (promotion.DiscountType == "Percentage" && promotion.DiscountValue >= 100)
                {
                    MessageBox.Show("Dicount cannot be more than or equals 100%");
                    return;
                }

                if (applicableProductsListBox.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Please select product");
                    return;
                }

                if (promotion.StartDate > promotion.EndDate)
                {
                    MessageBox.Show("Start date cannot be after End date");
                    return;
                }


                if (new Form2(promotion).ShowDialog() == DialogResult.OK)
                {
                    Helper.db.Promotions.AddOrUpdate(promotion);
                    Helper.db.SaveChanges();
                    OnLoad(EventArgs.Empty);
                } else
                {
                    button2.PerformClick();
                }
            }
        }

        private void promotionDataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (promotionDataGridView.Rows[e.RowIndex].DataBoundItem is Promotion promotion)
            {
                if (e.ColumnIndex == editColumn.Index)
                {
                    formBindingSource.Clear();

                    var newPromotion = Helper.db.Promotions.AsNoTracking().First(x => x.PromotionId == promotion.PromotionId);
                    formBindingSource.Add(newPromotion);

                    applicableProductsListBox.ClearSelected();
                    foreach (var product in newPromotion.Products)
                    {
                        applicableProductsListBox.SelectedItems.Add(product);
                    }

                    panel1.Visible = true;
                }

                if (e.ColumnIndex == removeColumn.Index)
                {
                    if (MessageBox.Show("Are you sure?", "Delete confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        Helper.db.Promotions.Remove(promotion);
                        Helper.db.SaveChanges();
                        OnLoad(EventArgs.Empty);
                    }
                }
            }
        }
    }
}
