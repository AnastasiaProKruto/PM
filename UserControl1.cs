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

namespace WindowsFormsApp3
{
    public partial class UserControl1 : UserControl
    {
        public int CarId { get; set; } // id машины

        public UserControl1()
        {
            InitializeComponent();

            // при клике на любой элемент внутри карточки вызываем событие клика самой карточки
            lbProducts.Click += (s, e) => this.OnClick(e); // клик по названию
            lbStructure.Click += (s, e) => this.OnClick(e); // клик по описанию
            lbPrice.Click += (s, e) => this.OnClick(e); // клик по цене
            pbPhoto.Click += (s, e) => this.OnClick(e); // клик по фото
        }

        public void Card(string Model, string Description, decimal Price, string photo)
        {
            lbProducts.Text = Model;
            lbStructure.Text = Description;
            lbPrice.Text = $"{Price.ToString()} руб.";

            try
            {
                string fullPath = Path.Combine(Application.StartupPath, photo); // полный путь к фото который не хочет почему то работать блин класс
                using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read)) // открываем файл
                {
                    pbPhoto.Image = Image.FromStream(fs); // загружаем картинку
                }
            }
            catch
            {
                pbPhoto.Image = null; // если ошибка пустое фото
            }
        }

        private void lbProducts_Click(object sender, EventArgs e)
        {

        }
    }
}