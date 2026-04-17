using MyLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class ProductEditForm : Form
    {
        private string _article;
        private string _newPhotoPath = null;

        public ProductEditForm(string article)
        {
            InitializeComponent();
            _article = article;
            this.Text = (article == null) ? "Добавление товара" : "Редактирование товара";
            this.Load += ProductEditForm_Load;      // ← подписка на событие Load
            btnSave.Click += (s, e) => this.Close();
            btnCancel.Click += (s, e) => this.Close();
            btnLoadPhoto.Click += BtnLoadPhoto_Click;
        }

        private void ProductEditForm_Load(object sender, EventArgs e)
        {
            LoadCategoriesAndManufacturers();
            if (_article != null) LoadProductData();
        }

        private void LoadCategoriesAndManufacturers()
        {
            cmbCategory.Items.Clear();
            foreach (string cat in DB.GetCategories())
                cmbCategory.Items.Add(cat);

            cmbManufacturer.Items.Clear();
            foreach (string man in DB.GetManufacturers())
                cmbManufacturer.Items.Add(man);
        }

        private void LoadProductData()
        {
            Product product = DB.GetProductByArticle(_article);
            if (product == null) return;
            txtArticle.Text = product.Article;
            txtName.Text = product.Name;
            txtUnit.Text = product.Unit;
            nudPrice.Value = product.Price;
            txtSupplier.Text = product.Supplier;
            cmbManufacturer.Text = product.Manufacturer;
            cmbCategory.Text = product.Category;
            nudDiscount.Value = product.CurrentDiscount;
            nudStock.Value = product.StockQuantity;
            txtDescription.Text = product.Description;
            if (!string.IsNullOrEmpty(product.Photo))
            {
                string path = Path.Combine(Application.StartupPath, "ProductPhotos", product.Photo);
                if (File.Exists(path)) pbPhoto.Image = Image.FromFile(path);
            }
            txtArticle.ReadOnly = true;
        }

        private void BtnLoadPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _newPhotoPath = ofd.FileName;
                    pbPhoto.Image = Image.FromFile(_newPhotoPath);
                }
            }
        }
    }
}
