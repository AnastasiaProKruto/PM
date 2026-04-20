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
    public partial class EditsProductForm : Form
    {
        public string connection = @"Data Source=(LocalDB)\MSSQLLocalDB; Initial Catalog=Car1; Integrated Security=true";
        private FlowLayoutPanel panel; // ссылка на панель главной формы я в видео подсмотрела
        private int carId; // id редактируемой машины

        public EditsProductForm(FlowLayoutPanel flowPanel, int id)
        {
            InitializeComponent();
            panel = flowPanel; // сохраняем панель
            carId = id; // сохраняем id
        }

        private void EditsProductForm_Load(object sender, EventArgs e)
        {
            // загружаем данные машины по id
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            string query = "SELECT model, price, description, article, brandid, colorid FROM car WHERE id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", carId);
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                modeltextBox.Text = reader["model"].ToString();
                pricetextBox.Text = reader["price"].ToString();
                descriptiontextBox.Text = reader["description"].ToString();
                articletextBox.Text = reader["article"].ToString();
                brandComboBox.SelectedValue = reader["brandid"];
                colorComboBox.SelectedValue = reader["colorid"];
            }
            con.Close();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            decimal price;
            if (!decimal.TryParse(pricetextBox.Text, out price)) //проверка цены
            {
                MessageBox.Show("Введите корректную цену");
                return;
            }

            SqlConnection con = new SqlConnection(connection);
            con.Open();
            string query = @"UPDATE car SET model = @model, price = @price, description = @description, article = @article, brandid = @brandid, colorid = @colorid WHERE id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", carId);
            cmd.Parameters.AddWithValue("@model", modeltextBox.Text);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@description", descriptiontextBox.Text);
            cmd.Parameters.AddWithValue("@article", articletextBox.Text);
            cmd.Parameters.AddWithValue("@brandid", brandComboBox.SelectedValue);
            cmd.Parameters.AddWithValue("@colorid", colorComboBox.SelectedValue);

            cmd.ExecuteNonQuery(); //выполняем обновление
            con.Close();

            MessageBox.Show("Данные обновлены");
            this.DialogResult = DialogResult.OK;  //сообщаем главной форме что было изменение
            this.Close();
        }
    }
}
