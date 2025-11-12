namespace ABMPersonas
{
    partial class FormAgregar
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
            btnAgregar = new Button();
            txtbNombre = new TextBox();
            txtbApellido = new TextBox();
            lblNombre = new Label();
            label1 = new Label();
            cboSector = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            cboPuesto = new ComboBox();
            SuspendLayout();
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(207, 256);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(124, 35);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // txtbNombre
            // 
            txtbNombre.Location = new Point(231, 53);
            txtbNombre.Name = "txtbNombre";
            txtbNombre.Size = new Size(167, 23);
            txtbNombre.TabIndex = 1;
            // 
            // txtbApellido
            // 
            txtbApellido.Location = new Point(231, 89);
            txtbApellido.Name = "txtbApellido";
            txtbApellido.Size = new Size(167, 23);
            txtbApellido.TabIndex = 2;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(125, 56);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(125, 92);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 4;
            label1.Text = "Apellido";
            // 
            // cboSector
            // 
            cboSector.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSector.FormattingEnabled = true;
            cboSector.Location = new Point(231, 129);
            cboSector.Name = "cboSector";
            cboSector.Size = new Size(167, 23);
            cboSector.TabIndex = 5;
            cboSector.SelectedIndexChanged += cboSector_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(125, 132);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 6;
            label2.Text = "Sector";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(125, 169);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 7;
            label3.Text = "Puesto";
            // 
            // cboPuesto
            // 
            cboPuesto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPuesto.FormattingEnabled = true;
            cboPuesto.Location = new Point(231, 166);
            cboPuesto.Name = "cboPuesto";
            cboPuesto.Size = new Size(167, 23);
            cboPuesto.TabIndex = 8;
            // 
            // FormAgregar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(577, 320);
            Controls.Add(cboPuesto);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cboSector);
            Controls.Add(label1);
            Controls.Add(lblNombre);
            Controls.Add(txtbApellido);
            Controls.Add(txtbNombre);
            Controls.Add(btnAgregar);
            Name = "FormAgregar";
            Text = "Agregar";
            Load += FormAgregar_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAgregar;
        private TextBox txtbNombre;
        private TextBox txtbApellido;
        private Label lblNombre;
        private Label label1;
        private ComboBox cboSector;
        private Label label2;
        private Label label3;
        private ComboBox cboPuesto;
    }
}