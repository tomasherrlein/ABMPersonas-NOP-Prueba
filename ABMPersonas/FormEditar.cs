using Modelos;
using Modelos.repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABMPersonas
{
    public partial class FormEditar : Form
    {
        private readonly PersonasRepository _personasRepo;
        private readonly SectoresRepository _sectoresRepo;
        private readonly PuestosRepository _puestosRepo;
        private Persona? persona;
        public FormEditar(PersonasRepository personasRepo,
            SectoresRepository sectoresRepo, PuestosRepository puestosRepo)
        {
            InitializeComponent();
            _personasRepo = personasRepo;
            _puestosRepo = puestosRepo;
            _sectoresRepo = sectoresRepo;
        }

        private async void FormEditar_Load(object sender, EventArgs e)
        {
            var sectores = await _sectoresRepo.GetAll();
            txtbNombre.Text = persona.Nombre;
            txtbApellido.Text = persona.Apellido;


            cboSector.ValueMember = "Id";
            cboSector.DisplayMember = "Nombre";
            cboSector.DataSource = sectores;

            cboSector.SelectedValue = persona.Puesto.SectorId;
            cboPuesto.SelectedValue = persona.PuestoId;

        }

        public async void SetPersona(int idPersona)
        {
            persona = await _personasRepo.GetByIdAsync(idPersona);
        }

        private async void cboSector_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idSector = (int)cboSector.SelectedValue;
            var puestos = await _puestosRepo.GetAllBySector(idSector);

            cboPuesto.ValueMember = "Id";
            cboPuesto.DisplayMember = "Nombre";
            cboPuesto.DataSource = puestos;
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            string nombre = txtbNombre.Text;
            string apellido = txtbApellido.Text;
            int sector = (int)cboPuesto.SelectedValue;
            int puesto = (int)cboSector.SelectedValue;



            persona.Nombre = nombre;
            persona.Apellido = apellido;
            persona.PuestoId = puesto;
            

            bool exito = await _personasRepo.UpdateAsync(persona);

            if (exito)
            {
                MessageBox.Show("Persona editada exitosamente");
            }
            else
            {
                MessageBox.Show("Error al editar a la persona");
            }

            Close();
        }
    }
}
