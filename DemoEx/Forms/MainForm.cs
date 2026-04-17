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
            bool isAdmin = LoginForm.CurrentUser.IsAdmin;
            bool isManager = LoginForm.CurrentUser.IsManager;
            bool canFilter = isAdmin || isManager;

            btnAdd.Visible = isAdmin;
            btnEdit.Visible = isAdmin;
            btnDelete.Visible = isAdmin;
            txtSearch.Visible = canFilter;
            cmbSortBy.Visible = canFilter;
            cmbFilterSupplier.Visible = canFilter;
            lblSearch.Visible = canFilter;
            lblSort.Visible = canFilter;
            lblFilter.Visible = canFilter;

            lblUser.Text = "Пользователь: " + LoginForm.CurrentUser.FullName + " (" + LoginForm.CurrentUser.Role + ")";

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
            var suppliers = DB.GetSuppliers();
            cmbFilterSupplier.Items.Clear();
            cmbFilterSupplier.Items.Add("Все поставщики");
            foreach (string s in suppliers)
                cmbFilterSupplier.Items.Add(s);
            cmbFilterSupplier.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            string search = txtSearch.Text.Trim();
            string supplier = cmbFilterSupplier.SelectedItem?.ToString();
            string sort = cmbSortBy.SelectedItem?.ToString();
            List<Product> products = DB.GetProducts(search, supplier, sort);
            DisplayProducts(products);
        }

        private void DisplayProducts(List<Product> products)
        {
            flowLayoutPanel.Controls.Clear();
            selectedCard = null;
            foreach (Product p in products)
            {
                ProductCard card = new ProductCard();
                card.SetProduct(p);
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
                MessageBox.Show("Выберите товар (кликните на карточку).");
                return;
            }
            using (ProductEditForm form = new ProductEditForm(selectedCard.GetArticle()))
                form.ShowDialog();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCard == null)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }
            MessageBox.Show("Удаление товара не реализовано (демонстрационный режим).", "Информация");
        }
    }
}
