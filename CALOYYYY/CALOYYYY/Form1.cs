namespace CALOYYYY
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btblogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtpassword.Text.Trim();

            if (username == "")
            {
                MessageBox.Show("Please enter a username ");
                return;
            }
            else if (password == "")
            {
                MessageBox.Show("Please enter a password ");
                return;
            }

            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "SELECT COUNT(*) FROM baruelo_ WHERE Username=@username AND Password=@password";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose();

                if (count == 0)
                {
                    MessageBox.Show("Incorrect username or password");
                }
                else
                {
                    MessageBox.Show("Login Succesfully");
                    new Dashboard().Show();
                    this.Dispose();

                }
            }
            catch
            {
                MessageBox.Show("Something Went wrong");

            }
            finally
            {
                db.Close();
            }
        }
    }
}
