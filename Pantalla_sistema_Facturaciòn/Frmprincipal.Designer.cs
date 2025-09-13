namespace Pantalla_sistema_Facturaciòn
{
    partial class Frmprincipal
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
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.Pnkcontenedor = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.TbpMenu = new MaterialSkin.Controls.MaterialTabControl();
            this.Principal = new System.Windows.Forms.TabPage();
            this.BtnSalir = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Tablas = new System.Windows.Forms.TabPage();
            this.Btnproductos = new System.Windows.Forms.Button();
            this.Btncategorias = new System.Windows.Forms.Button();
            this.Btnclientes = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.facturacion = new System.Windows.Forms.TabPage();
            this.Btninformes = new System.Windows.Forms.Button();
            this.Btnfacturas = new System.Windows.Forms.Button();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.Seguridad = new System.Windows.Forms.TabPage();
            this.Btnempleados = new System.Windows.Forms.Button();
            this.Btnroles = new System.Windows.Forms.Button();
            this.Btnseguridad = new System.Windows.Forms.Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.Acerca = new System.Windows.Forms.TabPage();
            this.Btnacercade = new System.Windows.Forms.Button();
            this.Btnayuda = new System.Windows.Forms.Button();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.TabOpcionesMenu = new MaterialSkin.Controls.MaterialTabSelector();
            this.pnlPrincipal.SuspendLayout();
            this.panel1.SuspendLayout();
            this.TbpMenu.SuspendLayout();
            this.Principal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.Tablas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.facturacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.Seguridad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.Acerca.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlPrincipal
            // 
            this.pnlPrincipal.Controls.Add(this.Pnkcontenedor);
            this.pnlPrincipal.Controls.Add(this.panel1);
            this.pnlPrincipal.Location = new System.Drawing.Point(1, 63);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Size = new System.Drawing.Size(1202, 590);
            this.pnlPrincipal.TabIndex = 0;
            // 
            // Pnkcontenedor
            // 
            this.Pnkcontenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Pnkcontenedor.Location = new System.Drawing.Point(223, 0);
            this.Pnkcontenedor.Name = "Pnkcontenedor";
            this.Pnkcontenedor.Size = new System.Drawing.Size(979, 590);
            this.Pnkcontenedor.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.TbpMenu);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(223, 590);
            this.panel1.TabIndex = 0;
            // 
            // TbpMenu
            // 
            this.TbpMenu.Controls.Add(this.Principal);
            this.TbpMenu.Controls.Add(this.Tablas);
            this.TbpMenu.Controls.Add(this.facturacion);
            this.TbpMenu.Controls.Add(this.Seguridad);
            this.TbpMenu.Controls.Add(this.Acerca);
            this.TbpMenu.Depth = 0;
            this.TbpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TbpMenu.Location = new System.Drawing.Point(0, 0);
            this.TbpMenu.MouseState = MaterialSkin.MouseState.HOVER;
            this.TbpMenu.Name = "TbpMenu";
            this.TbpMenu.SelectedIndex = 0;
            this.TbpMenu.Size = new System.Drawing.Size(223, 590);
            this.TbpMenu.TabIndex = 0;
            // 
            // Principal
            // 
            this.Principal.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Principal.Controls.Add(this.BtnSalir);
            this.Principal.Controls.Add(this.pictureBox1);
            this.Principal.Location = new System.Drawing.Point(4, 22);
            this.Principal.Name = "Principal";
            this.Principal.Padding = new System.Windows.Forms.Padding(3);
            this.Principal.Size = new System.Drawing.Size(215, 564);
            this.Principal.TabIndex = 0;
            this.Principal.Text = "Principal";
            // 
            // BtnSalir
            // 
            this.BtnSalir.FlatAppearance.BorderSize = 0;
            this.BtnSalir.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.BtnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnSalir.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSalir.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.BtnSalir.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.salida_de_emergencia;
            this.BtnSalir.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnSalir.Location = new System.Drawing.Point(-1, 229);
            this.BtnSalir.Name = "BtnSalir";
            this.BtnSalir.Size = new System.Drawing.Size(216, 48);
            this.BtnSalir.TabIndex = 1;
            this.BtnSalir.Text = "SALIR";
            this.BtnSalir.UseVisualStyleBackColor = true;
            this.BtnSalir.Click += new System.EventHandler(this.BtnSalir_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.Logo_removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(-4, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(219, 148);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Tablas
            // 
            this.Tablas.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Tablas.Controls.Add(this.Btnproductos);
            this.Tablas.Controls.Add(this.Btncategorias);
            this.Tablas.Controls.Add(this.Btnclientes);
            this.Tablas.Controls.Add(this.pictureBox2);
            this.Tablas.Location = new System.Drawing.Point(4, 22);
            this.Tablas.Name = "Tablas";
            this.Tablas.Padding = new System.Windows.Forms.Padding(3);
            this.Tablas.Size = new System.Drawing.Size(215, 564);
            this.Tablas.TabIndex = 1;
            this.Tablas.Text = "Admin Tablas";
            // 
            // Btnproductos
            // 
            this.Btnproductos.FlatAppearance.BorderSize = 0;
            this.Btnproductos.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Btnproductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btnproductos.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnproductos.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Btnproductos.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.carro_de_la_compra;
            this.Btnproductos.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btnproductos.Location = new System.Drawing.Point(0, 222);
            this.Btnproductos.Name = "Btnproductos";
            this.Btnproductos.Size = new System.Drawing.Size(215, 48);
            this.Btnproductos.TabIndex = 5;
            this.Btnproductos.Text = "Productos";
            this.Btnproductos.UseVisualStyleBackColor = true;
            this.Btnproductos.Click += new System.EventHandler(this.Btnproductos_Click);
            // 
            // Btncategorias
            // 
            this.Btncategorias.FlatAppearance.BorderSize = 0;
            this.Btncategorias.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Btncategorias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btncategorias.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btncategorias.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Btncategorias.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.categorizacion;
            this.Btncategorias.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btncategorias.Location = new System.Drawing.Point(-1, 290);
            this.Btncategorias.Name = "Btncategorias";
            this.Btncategorias.Size = new System.Drawing.Size(216, 48);
            this.Btncategorias.TabIndex = 4;
            this.Btncategorias.Text = "Categorías";
            this.Btncategorias.UseVisualStyleBackColor = true;
            // 
            // Btnclientes
            // 
            this.Btnclientes.FlatAppearance.BorderSize = 0;
            this.Btnclientes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Btnclientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btnclientes.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnclientes.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Btnclientes.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.clasificacion;
            this.Btnclientes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btnclientes.Location = new System.Drawing.Point(0, 159);
            this.Btnclientes.Name = "Btnclientes";
            this.Btnclientes.Size = new System.Drawing.Size(215, 48);
            this.Btnclientes.TabIndex = 3;
            this.Btnclientes.Text = "Clientes";
            this.Btnclientes.UseVisualStyleBackColor = true;
            this.Btnclientes.Click += new System.EventHandler(this.Btnclientes_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.Logo_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(-4, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(219, 148);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // facturacion
            // 
            this.facturacion.BackColor = System.Drawing.Color.CornflowerBlue;
            this.facturacion.Controls.Add(this.Btninformes);
            this.facturacion.Controls.Add(this.Btnfacturas);
            this.facturacion.Controls.Add(this.pictureBox3);
            this.facturacion.Location = new System.Drawing.Point(4, 22);
            this.facturacion.Name = "facturacion";
            this.facturacion.Size = new System.Drawing.Size(215, 564);
            this.facturacion.TabIndex = 2;
            this.facturacion.Text = "Facturación";
            // 
            // Btninformes
            // 
            this.Btninformes.FlatAppearance.BorderSize = 0;
            this.Btninformes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Btninformes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btninformes.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btninformes.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Btninformes.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.informe;
            this.Btninformes.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btninformes.Location = new System.Drawing.Point(0, 241);
            this.Btninformes.Name = "Btninformes";
            this.Btninformes.Size = new System.Drawing.Size(216, 48);
            this.Btninformes.TabIndex = 5;
            this.Btninformes.Text = "Informes";
            this.Btninformes.UseVisualStyleBackColor = true;
            // 
            // Btnfacturas
            // 
            this.Btnfacturas.FlatAppearance.BorderSize = 0;
            this.Btnfacturas.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Btnfacturas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btnfacturas.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnfacturas.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Btnfacturas.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.factura;
            this.Btnfacturas.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btnfacturas.Location = new System.Drawing.Point(0, 175);
            this.Btnfacturas.Name = "Btnfacturas";
            this.Btnfacturas.Size = new System.Drawing.Size(215, 48);
            this.Btnfacturas.TabIndex = 4;
            this.Btnfacturas.Text = "Facturas";
            this.Btnfacturas.UseVisualStyleBackColor = true;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.Logo_removebg_preview;
            this.pictureBox3.Location = new System.Drawing.Point(-4, 0);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(219, 148);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 1;
            this.pictureBox3.TabStop = false;
            // 
            // Seguridad
            // 
            this.Seguridad.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Seguridad.Controls.Add(this.Btnempleados);
            this.Seguridad.Controls.Add(this.Btnroles);
            this.Seguridad.Controls.Add(this.Btnseguridad);
            this.Seguridad.Controls.Add(this.pictureBox4);
            this.Seguridad.Location = new System.Drawing.Point(4, 22);
            this.Seguridad.Name = "Seguridad";
            this.Seguridad.Size = new System.Drawing.Size(215, 564);
            this.Seguridad.TabIndex = 3;
            this.Seguridad.Text = "Seguridad";
            // 
            // Btnempleados
            // 
            this.Btnempleados.FlatAppearance.BorderSize = 0;
            this.Btnempleados.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Btnempleados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btnempleados.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnempleados.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Btnempleados.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.empleado;
            this.Btnempleados.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btnempleados.Location = new System.Drawing.Point(-1, 164);
            this.Btnempleados.Name = "Btnempleados";
            this.Btnempleados.Size = new System.Drawing.Size(215, 48);
            this.Btnempleados.TabIndex = 7;
            this.Btnempleados.Text = "Empleados";
            this.Btnempleados.UseVisualStyleBackColor = true;
            // 
            // Btnroles
            // 
            this.Btnroles.FlatAppearance.BorderSize = 0;
            this.Btnroles.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Btnroles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btnroles.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnroles.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Btnroles.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.roles;
            this.Btnroles.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btnroles.Location = new System.Drawing.Point(-1, 218);
            this.Btnroles.Name = "Btnroles";
            this.Btnroles.Size = new System.Drawing.Size(215, 48);
            this.Btnroles.TabIndex = 6;
            this.Btnroles.Text = "Roles";
            this.Btnroles.UseVisualStyleBackColor = true;
            // 
            // Btnseguridad
            // 
            this.Btnseguridad.FlatAppearance.BorderSize = 0;
            this.Btnseguridad.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Btnseguridad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btnseguridad.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnseguridad.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Btnseguridad.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.proteger;
            this.Btnseguridad.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btnseguridad.Location = new System.Drawing.Point(0, 281);
            this.Btnseguridad.Name = "Btnseguridad";
            this.Btnseguridad.Size = new System.Drawing.Size(215, 48);
            this.Btnseguridad.TabIndex = 5;
            this.Btnseguridad.Text = "Seguridad";
            this.Btnseguridad.UseVisualStyleBackColor = true;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.Logo_removebg_preview;
            this.pictureBox4.Location = new System.Drawing.Point(-3, 0);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(219, 148);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 1;
            this.pictureBox4.TabStop = false;
            // 
            // Acerca
            // 
            this.Acerca.BackColor = System.Drawing.Color.CornflowerBlue;
            this.Acerca.Controls.Add(this.Btnacercade);
            this.Acerca.Controls.Add(this.Btnayuda);
            this.Acerca.Controls.Add(this.pictureBox5);
            this.Acerca.Location = new System.Drawing.Point(4, 22);
            this.Acerca.Name = "Acerca";
            this.Acerca.Size = new System.Drawing.Size(215, 564);
            this.Acerca.TabIndex = 4;
            this.Acerca.Text = "Ayuda";
            // 
            // Btnacercade
            // 
            this.Btnacercade.FlatAppearance.BorderSize = 0;
            this.Btnacercade.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Btnacercade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btnacercade.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnacercade.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Btnacercade.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.acerca_de;
            this.Btnacercade.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btnacercade.Location = new System.Drawing.Point(0, 258);
            this.Btnacercade.Name = "Btnacercade";
            this.Btnacercade.Size = new System.Drawing.Size(215, 48);
            this.Btnacercade.TabIndex = 7;
            this.Btnacercade.Text = "Acerca de ";
            this.Btnacercade.UseVisualStyleBackColor = true;
            // 
            // Btnayuda
            // 
            this.Btnayuda.FlatAppearance.BorderSize = 0;
            this.Btnayuda.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.Btnayuda.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Btnayuda.Font = new System.Drawing.Font("Microsoft JhengHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnayuda.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.Btnayuda.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.ayudar;
            this.Btnayuda.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Btnayuda.Location = new System.Drawing.Point(0, 188);
            this.Btnayuda.Name = "Btnayuda";
            this.Btnayuda.Size = new System.Drawing.Size(215, 48);
            this.Btnayuda.TabIndex = 6;
            this.Btnayuda.Text = "Ayuda";
            this.Btnayuda.UseVisualStyleBackColor = true;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::Pantalla_sistema_Facturaciòn.Properties.Resources.Logo_removebg_preview;
            this.pictureBox5.Location = new System.Drawing.Point(-3, 0);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(219, 148);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox5.TabIndex = 1;
            this.pictureBox5.TabStop = false;
            // 
            // TabOpcionesMenu
            // 
            this.TabOpcionesMenu.BaseTabControl = this.TbpMenu;
            this.TabOpcionesMenu.Depth = 0;
            this.TabOpcionesMenu.Location = new System.Drawing.Point(284, 29);
            this.TabOpcionesMenu.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabOpcionesMenu.Name = "TabOpcionesMenu";
            this.TabOpcionesMenu.Size = new System.Drawing.Size(640, 28);
            this.TabOpcionesMenu.TabIndex = 1;
            // 
            // Frmprincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 650);
            this.Controls.Add(this.TabOpcionesMenu);
            this.Controls.Add(this.pnlPrincipal);
            this.Name = "Frmprincipal";
            this.Sizable = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SISTEMA DE FACTURACION";
            this.pnlPrincipal.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.TbpMenu.ResumeLayout(false);
            this.Principal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.Tablas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.facturacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.Seguridad.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.Acerca.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPrincipal;
        private System.Windows.Forms.Panel panel1;
        private MaterialSkin.Controls.MaterialTabControl TbpMenu;
        private System.Windows.Forms.TabPage Principal;
        private System.Windows.Forms.TabPage Tablas;
        private System.Windows.Forms.TabPage facturacion;
        private System.Windows.Forms.TabPage Seguridad;
        private System.Windows.Forms.TabPage Acerca;
        private MaterialSkin.Controls.MaterialTabSelector TabOpcionesMenu;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Button BtnSalir;
        private System.Windows.Forms.Button Btnproductos;
        private System.Windows.Forms.Button Btncategorias;
        private System.Windows.Forms.Button Btnclientes;
        private System.Windows.Forms.Button Btninformes;
        private System.Windows.Forms.Button Btnfacturas;
        private System.Windows.Forms.Button Btnempleados;
        private System.Windows.Forms.Button Btnroles;
        private System.Windows.Forms.Button Btnseguridad;
        private System.Windows.Forms.Button Btnacercade;
        private System.Windows.Forms.Button Btnayuda;
        private System.Windows.Forms.Panel Pnkcontenedor;
    }
}