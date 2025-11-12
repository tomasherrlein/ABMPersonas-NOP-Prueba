using ABMPersonas.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Modelos;
using Modelos.repositories;

namespace ABMPersonas
{
    public partial class FormMain : Form
    {
        private readonly PersonasRepository _personasRepo;
        private readonly IServiceProvider _serviceProvider;
        public FormMain(PersonasRepository personasRepo, IServiceProvider services)
        {
            InitializeComponent();
            _personasRepo = personasRepo;
            _serviceProvider = services;
        }

        private async void FormMain_Load(object sender, EventArgs e)
        {
            await Reload();
        }

        private async Task Reload()
        {
            var personas = await _personasRepo.GetAllAsync();
            var personasFormateadas = personas.Select(p => Mapper(p)).ToList();

            dgvPersonas.DataSource = personasFormateadas;
        }

        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            var formAgregar = _serviceProvider.GetRequiredService<FormAgregar>();
            formAgregar.ShowDialog();
            await Reload();
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            var formEditar = _serviceProvider.GetRequiredService<FormEditar>();

            int id = (int)dgvPersonas.SelectedRows[0].Cells["Id"].Value;
            formEditar.SetPersona(id);
            formEditar.ShowDialog();
            await Reload();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = (int)dgvPersonas.SelectedRows[0].Cells["Id"].Value;

            DialogResult resultado = MessageBox.Show("Esta seguro que desea eliminar a la persona?", "Aviso",
                                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                await _personasRepo.DeleteAsync(id);
                await Reload();
            }
        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            string busqueda = txtbBusqueda.Text.ToLower();

            var personas = await _personasRepo.GetAllAsync();
            var personasFormateadas = personas.Select(p => Mapper(p)).ToList();
            var personasFiltradas = personasFormateadas.Where(p => p.Nombre.ToLower().Contains(busqueda) ||
                                                                   p.Apellido.ToLower().Contains(busqueda) ||
                                                                   p.Puesto.ToLower().Contains(busqueda) ||
                                                                   p.Sector.ToLower().Contains(busqueda) ||
                                                                   p.Id.ToString() == busqueda);
           

            dgvPersonas.DataSource = personasFiltradas.ToList();
        }

        private PersonaDTO Mapper(Persona persona)
        {
            return new PersonaDTO
            {
                Id = persona.Id,
                Nombre = persona.Nombre,
                Apellido = persona.Apellido,
                Puesto = persona.Puesto.Nombre,
                Sector = persona.Puesto.Sector.Nombre
            };
        }
    }
}
