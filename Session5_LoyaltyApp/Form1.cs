using Session5_LoyaltyApp.Database;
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

namespace Session5_LoyaltyApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pointsNumericUpDown.Maximum = decimal.MaxValue;
            button4.Enabled = false;
            panel1.Visible = false;
            panel2.Visible = false;
            customerBindingSource.Clear();
            var search = textBox1.Text.ToLower();

            var customers = Helper.db.Customers.AsNoTracking().ToList()
                .Where(x => $"{x.FirstName} {x.LastName}".ToLower().Contains(search) || x.Email.ToLower().Contains(search) || x.CustomerId.ToString().Contains(search))
                .ToList();
            customerBindingSource.DataSource = new SortableBindingList(customers, pageBindingSource);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            OnLoad(EventArgs.Empty);
        }

        private void customerDataGridView_SelectionChanged(object sender, EventArgs e)
        {
            panel1.Visible = customerDataGridView.Rows.Count > 0;

            if (customerDataGridView.Rows.Count > 0 && customerBindingSource.Current is Customer customer)
            {
                selectedBindingSource.Clear();
                selectedBindingSource.Add(Helper.db.Customers.AsNoTracking().First(x => x.CustomerId == customer.CustomerId));
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel2.Visible = true;
        }

        private void selectedBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (selectedBindingSource.Current is Customer customer)
            {
                orderBindingSource.Clear();
                orderBindingSource.DataSource = customer.Orders.ToList();

                var totalPoints = customer.Orders.Sum(x => x.BonusPoints + x.PointEarned);
                label4.Text = $"Total Points: {totalPoints}";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (selectedBindingSource.Current is Customer customer)
            {
                customer.Points = customer.Orders.Sum(x => x.BonusPoints + x.PointEarned);
                button1.PerformClick();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            button4.Enabled = false;
            panel1.Visible = false;
            orderBindingSource.Clear();
            selectedBindingSource.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedBindingSource.Current is Customer customer)
            {
                Helper.db.Customers.AddOrUpdate(customer);
                Helper.db.LoyaltyPrograms.AddOrUpdate(customer.LoyaltyProgram);
                Helper.db.SaveChanges();
                MessageBox.Show("Data saved");
                OnLoad(EventArgs.Empty);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (selectedBindingSource.Current is Customer customer)
            {
                var dialog = new Form2(customer.MembershipStatus != "Gold");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    if (dialog.Result == 1)
                    {
                        if (customer.MembershipStatus == "Basic") customer.MembershipStatus = "Silver";
                        else customer.MembershipStatus = "Gold";
                        customer.LoyaltyProgram.MembershipTier = customer.MembershipStatus;

                        customer.Points -= 1000;
                        button1.PerformClick();
                    }

                    if (dialog.Result == 2 || dialog.Result == 3)
                    {
                        var amount = dialog.Result == 2 ? 10 : 5;
                        var type = dialog.Result == 2 ? "FixedAmount" : "Percentage";
                        var products = Helper.db.Products.Select(x => x.ProductId).ToList();
                        Helper.db.Promotions.Add(new Promotion
                        {
                            ApplicableProducts = string.Join(",", products),
                            DiscountType = type,
                            DiscountValue = amount,
                            StartDate = DateTime.Today,
                            EndDate = DateTime.Today.AddDays(30),
                            MinimumOrderValue = 0,
                            Priority = 99,
                            PromotionName = "Special Voucher",
                        });

                        customer.Points -= 1000;
                        button1.PerformClick();
                    }
                }
            }
        }

        private void selectedBindingSource_CurrentItemChanged(object sender, EventArgs e)
        {
            button4.Enabled = false;
            if (selectedBindingSource.Current is Customer customer)
            {
                if (customer.Points >= 1000)
                {
                    button4.Enabled = true;
                }
            }
        }
    }

    public class SortableBindingList : BindingList<Customer>
    {
        private List<Customer> customers;
        private readonly BindingSource pageBindingSource;
        private PropertyDescriptor prop;
        private ListSortDirection direction;

        public SortableBindingList(List<Customer> customers, BindingSource pageBindingSource)
        {
            this.customers = customers;
            this.pageBindingSource = pageBindingSource;

            pageBindingSource.Clear();
            pageBindingSource.DataSource = Enumerable.Range(0, (int)Math.Ceiling(customers.Count / 10f));
            pageBindingSource.MoveFirst();
            pageBindingSource.PositionChanged += PageBindingSource_PositionChanged;

            ShowData();

        }

        private void ShowData()
        {
            if (pageBindingSource.Position is int page)
            {
                Clear();
                foreach (var customer in customers.Skip(page * 10).Take(10)) Add(customer);
            }
        }

        private void PageBindingSource_PositionChanged(object sender, EventArgs e)
        {
            ShowData();
        }

        protected override bool SupportsSortingCore => true;
        protected override PropertyDescriptor SortPropertyCore => prop;
        protected override ListSortDirection SortDirectionCore => direction;


        protected override void ApplySortCore(PropertyDescriptor prop, ListSortDirection direction)
        {
            this.prop = prop;
            this.direction = direction;

            var propName = prop.Name;
            if (propName == "TotalSpendingFormatted") propName = "TotalSpending";

            if (direction is ListSortDirection.Ascending)
            {
                customers = customers.OrderBy(x => typeof(Customer).GetProperty(propName).GetValue(x)).ToList();
            } else
            {
                customers = customers.OrderByDescending(x => typeof(Customer).GetProperty(propName).GetValue(x)).ToList();
            }

            ShowData();
        }
    }
}
 