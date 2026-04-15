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
            // Навешиваем клик на всю карточку и её части
            this.Click += (s, e) => OnCardClick();
            panel2.Click += (s, e) => OnCardClick();
            panel1.Click += (s, e) => OnCardClick();
            pbFoto.Click += (s, e) => OnCardClick();
            foreach (Control c in panel2.Controls) c.Click += (s, e) => OnCardClick();
        }

        private void OnCardClick() => CardClicked?.Invoke(this, EventArgs.Empty);

        public string GetArticle() => _article;

        public void SetData(DataRow row)
        {
            _article = row["article"].ToString();
            string name = row["name"].ToString();
            decimal price = Convert.ToDecimal(row["price"]);
            int discount = Convert.ToInt32(row["current_discount"]);
            int stock = Convert.ToInt32(row["stock_quantity"]);
            string photo = row["photo"]?.ToString();
            string category = row["category"]?.ToString();
            string supplier = row["supplier"]?.ToString();
            string manufacturer = row["manufacturer"]?.ToString();
            string unit = row["unit"]?.ToString();
            string description = row["description"]?.ToString();

            lblCategory.Text = category ?? "—";
            lblName.Text = name;
            lblDescription.Text = "Описание: " + (string.IsNullOrEmpty(description) ? "—" : description);
            lblManufacturer.Text = "Производитель: " + (manufacturer ?? "—");
            lblSupplier.Text = "Поставщик: " + (supplier ?? "—");
            lblUnit.Text = "Ед.изм: " + unit;
            lblStock.Text = "Остаток: " + stock + " шт.";
            lblDiscount.Text = discount + "%";

            // Отображение цены
            if (discount > 0)
            {
                decimal final = price * (100 - discount) / 100;
                lblPrice.Text = $"{price:F2} ₽ → {final:F2} ₽";
                lblPrice.Font = new Font(lblPrice.Font, FontStyle.Bold);
            }
            else
            {
                lblPrice.Text = $"{price:F2} ₽";
            }

            // Фон карточки
            if (stock == 0) this.BackColor = Color.LightBlue;
            else if (discount > 15) this.BackColor = Color.FromArgb(46, 139, 87);
            else this.BackColor = Color.White;

            _originalBackColor = this.BackColor;

            // Фото
            if (!string.IsNullOrEmpty(photo))
            {
                string path = Path.Combine(Application.StartupPath, "ProductPhotos", photo);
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
