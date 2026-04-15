using MyLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class MainForm : Form
    {
        private ProductCard selectedCard = null;

        public MainForm()
        {
            InitializeComponent();
            bool isAdmin = LoginForm.UserRole == "Администратор";
            btnAdd.Visible = isAdmin;
            btnEdit.Visible = isAdmin;
            btnDelete.Visible = isAdmin;
            bool canFilter = (LoginForm.UserRole == "Менеджер" || isAdmin);
            txtSearch.Visible = canFilter;
            cmbSortBy.Visible = canFilter;
            cmbFilterSupplier.Visible = canFilter;
            lblSearch.Visible = canFilter;
            lblSort.Visible = canFilter;
            lblFilter.Visible = canFilter;

            lblUser.Text = "Пользователь: " + LoginForm.UserFullName + " (" + LoginForm.UserRole + ")";

            this.Load += MainForm_Load;
            txtSearch.TextChanged += (s, e) => LoadProducts();
            cmbSortBy.SelectedIndexChanged += (s, e) => LoadProducts();
            cmbFilterSupplier.SelectedIndexChanged += (s, e) => LoadProducts();
            btnRefresh.Click += (s, e) => LoadProducts();

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadSuppliersFilter();
            cmbSortBy.SelectedIndex = 0;
            LoadProducts();
        }

        private void LoadSuppliersFilter()
        {
            DataTable dt = DB.Query("SELECT DISTINCT supplier FROM products WHERE supplier IS NOT NULL AND supplier != ''");
            cmbFilterSupplier.Items.Clear();
            cmbFilterSupplier.Items.Add("Все поставщики");
            foreach (DataRow row in dt.Rows)
                cmbFilterSupplier.Items.Add(row["supplier"].ToString());
            cmbFilterSupplier.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            string sql = "SELECT article, name, unit, price, supplier, manufacturer, category, current_discount, stock_quantity, description, photo FROM products WHERE 1=1";

            string search = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
                sql += $" AND (name LIKE '%{search}%' OR description LIKE '%{search}%' OR category LIKE '%{search}%' OR manufacturer LIKE '%{search}%' OR supplier LIKE '%{search}%')";

            if (cmbFilterSupplier.SelectedIndex > 0)
                sql += $" AND supplier = '{cmbFilterSupplier.SelectedItem}'";

            string sort = cmbSortBy.SelectedItem?.ToString();
            if (sort == "Цена ↑") sql += " ORDER BY price";
            else if (sort == "Цена ↓") sql += " ORDER BY price DESC";
            else if (sort == "Остаток ↑") sql += " ORDER BY stock_quantity";
            else if (sort == "Остаток ↓") sql += " ORDER BY stock_quantity DESC";
            else sql += " ORDER BY name";

            DataTable dt = DB.Query(sql);
            DisplayProducts(dt);
        }

        private void DisplayProducts(DataTable dt)
        {
            flowLayoutPanel.Controls.Clear();
            selectedCard = null;
            foreach (DataRow row in dt.Rows)
            {
                ProductCard card = new ProductCard();
                card.SetData(row);
                card.CardClicked += (s, e) =>
                {
                    if (selectedCard != null) selectedCard.SetSelected(false);
                    selectedCard = card;
                    selectedCard.SetSelected(true);
                };
                flowLayoutPanel.Controls.Add(card);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (ProductEditForm form = new ProductEditForm(null))
                form.ShowDialog();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedCard == null)
            {
                MessageBox.Show("Выберите товар (кликните на карточку).", "Информация");
                return;
            }
            using (ProductEditForm form = new ProductEditForm(selectedCard.GetArticle()))
                form.ShowDialog();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCard == null)
            {
                MessageBox.Show("Выберите товар.", "Информация");
                return;
            }
            MessageBox.Show("Удаление товара не реализовано (демонстрационный режим).", "Информация");
        }
    }
}
