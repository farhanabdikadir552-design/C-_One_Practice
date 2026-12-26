
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace bank_account
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            
        }
        SqlConnection cnn = new SqlConnection("data source = FARXAN_ABDULAHI; Initial Catalog = Bankaccount; integrated security = true");
      
        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtname.Text == "" || txtdeposit.Text == "")
                {
                    MessageBox.Show("Please fill all required fields!");
                    return;
                }

                decimal deposit;

                if (!decimal.TryParse(txtdeposit.Text, out deposit) || deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than zero!");
                    return;
                }

                string query;

                if (txtdatecreated.Text.Trim() == "")
                {
                    query = @"INSERT INTO Accounts
            (FullName, Deposit, DateOfCreateAccount)
            VALUES (@name, @deposit, GETDATE())";
                }
                else
                {
                    
                    query = @"INSERT INTO Accounts
            (FullName, Deposit, DateOfCreateAccount)
            VALUES (@name, @deposit, @date)";
                }

                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@name", txtname.Text);
                cmd.Parameters.AddWithValue("@deposit", deposit);

                if (txtdatecreated.Text.Trim() != "")
                {
                    cmd.Parameters.AddWithValue("@date", txtdatecreated.Text);
                }

                cmd.ExecuteNonQuery();

                MessageBox.Show("Account Saved Successfully!");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            cnn.Close();
            

        }


        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id;
                decimal deposit;

                if (!int.TryParse(txtaccountid.Text, out id))
                {
                    MessageBox.Show("Select Account ID!");
                    return;
                }

                if (txtname.Text.Trim() == "" ||
                    !decimal.TryParse(txtdeposit.Text, out deposit) ||
                    deposit <= 0)
                {
                    MessageBox.Show("Enter valid Name and Deposit!");
                    return;
                }

                string query;

                if (txtdatecreated.Text.Trim() == "")
                {
                    query = @"UPDATE Accounts
            SET FullName=@name,
                Deposit=@deposit,
                DateOfCreateAccount=GETDATE()
            WHERE AccountID=@id";
                }
                else
                {
                    query = @"UPDATE Accounts
            SET FullName=@name,
                Deposit=@deposit,
                DateOfCreateAccount=@date
            WHERE AccountID=@id";
                }

                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", txtname.Text);
                cmd.Parameters.AddWithValue("@deposit", deposit);

                if (txtdatecreated.Text.Trim() != "")
                {
                    cmd.Parameters.AddWithValue("@date", txtdatecreated.Text);
                }

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                    MessageBox.Show("Account Updated Successfully!");
                else
                    MessageBox.Show("Account Not Found!");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            cnn.Close();
            
        }


        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!int.TryParse(txtaccountid.Text, out id))
                {
                    MessageBox.Show("Please select a valid Account ID!");
                    return;
                }

                string query = "DELETE FROM Accounts WHERE AccountID=@id";

                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@id", id);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                    MessageBox.Show("Account Deleted Successfully!");
                else
                    MessageBox.Show("Account ID Not Found!");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
             cnn.Close();
            
        }


        private void btnclear_Click(object sender, EventArgs e)
        {
            txtaccountid.Clear();
            txtname.Clear();
            txtdeposit.Clear();
            txtdatecreated.Clear();
        }


        private void btntotalcount_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Accounts";

                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                int total = Convert.ToInt32(cmd.ExecuteScalar());

                lbltotal.Text = total.ToString();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            cnn.Close();
            

        }




        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
            
        }

        

        private void btnread_Click_1(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT * FROM Accounts";

                SqlDataAdapter da = new SqlDataAdapter(query, cnn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}

