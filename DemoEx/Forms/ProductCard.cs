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
    public partial class ProductCard : UserControl
    {
        private Color _originalBackColor;
        public event EventHandler CardClicked;
        private string _article;

        public ProductCard()
        {
            InitializeComponent();
            this.Click += (s, e) => OnCardClick();
            panel2.Click += (s, e) => OnCardClick();
            panel1.Click += (s, e) => OnCardClick();
            pbFoto.Click += (s, e) => OnCardClick();
            foreach (Control c in panel2.Controls) c.Click += (s, e) => OnCardClick();
        }

        private void OnCardClick() => CardClicked?.Invoke(this, EventArgs.Empty);

        public string GetArticle() => _article;

        public void SetProduct(Product product)
        {
            _article = product.Article;
            lblCategory.Text = product.Category ?? "—";
            lblName.Text = product.Name;
            lblDescription.Text = "Описание: " + (string.IsNullOrEmpty(product.Description) ? "—" : product.Description);
            lblManufacturer.Text = "Производитель: " + (product.Manufacturer ?? "—");
            lblSupplier.Text = "Поставщик: " + (product.Supplier ?? "—");
            lblUnit.Text = "Ед.изм: " + product.Unit;
            lblStock.Text = "Остаток: " + product.StockQuantity + " шт.";
            lblDiscount.Text = product.CurrentDiscount + "%";

            if (product.CurrentDiscount > 0)
            {
                decimal final = product.Price * (100 - product.CurrentDiscount) / 100;
                lblPrice.Text = $"{product.Price:F2} ₽ → {final:F2} ₽";
                lblPrice.Font = new Font(lblPrice.Font, FontStyle.Bold);
            }
            else
            {
                lblPrice.Text = $"{product.Price:F2} ₽";
            }

            if (product.StockQuantity == 0) this.BackColor = Color.LightBlue;
            else if (product.CurrentDiscount > 15) this.BackColor = Color.FromArgb(46, 139, 87);
            else this.BackColor = Color.White;

            _originalBackColor = this.BackColor;

            if (!string.IsNullOrEmpty(product.Photo))
            {
                string path = Path.Combine(Application.StartupPath, "ProductPhotos", product.Photo);
                if (File.Exists(path)) pbFoto.Image = Image.FromFile(path);
                else SetDefaultImage();
            }
            else SetDefaultImage();
        }

        private void SetDefaultImage()
        {
            string def = Path.Combine(Application.StartupPath, "ProductPhotos", "picture.png");
            if (File.Exists(def)) pbFoto.Image = Image.FromFile(def);
            else pbFoto.Image = null;
        }

        public void SetSelected(bool selected)
        {
            this.BackColor = selected ? Color.LightYellow : _originalBackColor;
        }
    }
}
