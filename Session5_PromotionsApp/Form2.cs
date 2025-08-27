using Session5_PromotionsApp.Database;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Session5_PromotionsApp
{
    public partial class Form2 : Form
    {
        private readonly Promotion promotion;
        private int CurrentTabIndex = 0;

        public Form2(Promotion promotion)
        {
            InitializeComponent();
            this.promotion = promotion;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            conflictProductBindingSource.Clear();
            selectedBindingSource.Clear();
            currentBindingSource.Clear();
            conflictsBindingSource.Clear();
            button2.Enabled = false;
            button1.Enabled = true;
            button3.Enabled = true;
            label21.Visible = false;
            label25.Visible = false;
            tabControl1.SelectedIndex = 0;

            currentBindingSource.DataSource = promotion;

            var conflicts = Helper.db.Promotions.AsNoTracking().ToList()
                .Where(x => x.PromotionId != promotion.PromotionId)
                .Where(x => x.Priority == promotion.Priority)
                .Where(x => x.StartDate < promotion.EndDate && x.EndDate > promotion.StartDate)
                .Where(x => x.ConflictedProducts(promotion.Products).Any())
                .ToList();

            if (!conflicts.Any())
            {
                DialogResult = DialogResult.OK;
                Close();
            }

            conflictsBindingSource.DataSource = conflicts;
        }

        private void promotionDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (promotionDataGridView.Rows[e.RowIndex].DataBoundItem is Promotion promotion && currentBindingSource.Current is Promotion current)
                {
                    if (e.ColumnIndex == 0) e.Value = $"Conflict {e.RowIndex + 1}";
                    if (e.ColumnIndex == 2) e.Value = promotion.ConflictedProductsFormatted(current.Products);
                }
            }
            catch
            {

            }
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPageIndex == 1)
            {
                if (promotionDataGridView.SelectedRows.Count == 0)
                {
                    e.Cancel = true;
                }
            }

            if (e.TabPageIndex == 4)
            {
                if (!IsResolved() && CurrentTabIndex < e.TabPageIndex)
                {
                    MessageBox.Show("Please resolve the conflict!");
                    e.Cancel = true;
                }
            }

            if (Math.Abs(e.TabPageIndex - CurrentTabIndex) > 1)
            {
                e.Cancel = true;
            }
        }

        private void tabControl1_Selected(object sender, TabControlEventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;

            CurrentTabIndex = e.TabPageIndex;

            if (CurrentTabIndex == 0)
            {
                button2.Enabled = false;
            }

            if (CurrentTabIndex == 1)
            {
                if (promotionDataGridView.SelectedRows[0].DataBoundItem is Promotion selected && currentBindingSource.Current is Promotion current)
                {
                    selectedBindingSource.Clear();
                    selectedBindingSource.Add(selected);

                    var conflictedProducts = selected.ConflictedProductsFormatted(current.Products);
                    textBox1.Text = textBox5.Text = conflictedProducts;

                    var start = selected.StartDate < current.StartDate ? selected.StartDate : current.StartDate;
                    var end = selected.EndDate > current.EndDate ? selected.EndDate : current.EndDate;

                    label16.Text = start.ToString("d");
                    label17.Text = end.ToString("d");

                    var widthPerDays = panel1.Width / ((end - start).TotalDays + 1);

                    panel2.Left = (int)((current.StartDate - start).TotalDays * widthPerDays);
                    panel3.Left = (int)((selected.StartDate - start).TotalDays * widthPerDays);
                    panel2.Width = (int)(((current.EndDate - current.StartDate).TotalDays + 1) * widthPerDays);
                    panel3.Width = (int)(((selected.EndDate - selected.StartDate).TotalDays + 1) * widthPerDays);
                }
            }

            if (CurrentTabIndex == 2)
            {
                if (currentBindingSource.Current is Promotion current)
                {
                    priorityNumericUpDown1.Value = current.Priority;
                    priorityNumericUpDown2_ValueChanged(this, EventArgs.Empty);

                }
            }

            if (CurrentTabIndex == 3)
            {
                label25.Visible = false;
                if (currentBindingSource.Current is Promotion current && selectedBindingSource.Current is Promotion selected)
                {
                    dateRangeFormattedTextBox1.Text = current.DateRangeFormatted;
                    conflictProductBindingSource.DataSource = current.ConflictedProducts(selected.Products);
                    listBox1.ClearSelected();

                    if (IsResolved())
                    {
                        label25.Visible = true;
                    } else
                    {
                        button1.Enabled = false;
                    }
                }
            }

            if (CurrentTabIndex == 4)
            {
                button3.Enabled = false;
                button1.Enabled = false;
            }
        }

        private bool IsResolved()
        {
            var isResolved = false;

            if (currentBindingSource.Current is Promotion current && selectedBindingSource.Current is Promotion selected)
            {
                if (current.Priority != selected.Priority) isResolved = true;
                else if (listBox1.SelectedItems.Count == conflictProductBindingSource.Count && listBox1.SelectedItems.Count != 0) isResolved = true;
                else if (!(current.StartDate < selected.EndDate && current.EndDate > selected.StartDate)) isResolved = true;
            }

            return isResolved;
        }

        private void priorityNumericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            label21.Visible = priorityNumericUpDown2.Value > priorityNumericUpDown1.Value;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            CurrentTabIndex = 5;
            tabControl1.SelectedIndex = 4;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (currentBindingSource.Current is Promotion current)
            {
                OnLoad(EventArgs.Empty);
            }
        }

        private void currentBindingSource_CurrentItemChanged(object sender, EventArgs e)
        {
            label25.Visible = true;
            button1.Enabled = true;

            if (!IsResolved())
            {
                button1.Enabled = CurrentTabIndex != 3;
                label25.Visible = false;
            } 
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentBindingSource_CurrentItemChanged(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex--;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex++;
        }
    }
}
