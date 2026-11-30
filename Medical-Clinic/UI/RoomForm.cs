using System;
using System.Linq;
using System.Windows.Forms;
using Medical_Clinic.DAL;

namespace Medical_Clinic
{
    public partial class RoomForm : Form
    {
        private HealthCareClinicDB_group3Entities db;

        public RoomForm()
        {
            InitializeComponent();
            db = new HealthCareClinicDB_group3Entities();
        }

        // =========================
        // FORM LOAD
        // =========================
        private void RoomForm_Load(object sender, EventArgs e)
        {
            cmbRoomType.Items.AddRange(new string[]
            {
                "Exam", "Consult", "Procedure", "Recovery", "Emergency"
            });

            cmbRoomType.SelectedIndex = 0;

            LoadRooms();
        }

        // =========================
        // LOAD GRID
        // =========================
        private void LoadRooms()
        {
            try
            {
                if (db != null) db.Dispose();
                db = new HealthCareClinicDB_group3Entities();

                dgvRooms.DataSource = null;
                dgvRooms.AutoGenerateColumns = true;
                dgvRooms.DataSource = db.Rooms.ToList();
                dgvRooms.ClearSelection();
                
                // Hide ID column if exists
                if (dgvRooms.Columns["RoomId"] != null)
                   dgvRooms.Columns["RoomId"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("LOAD ERROR:\n" + ex.Message);
            }
        }

        // =========================
        // ADD ROOM
        // =========================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                var room = new Room
                {
                    RoomNumber = txtRoomNumber.Text.Trim(),
                    RoomType = cmbRoomType.Text,
                    Floor = int.Parse(txtFloor.Text),
                    IsAvailable = chkAvailable.Checked,
                    Description = txtDescription.Text.Trim()
                };

                db.Rooms.Add(room);
                db.SaveChanges();

                MessageBox.Show("✅ Room added successfully.");

                ClearFields();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("ADD ERROR:\n" + ex.Message);
            }
        }

        // =========================
        // UPDATE ROOM
        // =========================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRoomId.Text))
                {
                    MessageBox.Show("Please select a room.");
                    return;
                }

                int id = int.Parse(txtRoomId.Text);
                var room = db.Rooms.Find(id);

                if (room == null)
                {
                    MessageBox.Show("Room not found.");
                    return;
                }

                room.RoomNumber = txtRoomNumber.Text.Trim();
                room.RoomType = cmbRoomType.Text;
                room.Floor = int.Parse(txtFloor.Text);
                room.IsAvailable = chkAvailable.Checked;
                room.Description = txtDescription.Text.Trim();

                db.SaveChanges();

                MessageBox.Show("✅ Room updated successfully.");

                ClearFields();
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("UPDATE ERROR:\n" + ex.Message);
            }
        }

        // =========================
        // DELETE ROOM
        // =========================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtRoomId.Text))
                {
                    MessageBox.Show("Please select a room.");
                    return;
                }

                int id = int.Parse(txtRoomId.Text);

                var confirm = MessageBox.Show(
                    "Are you sure you want to delete this room?",
                    "CONFIRM DELETE",
                    MessageBoxButtons.YesNo);

                if (confirm == DialogResult.Yes)
                {
                    var room = db.Rooms.Find(id);

                    if (room == null)
                    {
                        MessageBox.Show("Room not found.");
                        return;
                    }

                    db.Rooms.Remove(room);
                    db.SaveChanges();

                    MessageBox.Show("✅ Room deleted successfully.");

                    ClearFields();
                    LoadRooms();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("DELETE ERROR:\n" + ex.Message);
            }
        }

        // =========================
        // GRID SELECTION
        // =========================
        private void dgvRooms_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count > 0)
            {
                txtRoomId.Text = dgvRooms.SelectedRows[0].Cells["RoomId"].Value.ToString();
                txtRoomNumber.Text = dgvRooms.SelectedRows[0].Cells["RoomNumber"].Value.ToString();
                cmbRoomType.Text = dgvRooms.SelectedRows[0].Cells["RoomType"].Value.ToString();
                txtFloor.Text = dgvRooms.SelectedRows[0].Cells["Floor"].Value.ToString();
                chkAvailable.Checked = (bool)dgvRooms.SelectedRows[0].Cells["IsAvailable"].Value;
                txtDescription.Text = dgvRooms.SelectedRows[0].Cells["Description"].Value?.ToString();
            }
        }

        // =========================
        // HELPERS
        // =========================
        private void ClearFields()
        {
            txtRoomId.Clear();
            txtRoomNumber.Clear();
            txtFloor.Clear();
            txtDescription.Clear();
            chkAvailable.Checked = true;
            cmbRoomType.SelectedIndex = 0;
        }

        // =========================
        // CLOSE
        // =========================
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
