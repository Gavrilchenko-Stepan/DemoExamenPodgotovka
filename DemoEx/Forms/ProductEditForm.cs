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
            LoadCategoriesAndManufacturers();
            if (article != null) LoadProductData();

            // Кнопки только закрывают форму, никаких действий с БД
            btnSave.Click += (s, e) => this.Close();
            btnCancel.Click += (s, e) => this.Close();
            btnLoadPhoto.Click += (s, e) =>
            {
                // Заглушка: показываем сообщение, что загрузка фото не реализована
                MessageBox.Show("Загрузка фото не реализована.", "Информация");
            };
        }

        private void LoadCategoriesAndManufacturers()
        {
            DataTable dtCat = DB.Query("SELECT DISTINCT category FROM products WHERE category IS NOT NULL AND category != ''");
            cmbCategory.Items.Clear();
            foreach (DataRow row in dtCat.Rows) cmbCategory.Items.Add(row["category"].ToString());

            DataTable dtMan = DB.Query("SELECT DISTINCT manufacturer FROM products WHERE manufacturer IS NOT NULL AND manufacturer != ''");
            cmbManufacturer.Items.Clear();
            foreach (DataRow row in dtMan.Rows) cmbManufacturer.Items.Add(row["manufacturer"].ToString());
        }

        private void LoadProductData()
        {
            DataTable dt = DB.Query($"SELECT * FROM products WHERE article = '{_article}'");
            if (dt.Rows.Count == 0) return;
            DataRow row = dt.Rows[0];
            txtArticle.Text = row["article"].ToString();
            txtName.Text = row["name"].ToString();
            txtUnit.Text = row["unit"].ToString();
            nudPrice.Value = Convert.ToDecimal(row["price"]);
            txtSupplier.Text = row["supplier"]?.ToString();
            cmbManufacturer.Text = row["manufacturer"]?.ToString();
            cmbCategory.Text = row["category"]?.ToString();
            nudDiscount.Value = Convert.ToInt32(row["current_discount"]);
            nudStock.Value = Convert.ToInt32(row["stock_quantity"]);
            txtDescription.Text = row["description"]?.ToString();
            string photo = row["photo"]?.ToString();
            if (!string.IsNullOrEmpty(photo))
            {
                string path = Path.Combine(Application.StartupPath, "ProductPhotos", photo);
                if (File.Exists(path)) pbPhoto.Image = Image.FromFile(path);
            }
            txtArticle.ReadOnly = true;
        }

        private void btnLoadPhoto_Click(object sender, EventArgs e)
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
