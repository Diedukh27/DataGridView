namespace MyDataGrid
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            dgvUsers = new DataGridView();
            colUserId = new DataGridViewTextBoxColumn();
            ColUserPIB = new DataGridViewTextBoxColumn();
            colUserPhone = new DataGridViewTextBoxColumn();
            colUserEmail = new DataGridViewTextBoxColumn();
            btnAdd = new Button();
            txtkilkist = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ButtonFace;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.Coral;
            label1.Location = new Point(265, 30);
            label1.Name = "label1";
            label1.Size = new Size(241, 30);
            label1.TabIndex = 0;
            label1.Text = "Список Користувачів";
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { colUserId, ColUserPIB, colUserPhone, colUserEmail });
            dgvUsers.Location = new Point(12, 100);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.Size = new Size(776, 338);
            dgvUsers.TabIndex = 1;
            // 
            // colUserId
            // 
            colUserId.HeaderText = "Id";
            colUserId.Name = "colUserId";
            colUserId.ReadOnly = true;
            // 
            // ColUserPIB
            // 
            ColUserPIB.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ColUserPIB.HeaderText = "ПІБ";
            ColUserPIB.Name = "ColUserPIB";
            ColUserPIB.ReadOnly = true;
            // 
            // colUserPhone
            // 
            colUserPhone.HeaderText = "Телефон";
            colUserPhone.Name = "colUserPhone";
            colUserPhone.ReadOnly = true;
            // 
            // colUserEmail
            // 
            colUserEmail.HeaderText = "Пошта";
            colUserEmail.Name = "colUserEmail";
            colUserEmail.ReadOnly = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(144, 55);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(115, 39);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Додати";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // txtkilkist
            // 
            txtkilkist.Location = new Point(12, 64);
            txtkilkist.Name = "txtkilkist";
            txtkilkist.Size = new Size(126, 23);
            txtkilkist.TabIndex = 3;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtkilkist);
            Controls.Add(btnAdd);
            Controls.Add(dgvUsers);
            Controls.Add(label1);
            ForeColor = Color.YellowGreen;
            Name = "MainForm";
            Text = "Користувчі";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvUsers;
        private DataGridViewTextBoxColumn colUserId;
        private DataGridViewTextBoxColumn ColUserPIB;
        private DataGridViewTextBoxColumn colUserPhone;
        private DataGridViewTextBoxColumn colUserEmail;
        private Button btnAdd;
        private TextBox txtkilkist;
    }
}
