namespace PatientAidApp
{
    partial class MedicinesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.addMedicineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editMedicineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteMedicineToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.medicinesDataGridView = new System.Windows.Forms.DataGridView();
            this.menuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.medicinesDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addMedicineToolStripMenuItem,
            this.editMedicineToolStripMenuItem,
            this.deleteMedicineToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(784, 34);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // addMedicineToolStripMenuItem
            // 
            this.addMedicineToolStripMenuItem.Font = new System.Drawing.Font("Old English Text MT", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addMedicineToolStripMenuItem.Name = "addMedicineToolStripMenuItem";
            this.addMedicineToolStripMenuItem.Size = new System.Drawing.Size(140, 30);
            this.addMedicineToolStripMenuItem.Text = "Add medicine";
            this.addMedicineToolStripMenuItem.Click += new System.EventHandler(this.AddMedicineToolStripMenuItem_Click);
            // 
            // editMedicineToolStripMenuItem
            // 
            this.editMedicineToolStripMenuItem.Font = new System.Drawing.Font("Old English Text MT", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editMedicineToolStripMenuItem.Name = "editMedicineToolStripMenuItem";
            this.editMedicineToolStripMenuItem.Size = new System.Drawing.Size(142, 30);
            this.editMedicineToolStripMenuItem.Text = "Edit medicine";
            this.editMedicineToolStripMenuItem.Click += new System.EventHandler(this.EditMedicineToolStripMenuItem_Click);
            // 
            // deleteMedicineToolStripMenuItem
            // 
            this.deleteMedicineToolStripMenuItem.Font = new System.Drawing.Font("Old English Text MT", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteMedicineToolStripMenuItem.Name = "deleteMedicineToolStripMenuItem";
            this.deleteMedicineToolStripMenuItem.Size = new System.Drawing.Size(161, 30);
            this.deleteMedicineToolStripMenuItem.Text = "Delete medicine";
            this.deleteMedicineToolStripMenuItem.Click += new System.EventHandler(this.DeleteMedicineToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Old English Text MT", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(247, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(305, 34);
            this.label1.TabIndex = 1;
            this.label1.Text = "The patient\'s medicines";
            // 
            // medicinesDataGridView
            // 
            this.medicinesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.medicinesDataGridView.BackgroundColor = System.Drawing.Color.Aquamarine;
            this.medicinesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.medicinesDataGridView.Location = new System.Drawing.Point(12, 87);
            this.medicinesDataGridView.Name = "medicinesDataGridView";
            this.medicinesDataGridView.Size = new System.Drawing.Size(760, 362);
            this.medicinesDataGridView.TabIndex = 2;
            // 
            // MedicinesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.medicinesDataGridView);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MedicinesForm";
            this.Text = "Patient aid app";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MedicinesForm_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MedicinesForm_FormClosed);
            this.Load += new System.EventHandler(this.MedicinesForm_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.medicinesDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem addMedicineToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editMedicineToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteMedicineToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView medicinesDataGridView;
    }
}