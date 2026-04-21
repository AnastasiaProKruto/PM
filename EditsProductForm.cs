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
        private FlowLayoutPanel panel;
        private int carId;
        private int savedBrandId;
        private int savedColorId;

        public EditsProductForm(FlowLayoutPanel flowPanel, int id)
        {
            InitializeComponent();
            panel = flowPanel;
            carId = id;
        }

        private void EditsProductForm_Load(object sender, EventArgs e)
        {
            LoadBrands();
            LoadColors();
            LoadCarData();
        }

        private void LoadBrands()
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            string query = "SELECT id, name FROM brand";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            brandComboBox.DataSource = dt;
            brandComboBox.DisplayMember = "name";
            brandComboBox.ValueMember = "id";

            con.Close();
        }

        private void LoadColors()
        {
            SqlConnection con = new SqlConnection(connection);
            con.Open();
            string query = "SELECT id, name FROM color";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reader = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(reader);

            colorComboBox.DataSource = dt;
            colorComboBox.DisplayMember = "name";
            colorComboBox.ValueMember = "id";

            con.Close();
        }

        private void LoadCarData()
        {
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
                savedBrandId = Convert.ToInt32(reader["brandid"]);
                savedColorId = Convert.ToInt32(reader["colorid"]);
            }
            con.Close();

            this.BeginInvoke((MethodInvoker)delegate // устанавливаем значения ПОСЛЕ загрузки списков
            {
                brandComboBox.SelectedValue = savedBrandId;
                colorComboBox.SelectedValue = savedColorId;
            });
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            decimal price;
            if (!decimal.TryParse(pricetextBox.Text, out price))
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

            int rows = cmd.ExecuteNonQuery();
            con.Close();

            if (rows > 0)
            {
                MessageBox.Show("Данные обновлены");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Ошибка при обновлении");
            }
        }
    }
}
