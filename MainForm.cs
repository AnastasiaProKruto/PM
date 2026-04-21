using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp3.AddEditForms;
using System.Data.SqlClient;

namespace WindowsFormsApp3
{
    public partial class MainForm : Form
    {
        public string connection = @"Data Source=(LocalDB)\MSSQLLocalDB; Initial Catalog=Car1; Integrated Security=true";
        private int selectedCarId = 0;

        public MainForm(int role)
        {
            InitializeComponent();
            comboBox1.Visible = true;
            // 1 админ, 2 менеджер, 3 клиент
            if (role == 3) // клиент
            {
                button1.Visible = false;      //скрыть кнопку добавления
                editButton.Visible = false;   //скрыть кнопку редактирования
                deletebutton.Visible = false; //скрыть кнопку удаления
            }
            else if (role == 2) // менеджер только редактировать и просмотр
            {
                comboBox1.Visible = true;
                button1.Visible = false;     // нельзя добавлять
                editButton.Visible = true;   // можно редактировать
                deletebutton.Visible = false; // нельзя удалять
            }
        }

        public void MainForm_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connection);
            conn.Open();

            string query = "SELECT id, model, description, price, photo FROM car"; // добавлен id
            SqlCommand sql = new SqlCommand(query, conn);
            SqlDataReader reader = sql.ExecuteReader();

            while (reader.Read())
            {
                UserControl1 userControl = new UserControl1();
                userControl.CarId = Convert.ToInt32(reader["id"]); // сохраняем id в карточку
                userControl.Click += UserControl_Click;

                string photoValue = reader["photo"] != DBNull.Value ? reader["photo"].ToString() : string.Empty; // проверка на NULL (почему то работает криво)

                userControl.Card(
                    reader["model"].ToString(),
                    reader["description"].ToString(),
                    Convert.ToDecimal(reader["price"]),
                    photoValue);
                flowLayoutPanel1.Controls.Add(userControl); //добавляем на панель
            }
            reader.Close();
            conn.Close();
        }

        private void UserControl_Click(object sender, EventArgs e)
        {
            UserControl1 clicked = (UserControl1)sender;
            selectedCarId = clicked.CarId; // запоминаем id выбранной машины

            foreach (UserControl1 ctrl in flowLayoutPanel1.Controls)
            {
                ctrl.BackColor = SystemColors.Control;
            }
            clicked.BackColor = Color.LightBlue; //подсветка выбанной карточки товара
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string search = textBox1.Text.Trim(); //текст поиска
            string query = "SELECT id, model, description, price, photo FROM car";

            flowLayoutPanel1.Controls.Clear(); //очищаем панель

            if (!string.IsNullOrEmpty(search))
            {
                query += " WHERE model LIKE '%" + search + "%'"; //фильтр по модели
            }

            SqlConnection conn1 = new SqlConnection(connection);
            conn1.Open();

            SqlCommand sql1 = new SqlCommand(query, conn1);
            SqlDataReader reader1 = sql1.ExecuteReader();

            while (reader1.Read())
            {
                UserControl1 userControl = new UserControl1();
                userControl.CarId = Convert.ToInt32(reader1["id"]);
                userControl.Click += UserControl_Click;

                string photoValue = reader1["photo"] != DBNull.Value ? reader1["photo"].ToString() : string.Empty;

                userControl.Card(
                    reader1["model"].ToString(),
                    reader1["description"].ToString(),
                    Convert.ToDecimal(reader1["price"]),
                    photoValue);
                flowLayoutPanel1.Controls.Add(userControl);
            }

            reader1.Close();
            conn1.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string queryTovar = "SELECT id, model, description, price, photo FROM car";

            if (comboBox1.SelectedIndex == 1)
                queryTovar += " ORDER BY price ASC"; //по возрастанию цены
            else if (comboBox1.SelectedIndex == 2)
                queryTovar += " ORDER BY price DESC"; //по убыванию цены

            flowLayoutPanel1.Controls.Clear();

            SqlConnection conn1 = new SqlConnection(connection);
            conn1.Open();

            SqlCommand sql1 = new SqlCommand(queryTovar, conn1);
            SqlDataReader reader1 = sql1.ExecuteReader();

            while (reader1.Read())
            {
                UserControl1 userControl = new UserControl1();
                userControl.CarId = Convert.ToInt32(reader1["id"]);
                userControl.Click += UserControl_Click;

                string photoValue = reader1["photo"] != DBNull.Value ? reader1["photo"].ToString() : string.Empty;

                userControl.Card(
                    reader1["model"].ToString(),
                    reader1["description"].ToString(),
                    Convert.ToDecimal(reader1["price"]),
                    photoValue);
                flowLayoutPanel1.Controls.Add(userControl);
            }

            reader1.Close();
            conn1.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddEditForms.AddProductForm addForm = new AddEditForms.AddProductForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                flowLayoutPanel1.Controls.Clear(); // очищаем
                MainForm_Load(sender, e);
            }
        }

        private void deletebutton_Click(object sender, EventArgs e)
        {
            if (selectedCarId == 0)
            {
                MessageBox.Show("Выберите машину для удаления");
                return;
            }

            SqlConnection con = new SqlConnection(connection);
            con.Open();
            string query = "DELETE FROM car WHERE id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", selectedCarId);
            cmd.ExecuteNonQuery();
            con.Close();

            flowLayoutPanel1.Controls.Clear(); // очищаем панель перед обновлением
            MainForm_Load(sender, e);
            MessageBox.Show("Удалено");
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            if (selectedCarId == 0)
            {
                MessageBox.Show("Выберите машину для редактирования");
                return;
            }

            EditsProductForm editForm = new EditsProductForm(flowLayoutPanel1, selectedCarId);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                flowLayoutPanel1.Controls.Clear(); // очищаем
                MainForm_Load(sender, e);
            }
        }
    }
}
