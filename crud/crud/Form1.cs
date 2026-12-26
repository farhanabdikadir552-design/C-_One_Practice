using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace crud
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //step2 prapared sql connection
        //String constring = "data source = FARXAN_ABDULAHI ; Initial Catalog = university; integrated security = true";
        SqlConnection cnn = new SqlConnection("data source = FARXAN_ABDULAHI ; Initial Catalog = universitydb; integrated security = true");
        private void btnread_Click(object sender, EventArgs e)
        {
            try
            {
              
                //string query
                string query = "select * from student";
                //load data into sqladapter
                SqlDataAdapter da = new SqlDataAdapter(query,cnn);
                //dataset or data datble to store
                DataSet ds = new DataSet();
                //fill dataset data using fill metod
                da.Fill(ds);
                //display data using (data gridview)
                dataGridView.DataSource = ds.Tables[0];

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btninsert_Click(object sender, EventArgs e)
        {
            try
            {
                //create query --insert
                string query = "insert into student values(@id,@fullname,@age,@mobile) ";
                //connection open
                cnn.Open();
                //sql command
                SqlCommand cmd = new SqlCommand(query, cnn);
                //reading data input to store cmd
                cmd.Parameters.AddWithValue("@id", txtid.Text);
                cmd.Parameters.AddWithValue("@fullname", txtfullname.Text);
                cmd.Parameters.AddWithValue("@age", txtage.Text);
                cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);
                cmd.ExecuteNonQuery();
                //inserting//updating//deleting
                MessageBox.Show("waa laxareyey xogta");
                //close the sqlconnection
                cnn.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {


            try
            {
                
                string query = "UPDATE student SET fullname=@fullname, age=@age, mobile=@mobile WHERE id=@id";
                cnn.Open();
                SqlCommand cmd = new SqlCommand(query, cnn);
                cmd.Parameters.AddWithValue("@id", txtid.Text);
                cmd.Parameters.AddWithValue("@fullname", txtfullname.Text);
                cmd.Parameters.AddWithValue("@age", txtage.Text);
                cmd.Parameters.AddWithValue("@mobile", txtmobile.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Waa la update gareeyay xogta");

                // close connection
                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                {
                    cnn.Close();
                }
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {


            try
            {
              
                string query = "DELETE FROM student WHERE id=@id";
                cnn.Open();

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@id", txtid.Text);

                int result = cmd.ExecuteNonQuery();

                if (result > 0)
                {
                    MessageBox.Show("Waa la tirtiray xogta");
                }
                else
                {
                    MessageBox.Show("ID-ga lama helin");
                }

                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                {
                    cnn.Close();
                }
            }
        }

    }
}


