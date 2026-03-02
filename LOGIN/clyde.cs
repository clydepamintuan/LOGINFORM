namespace LOGIN
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
        }

        private void LogIn_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //Get username and password from textboxes, remove extra space
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            // check if username and password are empty
            if (username=="" || password=="")
            {
                MessageBox.Show("please enter username and password");
                return; // stop the login proccess / program
            }
            // create database connection
            DBConnect db = new DBConnect();

            try
            {
                db.Open(); // open the database
                //SQL Querry tp count matching username and password
                string query = "SELECT COUNT(*) FROM users WHERE" +
                    " username=@username AND password=@password";
                // Create the SQL Command and store the variable named cmd
                MySql.Data.MySqlClient.MySqlCommand cmd = 
                    new MySql.Data.MySqlClient.MySqlCommand(query,db.Connection);

                //ADD

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                //Execute acmd and get the result using the variable count
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); // Release commanbd resource
                // if condition 1 record found, successful login
                if (count == 1)
                {
                    // Success Login
                    MessageBox.Show("Login successful");
                    //open dashboard
                    Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex) 
            { 
                //if error
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}
