using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class AddStaff : UserControl
    {
        public AddStaff()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddStaffButton_Click(object sender, EventArgs e)
        {
            String StaffIDText = StaffID.Text;
            String NameText = Name.Text;
            String RoleText = Role.Text;
            String ShiftText = Shift.Text;
            string ConnectString = "Data Source=AZIQ\\SQLEXPRESS;Initial Catalog=Project; Integrated Security=True; Encrypt=false";
            string sqlquery = "INSERT INTO Staff (StaffShiftID, OrderStaffID, Role, Shift) VALUES (@StaffIDText, @NameText,@RoleText , @ShiftText);";
            using (SqlConnection con = new SqlConnection(ConnectString))
            {
                con.Open();

                // Create a command with the SQL query and the connection
                using (SqlCommand cm = new SqlCommand(sqlquery, con))
                {
                    // Add parameters to the command
                    cm.Parameters.AddWithValue("@StaffIDText", StaffIDText);
                    cm.Parameters.AddWithValue("@NameText", NameText);
                    cm.Parameters.AddWithValue("@RoleText", RoleText);
                    cm.Parameters.AddWithValue("@ShiftText", ShiftText);

                    int count = (int)(cm.ExecuteScalar());
                }
            }
        }
    }
}

