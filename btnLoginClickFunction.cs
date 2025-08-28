private void loginbtn_Click(object sender, EventArgs e)
{
    string username = txtUsername.Text;
    string password = txtPassword.Text;

    string query = "SELECT * FROM Users WHERE Username = @username AND Password = @password";

    SqlParameter[] parameters = new SqlParameter[2];
    parameters[0] = new SqlParameter("@username", username);
    parameters[1] = new SqlParameter("@password", password);

    DataAccess da = new DataAccess();
    DataTable dt = da.ExecuteQuery(query, parameters);

    if (dt.Rows.Count > 0)
    {
        MessageBox.Show("Login Successful!");
    }
    else
    {
        MessageBox.Show("Invalid Username or Password");
    }
}
