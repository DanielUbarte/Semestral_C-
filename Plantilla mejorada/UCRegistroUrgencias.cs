using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Borrador
{
    public partial class UCRegistroUrgencias: UserControl
    {
        private TabControl FrmRegistroUrgencias;
        private TabPage FrmRegistrU;
        private TabPage FrmTriajeU;
        private Label Lbl_NombreID;
        private Label Lbl_NombreDatosClinicos;
        private Label Lbl_NombreRegistroPaciente;
        private Label Lbl_Titulo;
        private TextBox TxtIDAU;
        private ComboBox CBox_Opciones;
        private Label Lbl_NombreTipoIdentificación;
        private ComboBox CBox_NombresPacientes;
        private TextBox Txt_Cedula;
        private Label Lbl_NombreModoLlegada;
        private DateTimePicker dateTimePicker1;
        private Label Lbl_NombrHoraIngreso;
        private Label Lbl_N;
        private TextBox Txt_NmbNoIdentificado;
        private ComboBox CBox_ModoLlegada;
        private Label label1;
        private Label Lbl_NombreMotivosIniciales;
        private Label Lbl_NombreDeNumeroTelefono;
        private Label Lbl_NombredeAcompañante;
        private Label LbL_NombreMotivoConsulta;
        private ComboBox CBox_llegada;
        private TextBox Txt_MotivoConsulta;
        private TextBox Txt_Nombre_Acompañante;
        private TextBox Txt_NumeroTelefono;
        private TextBox Txt_ObservacionesIniciales;
        private Button Btn_Registrar;
        private TabPage FrmColaAtencionU;

        private void InitializeComponent()
        {
            this.FrmRegistroUrgencias = new System.Windows.Forms.TabControl();
            this.FrmRegistrU = new System.Windows.Forms.TabPage();
            this.FrmTriajeU = new System.Windows.Forms.TabPage();
            this.FrmColaAtencionU = new System.Windows.Forms.TabPage();
            this.Lbl_NombreID = new System.Windows.Forms.Label();
            this.TxtIDAU = new System.Windows.Forms.TextBox();
            this.Lbl_Titulo = new System.Windows.Forms.Label();
            this.Lbl_NombreRegistroPaciente = new System.Windows.Forms.Label();
            this.Lbl_NombreDatosClinicos = new System.Windows.Forms.Label();
            this.CBox_NombresPacientes = new System.Windows.Forms.ComboBox();
            this.Lbl_NombreTipoIdentificación = new System.Windows.Forms.Label();
            this.CBox_Opciones = new System.Windows.Forms.ComboBox();
            this.Txt_Cedula = new System.Windows.Forms.TextBox();
            this.Lbl_N = new System.Windows.Forms.Label();
            this.Lbl_NombrHoraIngreso = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.Lbl_NombreModoLlegada = new System.Windows.Forms.Label();
            this.CBox_ModoLlegada = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Txt_NmbNoIdentificado = new System.Windows.Forms.TextBox();
            this.CBox_llegada = new System.Windows.Forms.ComboBox();
            this.LbL_NombreMotivoConsulta = new System.Windows.Forms.Label();
            this.Lbl_NombredeAcompañante = new System.Windows.Forms.Label();
            this.Lbl_NombreDeNumeroTelefono = new System.Windows.Forms.Label();
            this.Lbl_NombreMotivosIniciales = new System.Windows.Forms.Label();
            this.Txt_MotivoConsulta = new System.Windows.Forms.TextBox();
            this.Txt_Nombre_Acompañante = new System.Windows.Forms.TextBox();
            this.Txt_NumeroTelefono = new System.Windows.Forms.TextBox();
            this.Txt_ObservacionesIniciales = new System.Windows.Forms.TextBox();
            this.Btn_Registrar = new System.Windows.Forms.Button();
            this.FrmRegistroUrgencias.SuspendLayout();
            this.FrmRegistrU.SuspendLayout();
            this.SuspendLayout();
            // 
            // FrmRegistroUrgencias
            // 
            this.FrmRegistroUrgencias.Controls.Add(this.FrmRegistrU);
            this.FrmRegistroUrgencias.Controls.Add(this.FrmTriajeU);
            this.FrmRegistroUrgencias.Controls.Add(this.FrmColaAtencionU);
            this.FrmRegistroUrgencias.Location = new System.Drawing.Point(4, 5);
            this.FrmRegistroUrgencias.Name = "FrmRegistroUrgencias";
            this.FrmRegistroUrgencias.SelectedIndex = 0;
            this.FrmRegistroUrgencias.Size = new System.Drawing.Size(715, 506);
            this.FrmRegistroUrgencias.TabIndex = 0;
            // 
            // FrmRegistrU
            // 
            this.FrmRegistrU.Controls.Add(this.Btn_Registrar);
            this.FrmRegistrU.Controls.Add(this.Txt_ObservacionesIniciales);
            this.FrmRegistrU.Controls.Add(this.Txt_NumeroTelefono);
            this.FrmRegistrU.Controls.Add(this.Txt_Nombre_Acompañante);
            this.FrmRegistrU.Controls.Add(this.Txt_MotivoConsulta);
            this.FrmRegistrU.Controls.Add(this.Lbl_NombreMotivosIniciales);
            this.FrmRegistrU.Controls.Add(this.Lbl_NombreDeNumeroTelefono);
            this.FrmRegistrU.Controls.Add(this.Lbl_NombredeAcompañante);
            this.FrmRegistrU.Controls.Add(this.LbL_NombreMotivoConsulta);
            this.FrmRegistrU.Controls.Add(this.CBox_llegada);
            this.FrmRegistrU.Controls.Add(this.Txt_NmbNoIdentificado);
            this.FrmRegistrU.Controls.Add(this.CBox_ModoLlegada);
            this.FrmRegistrU.Controls.Add(this.Lbl_NombreModoLlegada);
            this.FrmRegistrU.Controls.Add(this.dateTimePicker1);
            this.FrmRegistrU.Controls.Add(this.Lbl_NombrHoraIngreso);
            this.FrmRegistrU.Controls.Add(this.Lbl_N);
            this.FrmRegistrU.Controls.Add(this.Txt_Cedula);
            this.FrmRegistrU.Controls.Add(this.CBox_Opciones);
            this.FrmRegistrU.Controls.Add(this.Lbl_NombreTipoIdentificación);
            this.FrmRegistrU.Controls.Add(this.CBox_NombresPacientes);
            this.FrmRegistrU.Controls.Add(this.label1);
            this.FrmRegistrU.Controls.Add(this.Lbl_NombreDatosClinicos);
            this.FrmRegistrU.Controls.Add(this.Lbl_NombreRegistroPaciente);
            this.FrmRegistrU.Controls.Add(this.Lbl_Titulo);
            this.FrmRegistrU.Controls.Add(this.TxtIDAU);
            this.FrmRegistrU.Controls.Add(this.Lbl_NombreID);
            this.FrmRegistrU.Location = new System.Drawing.Point(4, 22);
            this.FrmRegistrU.Name = "FrmRegistrU";
            this.FrmRegistrU.Padding = new System.Windows.Forms.Padding(3);
            this.FrmRegistrU.Size = new System.Drawing.Size(707, 480);
            this.FrmRegistrU.TabIndex = 0;
            this.FrmRegistrU.Text = "Registro de Urgencias";
            this.FrmRegistrU.UseVisualStyleBackColor = true;
            // 
            // FrmTriajeU
            // 
            this.FrmTriajeU.Location = new System.Drawing.Point(4, 22);
            this.FrmTriajeU.Name = "FrmTriajeU";
            this.FrmTriajeU.Padding = new System.Windows.Forms.Padding(3);
            this.FrmTriajeU.Size = new System.Drawing.Size(705, 437);
            this.FrmTriajeU.TabIndex = 1;
            this.FrmTriajeU.Text = "Triaje de Urgencias";
            this.FrmTriajeU.UseVisualStyleBackColor = true;
            // 
            // FrmColaAtencionU
            // 
            this.FrmColaAtencionU.Location = new System.Drawing.Point(4, 22);
            this.FrmColaAtencionU.Name = "FrmColaAtencionU";
            this.FrmColaAtencionU.Padding = new System.Windows.Forms.Padding(3);
            this.FrmColaAtencionU.Size = new System.Drawing.Size(705, 437);
            this.FrmColaAtencionU.TabIndex = 2;
            this.FrmColaAtencionU.Text = "Atencion a Urgencias";
            this.FrmColaAtencionU.UseVisualStyleBackColor = true;
            // 
            // Lbl_NombreID
            // 
            this.Lbl_NombreID.AutoSize = true;
            this.Lbl_NombreID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_NombreID.Location = new System.Drawing.Point(33, 96);
            this.Lbl_NombreID.Name = "Lbl_NombreID";
            this.Lbl_NombreID.Size = new System.Drawing.Size(183, 18);
            this.Lbl_NombreID.TabIndex = 0;
            this.Lbl_NombreID.Text = "ID de Atención de Usuario:";
            this.Lbl_NombreID.Click += new System.EventHandler(this.label1_Click);
            // 
            // TxtIDAU
            // 
            this.TxtIDAU.Location = new System.Drawing.Point(247, 89);
            this.TxtIDAU.Name = "TxtIDAU";
            this.TxtIDAU.Size = new System.Drawing.Size(98, 20);
            this.TxtIDAU.TabIndex = 1;
            // 
            // Lbl_Titulo
            // 
            this.Lbl_Titulo.AutoSize = true;
            this.Lbl_Titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_Titulo.Location = new System.Drawing.Point(10, 12);
            this.Lbl_Titulo.Name = "Lbl_Titulo";
            this.Lbl_Titulo.Size = new System.Drawing.Size(345, 25);
            this.Lbl_Titulo.TabIndex = 2;
            this.Lbl_Titulo.Text = "Registro de Atención de Urgencias";
            this.Lbl_Titulo.Click += new System.EventHandler(this.Lbl_Titulo_Click);
            // 
            // Lbl_NombreRegistroPaciente
            // 
            this.Lbl_NombreRegistroPaciente.AutoSize = true;
            this.Lbl_NombreRegistroPaciente.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_NombreRegistroPaciente.Location = new System.Drawing.Point(11, 48);
            this.Lbl_NombreRegistroPaciente.Name = "Lbl_NombreRegistroPaciente";
            this.Lbl_NombreRegistroPaciente.Size = new System.Drawing.Size(157, 20);
            this.Lbl_NombreRegistroPaciente.TabIndex = 3;
            this.Lbl_NombreRegistroPaciente.Text = "Registro de Paciente";
            // 
            // Lbl_NombreDatosClinicos
            // 
            this.Lbl_NombreDatosClinicos.AutoSize = true;
            this.Lbl_NombreDatosClinicos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_NombreDatosClinicos.Location = new System.Drawing.Point(249, 48);
            this.Lbl_NombreDatosClinicos.Name = "Lbl_NombreDatosClinicos";
            this.Lbl_NombreDatosClinicos.Size = new System.Drawing.Size(107, 20);
            this.Lbl_NombreDatosClinicos.TabIndex = 4;
            this.Lbl_NombreDatosClinicos.Text = "Datos clínicos";
            // 
            // CBox_NombresPacientes
            // 
            this.CBox_NombresPacientes.FormattingEnabled = true;
            this.CBox_NombresPacientes.Location = new System.Drawing.Point(247, 122);
            this.CBox_NombresPacientes.Name = "CBox_NombresPacientes";
            this.CBox_NombresPacientes.Size = new System.Drawing.Size(98, 21);
            this.CBox_NombresPacientes.TabIndex = 6;
            this.CBox_NombresPacientes.Text = "Paciente";
            // 
            // Lbl_NombreTipoIdentificación
            // 
            this.Lbl_NombreTipoIdentificación.AutoSize = true;
            this.Lbl_NombreTipoIdentificación.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_NombreTipoIdentificación.Location = new System.Drawing.Point(65, 165);
            this.Lbl_NombreTipoIdentificación.Name = "Lbl_NombreTipoIdentificación";
            this.Lbl_NombreTipoIdentificación.Size = new System.Drawing.Size(150, 18);
            this.Lbl_NombreTipoIdentificación.TabIndex = 7;
            this.Lbl_NombreTipoIdentificación.Text = "Tipo de Identificación:";
            // 
            // CBox_Opciones
            // 
            this.CBox_Opciones.FormattingEnabled = true;
            this.CBox_Opciones.Location = new System.Drawing.Point(247, 165);
            this.CBox_Opciones.Name = "CBox_Opciones";
            this.CBox_Opciones.Size = new System.Drawing.Size(119, 21);
            this.CBox_Opciones.TabIndex = 8;
            this.CBox_Opciones.Text = "Cédula";
            // 
            // Txt_Cedula
            // 
            this.Txt_Cedula.Location = new System.Drawing.Point(424, 165);
            this.Txt_Cedula.Name = "Txt_Cedula";
            this.Txt_Cedula.Size = new System.Drawing.Size(162, 20);
            this.Txt_Cedula.TabIndex = 9;
            // 
            // Lbl_N
            // 
            this.Lbl_N.AutoSize = true;
            this.Lbl_N.Location = new System.Drawing.Point(396, 167);
            this.Lbl_N.Name = "Lbl_N";
            this.Lbl_N.Size = new System.Drawing.Size(22, 13);
            this.Lbl_N.TabIndex = 10;
            this.Lbl_N.Text = "N°:";
            // 
            // Lbl_NombrHoraIngreso
            // 
            this.Lbl_NombrHoraIngreso.AutoSize = true;
            this.Lbl_NombrHoraIngreso.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_NombrHoraIngreso.Location = new System.Drawing.Point(97, 202);
            this.Lbl_NombrHoraIngreso.Name = "Lbl_NombrHoraIngreso";
            this.Lbl_NombrHoraIngreso.Size = new System.Drawing.Size(118, 18);
            this.Lbl_NombrHoraIngreso.TabIndex = 11;
            this.Lbl_NombrHoraIngreso.Text = "Hora de ingreso:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(247, 202);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(210, 20);
            this.dateTimePicker1.TabIndex = 12;
            // 
            // Lbl_NombreModoLlegada
            // 
            this.Lbl_NombreModoLlegada.AutoSize = true;
            this.Lbl_NombreModoLlegada.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_NombreModoLlegada.Location = new System.Drawing.Point(94, 234);
            this.Lbl_NombreModoLlegada.Name = "Lbl_NombreModoLlegada";
            this.Lbl_NombreModoLlegada.Size = new System.Drawing.Size(121, 18);
            this.Lbl_NombreModoLlegada.TabIndex = 13;
            this.Lbl_NombreModoLlegada.Text = "Modo de llegada:";
            // 
            // CBox_ModoLlegada
            // 
            this.CBox_ModoLlegada.FormattingEnabled = true;
            this.CBox_ModoLlegada.Location = new System.Drawing.Point(366, 122);
            this.CBox_ModoLlegada.Name = "CBox_ModoLlegada";
            this.CBox_ModoLlegada.Size = new System.Drawing.Size(59, 21);
            this.CBox_ModoLlegada.TabIndex = 14;
            this.CBox_ModoLlegada.Text = "Mario";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(146, 125);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 18);
            this.label1.TabIndex = 5;
            this.label1.Text = "Paciente:";
            // 
            // Txt_NmbNoIdentificado
            // 
            this.Txt_NmbNoIdentificado.Location = new System.Drawing.Point(445, 123);
            this.Txt_NmbNoIdentificado.Name = "Txt_NmbNoIdentificado";
            this.Txt_NmbNoIdentificado.Size = new System.Drawing.Size(79, 20);
            this.Txt_NmbNoIdentificado.TabIndex = 15;
            // 
            // CBox_llegada
            // 
            this.CBox_llegada.FormattingEnabled = true;
            this.CBox_llegada.Location = new System.Drawing.Point(247, 235);
            this.CBox_llegada.Name = "CBox_llegada";
            this.CBox_llegada.Size = new System.Drawing.Size(128, 21);
            this.CBox_llegada.TabIndex = 16;
            this.CBox_llegada.Text = "Ambulancia";
            // 
            // LbL_NombreMotivoConsulta
            // 
            this.LbL_NombreMotivoConsulta.AutoSize = true;
            this.LbL_NombreMotivoConsulta.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LbL_NombreMotivoConsulta.Location = new System.Drawing.Point(15, 271);
            this.LbL_NombreMotivoConsulta.Name = "LbL_NombreMotivoConsulta";
            this.LbL_NombreMotivoConsulta.Size = new System.Drawing.Size(200, 18);
            this.LbL_NombreMotivoConsulta.TabIndex = 17;
            this.LbL_NombreMotivoConsulta.Text = "Motivo Principal de Conuslta:";
            // 
            // Lbl_NombredeAcompañante
            // 
            this.Lbl_NombredeAcompañante.AutoSize = true;
            this.Lbl_NombredeAcompañante.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_NombredeAcompañante.Location = new System.Drawing.Point(44, 331);
            this.Lbl_NombredeAcompañante.Name = "Lbl_NombredeAcompañante";
            this.Lbl_NombredeAcompañante.Size = new System.Drawing.Size(171, 18);
            this.Lbl_NombredeAcompañante.TabIndex = 18;
            this.Lbl_NombredeAcompañante.Text = "Acompañante (Nombre):";
            // 
            // Lbl_NombreDeNumeroTelefono
            // 
            this.Lbl_NombreDeNumeroTelefono.AutoSize = true;
            this.Lbl_NombreDeNumeroTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_NombreDeNumeroTelefono.Location = new System.Drawing.Point(67, 367);
            this.Lbl_NombreDeNumeroTelefono.Name = "Lbl_NombreDeNumeroTelefono";
            this.Lbl_NombreDeNumeroTelefono.Size = new System.Drawing.Size(148, 18);
            this.Lbl_NombreDeNumeroTelefono.TabIndex = 19;
            this.Lbl_NombreDeNumeroTelefono.Text = "Número de Teléfono:";
            // 
            // Lbl_NombreMotivosIniciales
            // 
            this.Lbl_NombreMotivosIniciales.AutoSize = true;
            this.Lbl_NombreMotivosIniciales.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lbl_NombreMotivosIniciales.Location = new System.Drawing.Point(48, 402);
            this.Lbl_NombreMotivosIniciales.Name = "Lbl_NombreMotivosIniciales";
            this.Lbl_NombreMotivosIniciales.Size = new System.Drawing.Size(168, 18);
            this.Lbl_NombreMotivosIniciales.TabIndex = 20;
            this.Lbl_NombreMotivosIniciales.Text = "Observaciones iniciales:";
            // 
            // Txt_MotivoConsulta
            // 
            this.Txt_MotivoConsulta.Location = new System.Drawing.Point(247, 271);
            this.Txt_MotivoConsulta.Multiline = true;
            this.Txt_MotivoConsulta.Name = "Txt_MotivoConsulta";
            this.Txt_MotivoConsulta.Size = new System.Drawing.Size(237, 49);
            this.Txt_MotivoConsulta.TabIndex = 21;
            // 
            // Txt_Nombre_Acompañante
            // 
            this.Txt_Nombre_Acompañante.Location = new System.Drawing.Point(247, 332);
            this.Txt_Nombre_Acompañante.Name = "Txt_Nombre_Acompañante";
            this.Txt_Nombre_Acompañante.Size = new System.Drawing.Size(154, 20);
            this.Txt_Nombre_Acompañante.TabIndex = 22;
            // 
            // Txt_NumeroTelefono
            // 
            this.Txt_NumeroTelefono.Location = new System.Drawing.Point(247, 368);
            this.Txt_NumeroTelefono.Name = "Txt_NumeroTelefono";
            this.Txt_NumeroTelefono.Size = new System.Drawing.Size(154, 20);
            this.Txt_NumeroTelefono.TabIndex = 23;
            // 
            // Txt_ObservacionesIniciales
            // 
            this.Txt_ObservacionesIniciales.Location = new System.Drawing.Point(247, 402);
            this.Txt_ObservacionesIniciales.Multiline = true;
            this.Txt_ObservacionesIniciales.Name = "Txt_ObservacionesIniciales";
            this.Txt_ObservacionesIniciales.Size = new System.Drawing.Size(237, 49);
            this.Txt_ObservacionesIniciales.TabIndex = 24;
            // 
            // Btn_Registrar
            // 
            this.Btn_Registrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Registrar.Location = new System.Drawing.Point(553, 420);
            this.Btn_Registrar.Name = "Btn_Registrar";
            this.Btn_Registrar.Size = new System.Drawing.Size(132, 43);
            this.Btn_Registrar.TabIndex = 25;
            this.Btn_Registrar.Text = "Registrar";
            this.Btn_Registrar.UseVisualStyleBackColor = true;
            // 
            // UCRegistroUrgencias
            // 
            this.Controls.Add(this.FrmRegistroUrgencias);
            this.Name = "UCRegistroUrgencias";
            this.Size = new System.Drawing.Size(736, 514);
            this.FrmRegistroUrgencias.ResumeLayout(false);
            this.FrmRegistrU.ResumeLayout(false);
            this.FrmRegistrU.PerformLayout();
            this.ResumeLayout(false);

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Lbl_Titulo_Click(object sender, EventArgs e)
        {

        }
        // Realizar aqui dentro todo el codigo de su interfaz
    }
}
