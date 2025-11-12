using Modelos;
using Modelos.repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABMPersonas
{
    public partial class FormAgregar : Form
    {
        private readonly PersonasRepository _personasRepo;
        private readonly SectoresRepository _sectoresRepo;
        private readonly PuestosRepository _puestosRepo;
        public FormAgregar(PersonasRepository personasRepo,
            SectoresRepository sectoresRepo, PuestosRepository puestosRepo)
        {
            InitializeComponent();
            _personasRepo = personasRepo;
            _puestosRepo = puestosRepo;
            _sectoresRepo = sectoresRepo;
        }


        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            string nombre = txtbNombre.Text;
            string apellido = txtbApellido.Text;
            int sector = (int)cboPuesto.SelectedValue;
            int puesto = (int)cboSector.SelectedValue;

            Persona persona = new Persona()
            {
                Nombre = nombre,
                Apellido = apellido,
                PuestoId = puesto,
            };

            bool exito = await _personasRepo.CreateAsync(persona);

            if (exito)
            {
                MessageBox.Show("Persona agregada exitosamente");
            }
            else
            {
                MessageBox.Show("Error al agregar a la persona");
            }

            Close();
        }

        private async void FormAgregar_Load(object sender, EventArgs e)
        {
            var sectores = await _sectoresRepo.GetAll();

            cboSector.ValueMember = "Id";
            cboSector.DisplayMember = "Nombre";
            cboSector.DataSource = sectores;
        }

        private async void cboSector_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idSector = (int)cboSector.SelectedValue;
            var puestos = await _puestosRepo.GetAllBySector(idSector);

            cboPuesto.ValueMember = "Id";
            cboPuesto.DisplayMember = "Nombre";
            cboPuesto.DataSource = puestos;
        }
    }
}
