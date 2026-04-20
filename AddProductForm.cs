using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp3.AddEditForms
{
    public partial class AddProductForm : Form
    {
        public string connection = @"Data Source=(LocalDB)\MSSQLLocalDB; Initial Catalog=Car1; Integrated Security=true";

        public AddProductForm()
        {
            InitializeComponent();
        }

        private void AddProductForm_Load(object sender, EventArgs e)
        {
            LoadBrands();
            LoadColors();
        }

        private void LoadBrands()
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            string query = "SELECT id, name FROM brand"; //получаем все бренды
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader(); 

            DataTable dt = new DataTable();
            dt.Load(reader);

            brandComboBox.DataSource = dt;
            brandComboBox.DisplayMember = "name"; // показываем название
            brandComboBox.ValueMember = "id"; // сохраняем id

            con.Close();
        }

        private void LoadColors()
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            string query = "SELECT id, name FROM color"; //получаем все цвета
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            colorComboBox.DataSource = dt;
            colorComboBox.DisplayMember = "name";
            colorComboBox.ValueMember = "id";

            con.Close();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            string model = modeltextBox.Text;
            string article = articletextBox.Text;
            string description = descriptiontextBox.Text;

            decimal price;
            if (!decimal.TryParse(pricetextBox.Text, out price)) //проверка цены!! по другому не хочет
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            int brandid = Convert.ToInt32(brandComboBox.SelectedValue);
            int colorid = Convert.ToInt32(colorComboBox.SelectedValue);

            int newId = 1;
            SqlConnection conCheck = new SqlConnection(connection);
            conCheck.Open();
            SqlCommand cmdCheck = new SqlCommand("SELECT ISNULL(MAX(id), 0) + 1 FROM car", conCheck);
            newId = (int)cmdCheck.ExecuteScalar();
            conCheck.Close();

            SqlConnection con = new SqlConnection(connection); // с этого момента добавляем машину в базу
            con.Open();
            string query = @"INSERT INTO car (id, article, brandid, model, description, price, colorid) VALUES (@id, @article, @brandid, @model, @description, @price, @colorid)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", newId);
            cmd.Parameters.AddWithValue("@article", article);
            cmd.Parameters.AddWithValue("@brandid", brandid);
            cmd.Parameters.AddWithValue("@model", model);
            cmd.Parameters.AddWithValue("@description", description);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@colorid", colorid);

            int rowsAffected = cmd.ExecuteNonQuery(); //выполняем вставку
            con.Close();

            if (rowsAffected > 0)
            {
                MessageBox.Show("Товар добавлен");
                this.DialogResult = DialogResult.OK; // успех!! ураа
            }
            else
            {
                MessageBox.Show("Ошибка при добавлении");
            }

            this.Close();
        }

        private void priceTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar)) //только цифры!
            {
                e.Handled = true; //если введена не цифра то событие keypress отменяется
            }
        }
    }
}