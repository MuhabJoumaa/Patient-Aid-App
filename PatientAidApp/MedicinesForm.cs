using System;
using System.Windows.Forms;

namespace PatientAidApp
{
    public partial class MedicinesForm : Form
    {
        private readonly DatabaseManager databaseManager;
        private readonly string patientUsername;
        public MedicinesForm(DatabaseManager databaseManager, string patientUsername)
        {
            InitializeComponent();
            this.databaseManager = databaseManager;
            this.patientUsername = patientUsername;
        }

        public void FillTheMedicinesDataGridView()
        {
            var dataTable = this.databaseManager.DisplayMedicines(this.patientUsername);
            if (dataTable.Rows.Count == 0)
            {
                dataTable.Rows.Add(0, "No medications have been added yet for this patient.", 0, new TimeSpan());
            }
            this.medicinesDataGridView.DataSource = dataTable;
        }

        private void MedicinesForm_Load(object sender, EventArgs e)
        {
            this.FillTheMedicinesDataGridView();
        }

        private bool IsMedicineSelected()
        {
            return this.medicinesDataGridView.SelectedRows.Count > 0;
        }

        private void AddMedicineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var addMedicineForm = new AddMedicineForm(this.databaseManager, this.patientUsername, this);
            addMedicineForm.Show();
        }

        private void EditMedicineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.IsMedicineSelected())
            {
                var selectedMedicine = this.medicinesDataGridView.SelectedRows[0];
                int medicineID = (int)selectedMedicine.Cells[0].Value;
                string medicineName = selectedMedicine.Cells[1].Value.ToString();
                int quantity = (int)selectedMedicine.Cells[2].Value;
                var timeToTake = (TimeSpan)selectedMedicine.Cells[3].Value;
                var editMedicineForm = new EditMedicineForm(this.databaseManager, this.patientUsername, this, medicineID, medicineName, quantity, timeToTake);
                editMedicineForm.Show();
            }
            else
            {
                MessageBox.Show("No medicine has been selected for editing.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void DeleteMedicineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (this.IsMedicineSelected())
            {
                var selectedMedicine = this.medicinesDataGridView.SelectedRows[0];
                int medicineID = (int)selectedMedicine.Cells[0].Value;
                bool result = this.databaseManager.DeleteMedicine(medicineID);
                if (result)
                {
                    MessageBox.Show("The medicine has been deleted successfully.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.FillTheMedicinesDataGridView();
                }
            }
            else
            {
                MessageBox.Show("No medicine has been selected for deletion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void MedicinesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.databaseManager.CloseConnection();
        }

        private void MedicinesForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
