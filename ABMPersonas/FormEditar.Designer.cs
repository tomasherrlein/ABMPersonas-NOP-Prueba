namespace ABMPersonas
{
    partial class FormEditar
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
            cboPuesto = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            cboSector = new ComboBox();
            label1 = new Label();
            lblNombre = new Label();
            txtbApellido = new TextBox();
            txtbNombre = new TextBox();
            btnEditar = new Button();
            SuspendLayout();
            // 
            // cboPuesto
            // 
            cboPuesto.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPuesto.FormattingEnabled = true;
            cboPuesto.Location = new Point(259, 205);
            cboPuesto.Name = "cboPuesto";
            cboPuesto.Size = new Size(167, 23);
            cboPuesto.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(153, 208);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 16;
            label3.Text = "Puesto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(153, 171);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 15;
            label2.Text = "Sector";
            // 
            // cboSector
            // 
            cboSector.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSector.FormattingEnabled = true;
            cboSector.Location = new Point(259, 168);
            cboSector.Name = "cboSector";
            cboSector.Size = new Size(167, 23);
            cboSector.TabIndex = 14;
            cboSector.SelectedIndexChanged += cboSector_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(153, 131);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 13;
            label1.Text = "Apellido";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(153, 95);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 12;
            lblNombre.Text = "Nombre";
            // 
            // txtbApellido
            // 
            txtbApellido.Location = new Point(259, 128);
            txtbApellido.Name = "txtbApellido";
            txtbApellido.Size = new Size(167, 23);
            txtbApellido.TabIndex = 11;
            // 
            // txtbNombre
            // 
            txtbNombre.Location = new Point(259, 92);
            txtbNombre.Name = "txtbNombre";
            txtbNombre.Size = new Size(167, 23);
            txtbNombre.TabIndex = 10;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(235, 295);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(124, 35);
            btnEditar.TabIndex = 9;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // FormEditar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(586, 381);
            Controls.Add(cboPuesto);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cboSector);
            Controls.Add(label1);
            Controls.Add(lblNombre);
            Controls.Add(txtbApellido);
            Controls.Add(txtbNombre);
            Controls.Add(btnEditar);
            Name = "FormEditar";
            Text = "FormEditar";
            Load += FormEditar_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboPuesto;
        private Label label3;
        private Label label2;
        private ComboBox cboSector;
        private Label label1;
        private Label lblNombre;
        private TextBox txtbApellido;
        private TextBox txtbNombre;
        private Button btnEditar;
    }
}