using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RegistroPersonas_WinForms
{
    public partial class Form1 : Form
    {
        private List<Persona> personas = new List<Persona>();
        private int selectedIndex = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboTipo.SelectedIndex = 0; // Por defecto Alumno
        }

        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            label5.Text = cboTipo.SelectedItem.ToString() == "Alumno" ? "Carrera:" : "Materia:";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntrada(out string nombre, out string apellido, out int edad, out string extra))
                return;

            Persona p;
            if (cboTipo.SelectedItem.ToString() == "Alumno")
                p = new Alumno(nombre, apellido, edad, extra);
            else
                p = new Profesor(nombre, apellido, edad, extra);

            personas.Add(p);
            RefreshGrid();
            ClearFields();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (selectedIndex < 0 || selectedIndex >= personas.Count) return;
            if (!ValidarEntrada(out string nombre, out string apellido, out int edad, out string extra))
                return;

            if (personas[selectedIndex] is Alumno && cboTipo.SelectedItem.ToString() == "Alumno")
            {
                Alumno a = (Alumno)personas[selectedIndex];
                a.Nombre = nombre;
                a.Apellido = apellido;
                a.Edad = edad;
                a.Carrera = extra;
            }
            else if (personas[selectedIndex] is Profesor && cboTipo.SelectedItem.ToString() == "Profesor")
            {
                Profesor prof = (Profesor)personas[selectedIndex];
                prof.Nombre = nombre;
                prof.Apellido = apellido;
                prof.Edad = edad;
                prof.Materia = extra;
            }
            else
            {
                Persona nueva;
                if (cboTipo.SelectedItem.ToString() == "Alumno")
                    nueva = new Alumno(nombre, apellido, edad, extra);
                else
                    nueva = new Profesor(nombre, apellido, edad, extra);

                personas[selectedIndex] = nueva;
            }

            RefreshGrid();
            ClearFields();
        }

        private void btnMostrarDatos_Click(object sender, EventArgs e)
        {
            if (selectedIndex < 0) return;
            MessageBox.Show(personas[selectedIndex].MostrarDatos(),
                "Polimorfismo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void RefreshGrid()
        {
            dgvPersonas.Rows.Clear();
            foreach (var p in personas)
            {
                string tipo = p is Alumno ? "Alumno" : "Profesor";
                string extra = p is Alumno a ? a.Carrera : ((Profesor)p).Materia;
                dgvPersonas.Rows.Add(tipo, p.Nombre, p.Apellido, p.Edad, extra);
            }
        }
        private void dgvPersonas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPersonas.SelectedRows.Count == 0)
            {
                selectedIndex = -1;
                ClearFields();
                return;
            }

            // Obtener el índice de la fila seleccionada
            int index = dgvPersonas.SelectedRows[0].Index;

            // Verificar que el índice esté dentro del rango de la lista
            if (index < 0 || index >= personas.Count)
            {
                selectedIndex = -1;
                ClearFields();
                return;
            }

            selectedIndex = index;
            var p = personas[selectedIndex];

            cboTipo.SelectedItem = p is Alumno ? "Alumno" : "Profesor";
            txtNombre.Text = p.Nombre;
            txtApellido.Text = p.Apellido;
            txtEdad.Text = p.Edad.ToString();
            txtExtra.Text = p is Alumno a ? a.Carrera : ((Profesor)p).Materia;
        }

        private bool ValidarEntrada(out string nombre, out string apellido, out int edad, out string extra)
        {
            nombre = txtNombre.Text.Trim();
            apellido = txtApellido.Text.Trim();
            extra = txtExtra.Text.Trim();
            edad = 0;

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido) || string.IsNullOrEmpty(extra))
            {
                MessageBox.Show("Todos los campos son obligatorios");
                return false;
            }
            if (!int.TryParse(txtEdad.Text, out edad) || edad < 0)
            {
                MessageBox.Show("Edad inválida");
                return false;
            }
            return true;
        }

        private void ClearFields()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtEdad.Clear();
            txtExtra.Clear();
            cboTipo.SelectedIndex = 0;
            selectedIndex = -1;
            dgvPersonas.ClearSelection();
        }

        private void dgvPersonas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

