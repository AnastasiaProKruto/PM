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

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public string connection = @"Data Source=(LocalDB)\MSSQLLocalDB; Initial Catalog=Car1; Integrated Security=true";
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)  // это "что делать если пользователь нажал кнопку войти"
        {
            string login = textBoxLogin.Text;
            string password = textBoxPass.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password)) // проверка пустых полей
            {
                MessageBox.Show("Оба поля дожны быть заполнены!", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Warning); // если пустые поля логина и пароля
                return; //САМОЕ ГЛАВНОЕ РЕТЕРН ТУТ ПРОПИСАТЬ
            }

            SqlConnection conn = new SqlConnection(connection); //открываем соединение 
            conn.Open(); //открываем и теперь можем взаимодействовать с нашей бд ура 0_0

            string query = "SELECT * FROM [User] WHERE login=@login AND password=@password"; // пишем какие данные и откуда берем из бд, пароль и логин

            SqlCommand sqlCommand = new SqlCommand(query, conn); // создаем команду для запроса к бд, то есть указываем запрос куери и соединение склконнекшн
            sqlCommand.Parameters.AddWithValue("@login", login); // создаем параметры с названием параметра и самого значения
            sqlCommand.Parameters.AddWithValue("@password", password); // то же самое

            SqlDataReader reader = sqlCommand.ExecuteReader(); //читаем данные которые пришли в ответ от бдшки. То есть подает запрос а в ответ нам ээ..чтение данных

            if (reader.Read()) //если нашел какие то данные тоо...
            {
                MessageBox.Show("Добро пожаловать", "Авторизация прошла успешно", MessageBoxButtons.OK, MessageBoxIcon.Information); // ура! мы совершили вход!
                int roleId = Convert.ToInt32(reader["roleid"]); // извлекает найденное ну или читает.. с какой стороны посмотреть конечно
                MainForm mainForm = new MainForm(roleId); // если все окейно то открываем главное окошко и ну show отображаем его
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Неправильный пароль или логин", "Ошибка авторизации", MessageBoxButtons.OK, MessageBoxIcon.Warning); //ну или иначе ошибка и мы не зайдем
            }
        }
    }
}
