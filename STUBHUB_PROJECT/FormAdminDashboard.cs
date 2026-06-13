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

namespace STUBHUB_PROJECT
{
    public partial class FormAdminDashboard : Form
    {
        private string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\VibeCheckDatabase.mdf;Integrated Security=True;";
        public FormAdminDashboard()
        {
            InitializeComponent();
        }

        private void FormAdminDashboard_Load(object sender, EventArgs e)
        {

        }
        public void LoadEventsOverview()
        {
            string query = @"
                SELECT 
                    se.SubEventID AS [ID],
                    e.EventName AS [Event Title],
                    v.VenueName AS [Venue Location],
                    se.EventDateTime AS [Date & Time],
                    se.Status AS [Status]
                FROM [dbo].[SubEvents] se
                INNER JOIN [dbo].[Events] e ON se.EventID = e.EventID
                INNER JOIN [dbo].[Venues] v ON se.VenueID = v.VenueID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // Injects the merged tables data straight into your UI grid
                        dgvEventsOverview.DataSource = dt;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database connection failed: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadEventsOverview();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dgvEventsOverview.CurrentRow != null)
            {
                // Grabs the selected ID from your data grid view row
                string selectedSubEventID = dgvEventsOverview.CurrentRow.Cells["ID"].Value.ToString();

                MessageBox.Show($"Opening Edit System for Sub-Event ID: {selectedSubEventID}", "Edit Event");
                // TODO: Open your specific Edit form window here passing 'selectedSubEventID'
            }
            else
            {
                MessageBox.Show("Please select an event row from the dashboard list first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (dgvEventsOverview.CurrentRow != null)
            {
                string selectedSubEventID = dgvEventsOverview.CurrentRow.Cells["ID"].Value.ToString();

                DialogResult confirm = MessageBox.Show($"Are you sure you want to cancel Sub-Event ID {selectedSubEventID}?",
                                                       "Confirm Action", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    CancelEventInDatabase(selectedSubEventID);
                }
            }
            else
            {
                MessageBox.Show("Please select an event row from the dashboard list to cancel.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void CancelEventInDatabase(string subEventId)
        {
            string query = "UPDATE [dbo].[SubEvents] SET [Status] = 'Cancelled' WHERE [SubEventID] = @SubEventID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SubEventID", subEventId);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Event status has been set to Cancelled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh the grid immediately to show the updated status
                    LoadEventsOverview();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating event status: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvEventsOverview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvEventsOverview.Rows[e.RowIndex].Selected = true;
            }
        }
    }
}
