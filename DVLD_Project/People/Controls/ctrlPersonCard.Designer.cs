using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using FontAwesome.Sharp;

namespace DVLD_Project.People.Controls
{
    partial class ctrlPersonCard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.groupBox1 = new DVLD_Project.RoundedPanel();
            this.pbPersonImage = new DVLD_Project.RoundedPictureBox();
            this.lblName = new DVLD_Project.RoundedLabel();
            this.pictureBox1 = new DVLD_Project.RoundedIcon();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPersonId = new DVLD_Project.RoundedLabel();
            this.pictureBox2 = new DVLD_Project.RoundedIcon();
            this.label10 = new System.Windows.Forms.Label();
            this.lblNathionalNo = new DVLD_Project.RoundedLabel();
            this.llEditPerson = new System.Windows.Forms.LinkLabel();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.pictureBox10 = new DVLD_Project.RoundedIcon();
            this.label11 = new System.Windows.Forms.Label();
            this.lblDateOfBarth = new DVLD_Project.RoundedLabel();
            this.pictureBox6 = new DVLD_Project.RoundedIcon();
            this.label9 = new System.Windows.Forms.Label();
            this.lblGendor = new DVLD_Project.RoundedLabel();
            this.pictureBox9 = new DVLD_Project.RoundedIcon();
            this.label12 = new System.Windows.Forms.Label();
            this.lblPhone = new DVLD_Project.RoundedLabel();
            this.pictureBox4 = new DVLD_Project.RoundedIcon();
            this.label8 = new System.Windows.Forms.Label();
            this.lblEmail = new DVLD_Project.RoundedLabel();
            this.pictureBox8 = new DVLD_Project.RoundedIcon();
            this.label13 = new System.Windows.Forms.Label();
            this.lblCountry = new DVLD_Project.RoundedLabel();
            this.pictureBox3 = new DVLD_Project.RoundedIcon();
            this.label7 = new System.Windows.Forms.Label();
            this.lblAdresses = new DVLD_Project.RoundedLabel();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPersonImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(226)))), ((int)(((byte)(245)))));
            this.groupBox1.BorderSize = 1;
            this.groupBox1.Controls.Add(this.pbPersonImage);
            this.groupBox1.Controls.Add(this.lblName);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lblPersonId);
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.lblNathionalNo);
            this.groupBox1.Controls.Add(this.llEditPerson);
            this.groupBox1.Controls.Add(this.pnlDivider);
            this.groupBox1.Controls.Add(this.pictureBox10);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.lblDateOfBarth);
            this.groupBox1.Controls.Add(this.pictureBox6);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.lblGendor);
            this.groupBox1.Controls.Add(this.pictureBox9);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.lblPhone);
            this.groupBox1.Controls.Add(this.pictureBox4);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.lblEmail);
            this.groupBox1.Controls.Add(this.pictureBox8);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.lblCountry);
            this.groupBox1.Controls.Add(this.pictureBox3);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.lblAdresses);
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.groupBox1.HeaderText = "Person Information";
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Radius = 21;
            this.groupBox1.Size = new System.Drawing.Size(1155, 504);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.groupBox1_Paint);
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // pbPersonImage
            // 
            this.pbPersonImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.pbPersonImage.Image = global::DVLD_Project.Properties.Resources.Male_512;
            this.pbPersonImage.InitialImage = null;
            this.pbPersonImage.Location = new System.Drawing.Point(32, 57);
            this.pbPersonImage.Name = "pbPersonImage";
            this.pbPersonImage.Radius = 64;
            this.pbPersonImage.Size = new System.Drawing.Size(129, 129);
            this.pbPersonImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPersonImage.TabIndex = 31;
            this.pbPersonImage.TabStop = false;
            // 
            // lblName
            // 
            this.lblName.BackColor = System.Drawing.Color.White;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 20.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.Red;
            this.lblName.Location = new System.Drawing.Point(184, 67);
            this.lblName.Name = "lblName";
            this.lblName.Radius = 10;
            this.lblName.Size = new System.Drawing.Size(759, 48);
            this.lblName.TabIndex = 46;
            this.lblName.Text = "????";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackTint = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.pictureBox1.Glyph = "";
            this.pictureBox1.GlyphFont = "Segoe Fluent Icons";
            this.pictureBox1.Icon = FontAwesome.Sharp.IconChar.None;
            this.pictureBox1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(95)))), ((int)(((byte)(165)))));
            this.pictureBox1.Location = new System.Drawing.Point(186, 129);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Radius = 9;
            this.pictureBox1.Size = new System.Drawing.Size(37, 37);
            this.pictureBox1.TabIndex = 34;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.label2.Location = new System.Drawing.Point(230, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 39);
            this.label2.TabIndex = 3;
            this.label2.Text = "PERSON ID";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPersonId
            // 
            this.lblPersonId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblPersonId.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonId.ForeColor = System.Drawing.Color.OrangeRed;
            this.lblPersonId.Location = new System.Drawing.Point(315, 129);
            this.lblPersonId.Name = "lblPersonId";
            this.lblPersonId.Padding = new System.Windows.Forms.Padding(12, 1, 7, 1);
            this.lblPersonId.Radius = 9;
            this.lblPersonId.Size = new System.Drawing.Size(126, 37);
            this.lblPersonId.TabIndex = 33;
            this.lblPersonId.Text = "????";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackTint = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.pictureBox2.Glyph = "";
            this.pictureBox2.GlyphFont = "Segoe Fluent Icons";
            this.pictureBox2.Icon = FontAwesome.Sharp.IconChar.None;
            this.pictureBox2.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(95)))), ((int)(((byte)(165)))));
            this.pictureBox2.Location = new System.Drawing.Point(469, 129);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Radius = 9;
            this.pictureBox2.Size = new System.Drawing.Size(37, 37);
            this.pictureBox2.TabIndex = 37;
            this.pictureBox2.TabStop = false;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.label10.Location = new System.Drawing.Point(513, 128);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 39);
            this.label10.TabIndex = 20;
            this.label10.Text = "NATIONAL NO";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNathionalNo
            // 
            this.lblNathionalNo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.lblNathionalNo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNathionalNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(92)))));
            this.lblNathionalNo.Location = new System.Drawing.Point(616, 129);
            this.lblNathionalNo.Name = "lblNathionalNo";
            this.lblNathionalNo.Padding = new System.Windows.Forms.Padding(12, 1, 7, 1);
            this.lblNathionalNo.Radius = 9;
            this.lblNathionalNo.Size = new System.Drawing.Size(184, 37);
            this.lblNathionalNo.TabIndex = 45;
            this.lblNathionalNo.Text = "????";
            // 
            // llEditPerson
            // 
            this.llEditPerson.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.llEditPerson.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.llEditPerson.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.llEditPerson.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.llEditPerson.Location = new System.Drawing.Point(977, 71);
            this.llEditPerson.Name = "llEditPerson";
            this.llEditPerson.Size = new System.Drawing.Size(145, 39);
            this.llEditPerson.TabIndex = 32;
            this.llEditPerson.TabStop = true;
            this.llEditPerson.Text = "Edit Person  >";
            this.llEditPerson.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.llEditPerson.Visible = false;
            this.llEditPerson.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llEditPerson_LinkClicked);
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlDivider.Location = new System.Drawing.Point(32, 209);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(1090, 1);
            this.pnlDivider.TabIndex = 53;
            // 
            // pictureBox10
            // 
            this.pictureBox10.BackTint = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.pictureBox10.Glyph = "";
            this.pictureBox10.GlyphFont = "Segoe Fluent Icons";
            this.pictureBox10.Icon = FontAwesome.Sharp.IconChar.None;
            this.pictureBox10.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(95)))), ((int)(((byte)(165)))));
            this.pictureBox10.Location = new System.Drawing.Point(32, 237);
            this.pictureBox10.Name = "pictureBox10";
            this.pictureBox10.Radius = 14;
            this.pictureBox10.Size = new System.Drawing.Size(53, 53);
            this.pictureBox10.TabIndex = 49;
            this.pictureBox10.TabStop = false;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.label11.Location = new System.Drawing.Point(101, 232);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(437, 25);
            this.label11.TabIndex = 26;
            this.label11.Text = "DATE OF BIRTH";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDateOfBarth
            // 
            this.lblDateOfBarth.BackColor = System.Drawing.Color.White;
            this.lblDateOfBarth.Font = new System.Drawing.Font("Segoe UI", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateOfBarth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(92)))));
            this.lblDateOfBarth.Location = new System.Drawing.Point(101, 258);
            this.lblDateOfBarth.Name = "lblDateOfBarth";
            this.lblDateOfBarth.Radius = 10;
            this.lblDateOfBarth.Size = new System.Drawing.Size(448, 34);
            this.lblDateOfBarth.TabIndex = 52;
            this.lblDateOfBarth.Text = "????";
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackTint = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(241)))), ((int)(((byte)(251)))));
            this.pictureBox6.Glyph = "⚥";
            this.pictureBox6.GlyphFont = "Segoe UI Symbol";
            this.pictureBox6.Icon = FontAwesome.Sharp.IconChar.None;
            this.pictureBox6.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(95)))), ((int)(((byte)(165)))));
            this.pictureBox6.Location = new System.Drawing.Point(584, 237);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Radius = 14;
            this.pictureBox6.Size = new System.Drawing.Size(53, 53);
            this.pictureBox6.TabIndex = 40;
            this.pictureBox6.TabStop = false;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.label9.Location = new System.Drawing.Point(653, 232);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(437, 25);
            this.label9.TabIndex = 19;
            this.label9.Text = "GENDER";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGendor
            // 
            this.lblGendor.BackColor = System.Drawing.Color.White;
            this.lblGendor.Font = new System.Drawing.Font("Segoe UI", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGendor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(92)))));
            this.lblGendor.Location = new System.Drawing.Point(653, 258);
            this.lblGendor.Name = "lblGendor";
            this.lblGendor.Radius = 10;
            this.lblGendor.Size = new System.Drawing.Size(460, 34);
            this.lblGendor.TabIndex = 44;
            this.lblGendor.Text = "????";
            // 
            // pictureBox9
            // 
            this.pictureBox9.BackTint = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(245)))), ((int)(((byte)(238)))));
            this.pictureBox9.Glyph = "";
            this.pictureBox9.GlyphFont = "Segoe Fluent Icons";
            this.pictureBox9.Icon = FontAwesome.Sharp.IconChar.None;
            this.pictureBox9.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(86)))));
            this.pictureBox9.Location = new System.Drawing.Point(32, 324);
            this.pictureBox9.Name = "pictureBox9";
            this.pictureBox9.Radius = 14;
            this.pictureBox9.Size = new System.Drawing.Size(53, 53);
            this.pictureBox9.TabIndex = 48;
            this.pictureBox9.TabStop = false;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.label12.Location = new System.Drawing.Point(101, 320);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(437, 25);
            this.label12.TabIndex = 27;
            this.label12.Text = "PHONE";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPhone
            // 
            this.lblPhone.BackColor = System.Drawing.Color.White;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(92)))));
            this.lblPhone.Location = new System.Drawing.Point(101, 345);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Radius = 10;
            this.lblPhone.Size = new System.Drawing.Size(448, 34);
            this.lblPhone.TabIndex = 51;
            this.lblPhone.Text = "????";
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackTint = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(245)))), ((int)(((byte)(238)))));
            this.pictureBox4.Glyph = "";
            this.pictureBox4.GlyphFont = "Segoe Fluent Icons";
            this.pictureBox4.Icon = FontAwesome.Sharp.IconChar.None;
            this.pictureBox4.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(86)))));
            this.pictureBox4.Location = new System.Drawing.Point(584, 324);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Radius = 14;
            this.pictureBox4.Size = new System.Drawing.Size(53, 53);
            this.pictureBox4.TabIndex = 39;
            this.pictureBox4.TabStop = false;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.label8.Location = new System.Drawing.Point(653, 320);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(437, 25);
            this.label8.TabIndex = 18;
            this.label8.Text = "EMAIL";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEmail
            // 
            this.lblEmail.BackColor = System.Drawing.Color.White;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(92)))));
            this.lblEmail.Location = new System.Drawing.Point(653, 345);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Radius = 10;
            this.lblEmail.Size = new System.Drawing.Size(460, 34);
            this.lblEmail.TabIndex = 43;
            this.lblEmail.Text = "????";
            // 
            // pictureBox8
            // 
            this.pictureBox8.BackTint = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.pictureBox8.Glyph = "";
            this.pictureBox8.GlyphFont = "Segoe Fluent Icons";
            this.pictureBox8.Icon = FontAwesome.Sharp.IconChar.None;
            this.pictureBox8.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.pictureBox8.Location = new System.Drawing.Point(32, 412);
            this.pictureBox8.Name = "pictureBox8";
            this.pictureBox8.Radius = 14;
            this.pictureBox8.Size = new System.Drawing.Size(53, 53);
            this.pictureBox8.TabIndex = 47;
            this.pictureBox8.TabStop = false;
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.label13.Location = new System.Drawing.Point(101, 407);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(437, 25);
            this.label13.TabIndex = 28;
            this.label13.Text = "COUNTRY";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCountry
            // 
            this.lblCountry.BackColor = System.Drawing.Color.White;
            this.lblCountry.Font = new System.Drawing.Font("Segoe UI", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(92)))));
            this.lblCountry.Location = new System.Drawing.Point(101, 432);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Radius = 10;
            this.lblCountry.Size = new System.Drawing.Size(448, 34);
            this.lblCountry.TabIndex = 50;
            this.lblCountry.Text = "????";
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackTint = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.pictureBox3.Glyph = "";
            this.pictureBox3.GlyphFont = "Segoe Fluent Icons";
            this.pictureBox3.Icon = FontAwesome.Sharp.IconChar.None;
            this.pictureBox3.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.pictureBox3.Location = new System.Drawing.Point(584, 412);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Radius = 14;
            this.pictureBox3.Size = new System.Drawing.Size(53, 53);
            this.pictureBox3.TabIndex = 38;
            this.pictureBox3.TabStop = false;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.label7.Location = new System.Drawing.Point(653, 407);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(437, 25);
            this.label7.TabIndex = 17;
            this.label7.Text = "ADDRESS";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAdresses
            // 
            this.lblAdresses.BackColor = System.Drawing.Color.White;
            this.lblAdresses.Font = new System.Drawing.Font("Segoe UI", 14.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdresses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(42)))), ((int)(((byte)(92)))));
            this.lblAdresses.Location = new System.Drawing.Point(653, 432);
            this.lblAdresses.Name = "lblAdresses";
            this.lblAdresses.Radius = 10;
            this.lblAdresses.Size = new System.Drawing.Size(460, 34);
            this.lblAdresses.TabIndex = 42;
            this.lblAdresses.Text = "????";
            // 
            // ctrlPersonCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Name = "ctrlPersonCard";
            this.Size = new System.Drawing.Size(1162, 511);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbPersonImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DVLD_Project.RoundedPanel groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.LinkLabel llEditPerson;
        private System.Windows.Forms.Panel pnlDivider;
        private DVLD_Project.RoundedPictureBox pbPersonImage;
        private DVLD_Project.RoundedLabel lblPersonId;
        private DVLD_Project.RoundedIcon pictureBox1;
        private DVLD_Project.RoundedIcon pictureBox6;
        private DVLD_Project.RoundedIcon pictureBox4;
        private DVLD_Project.RoundedIcon pictureBox3;
        private DVLD_Project.RoundedIcon pictureBox2;
        private DVLD_Project.RoundedLabel lblName;
        private DVLD_Project.RoundedLabel lblNathionalNo;
        private DVLD_Project.RoundedLabel lblGendor;
        private DVLD_Project.RoundedLabel lblEmail;
        private DVLD_Project.RoundedLabel lblAdresses;
        private DVLD_Project.RoundedLabel lblDateOfBarth;
        private DVLD_Project.RoundedLabel lblPhone;
        private DVLD_Project.RoundedLabel lblCountry;
        private DVLD_Project.RoundedIcon pictureBox10;
        private DVLD_Project.RoundedIcon pictureBox9;
        private DVLD_Project.RoundedIcon pictureBox8;
    }
}

// ===== الكنترولات الدائرية (في نفس الملف) =====
namespace DVLD_Project
{
    internal static class RoundHelper
    {
        public static GraphicsPath Path(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            if (radius <= 0) { p.AddRectangle(r); return p; }

            int d = radius * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;

            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    public class RoundedPanel : Panel
    {
        int _radius = 18, _borderSize = 0;
        Color _borderColor = Color.Transparent;
        string _headerText = "";

        public int Radius { get { return _radius; } set { _radius = value; Invalidate(); } }
        public int BorderSize { get { return _borderSize; } set { _borderSize = value; Invalidate(); } }
        public Color BorderColor { get { return _borderColor; } set { _borderColor = value; Invalidate(); } }
        public string HeaderText { get { return _headerText; } set { _headerText = value; Invalidate(); } }

        public RoundedPanel() { DoubleBuffered = true; ResizeRedraw = true; }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = RoundHelper.Path(rect, _radius))
            using (SolidBrush brush = new SolidBrush(BackColor))
            {
                e.Graphics.FillPath(brush, path);

                if (_borderSize > 0)
                    using (Pen pen = new Pen(_borderColor, _borderSize))
                        e.Graphics.DrawPath(pen, path);
            }

            if (!string.IsNullOrEmpty(_headerText))
            {
                using (SolidBrush bar = new SolidBrush(Color.FromArgb(37, 99, 235)))
                    e.Graphics.FillRectangle(bar, 20, 14, 4, 26);

                using (Font f = new Font("Segoe UI Semibold", 13.5F))
                    TextRenderer.DrawText(e.Graphics, _headerText, f, new Rectangle(32, 11, Width - 44, 32),
                        Color.FromArgb(15, 42, 92), BackColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }
    }

    public class RoundedLabel : Label
    {
        int _radius = 10;
        public int Radius { get { return _radius; } set { _radius = value; Invalidate(); } }

        public RoundedLabel()
        {
            DoubleBuffered = true;
            AutoSize = false;
            ForeColor = Color.FromArgb(15, 42, 92);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = RoundHelper.Path(new Rectangle(0, 0, Width - 1, Height - 1), _radius))
            using (SolidBrush brush = new SolidBrush(BackColor))
                e.Graphics.FillPath(brush, path);

            Rectangle textRect = new Rectangle(Padding.Left, Padding.Top,
                Width - Padding.Horizontal, Height - Padding.Vertical);

            TextRenderer.DrawText(e.Graphics, Text, Font, textRect, ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
        }
    }

    public class RoundedPictureBox : PictureBox
    {
        int _radius = 16;
        public int Radius { get { return _radius; } set { _radius = value; Invalidate(); } }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (GraphicsPath path = RoundHelper.Path(new Rectangle(0, 0, Width - 1, Height - 1), _radius))
            using (SolidBrush brush = new SolidBrush(BackColor))
                e.Graphics.FillPath(brush, path);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = RoundHelper.Path(new Rectangle(0, 0, Width - 1, Height - 1), _radius))
            {
                e.Graphics.SetClip(path);
                base.OnPaint(e);
            }
        }
    }

    // صورة Bitmap من رمز Segoe Fluent Icons (لعناصر القوائم وغيرها مما يحتاج Image).
    public static class FluentIcon
    {
        static string _font;

        internal static string FontName()
        {
            if (_font == null)
                using (Font f = new Font("Segoe Fluent Icons", 10f))
                    _font = f.Name == "Segoe Fluent Icons" ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";
            return _font;
        }

        public static Bitmap Get(string glyph, int size, Color color)
        {
            Bitmap bmp = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Font f = new Font(FontName(), size * 0.8f, GraphicsUnit.Pixel))
            using (SolidBrush b = new SolidBrush(color))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                g.DrawString(glyph, f, b, new RectangleF(0, 0, size, size), sf);
            }
            return bmp;
        }
    }

    // رسم موحّد لشريط القوائم وقوائمه المنسدلة.
    public class ModernMenuRenderer : ToolStripProfessionalRenderer
    {
        static readonly Color Navy = Color.FromArgb(15, 42, 92);
        static readonly Color Gray = Color.FromArgb(100, 116, 139);
        static readonly Color Hover = Color.FromArgb(230, 241, 251);
        static readonly Color Line = Color.FromArgb(226, 232, 240);

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.Clear(Color.White);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            Rectangle r = new Rectangle(Point.Empty, e.ToolStrip.Size);
            using (Pen pen = new Pen(Line))
            {
                if (e.ToolStrip is ToolStripDropDown)
                    e.Graphics.DrawRectangle(pen, 0, 0, r.Width - 1, r.Height - 1);
                else
                    e.Graphics.DrawLine(pen, 0, r.Height - 1, r.Width, r.Height - 1);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            ToolStripMenuItem item = e.Item as ToolStripMenuItem;
            bool open = item != null && item.DropDown.Visible;
            if (!e.Item.Enabled || !(e.Item.Selected || open)) return;

            Rectangle r = new Rectangle(3, 2, e.Item.Width - 7, e.Item.Height - 4);
            int d = 12;
            SmoothingMode old = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = new GraphicsPath())
            using (SolidBrush brush = new SolidBrush(Hover))
            {
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                e.Graphics.FillPath(brush, path);
            }
            e.Graphics.SmoothingMode = old;
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Navy : Gray;
        if (e.ToolStrip is ToolStripDropDown)
        {
            // الحشو يرفع النص عن منتصف العنصر، فنوسّطه مع الأيقونة.
            Rectangle r = e.TextRectangle;
            e.TextRectangle = new Rectangle(r.X, 0, r.Width, e.Item.Height);
            e.TextFormat |= TextFormatFlags.VerticalCenter;
        }
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = Gray;
            base.OnRenderArrow(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (Pen pen = new Pen(Line))
                e.Graphics.DrawLine(pen, 14, e.Item.Height / 2, e.Item.Width - 14, e.Item.Height / 2);
        }
    }

    // ألوان وحواف موحّدة لعناصر الإدخال.
    internal static class InputTheme
    {
        public static readonly Color Border = Color.FromArgb(203, 213, 225);
        public static readonly Color Hover = Color.FromArgb(148, 163, 184);
        public static readonly Color Focus = Color.FromArgb(37, 99, 235);
        public static readonly Color Text = Color.FromArgb(30, 41, 59);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);
        public static readonly Color Disabled = Color.FromArgb(241, 245, 249);

        public static Color BorderFor(bool focused, bool hot) { return focused ? Focus : (hot ? Hover : Border); }

        // يرسم صندوقاً دائرياً بإطار؛ الإطار أعرض عند التركيز.
        public static void DrawBox(Graphics g, Size size, int radius, Color outer, Color fill, Color border, bool focused)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(outer);
            using (GraphicsPath p = RoundHelper.Path(new Rectangle(0, 0, size.Width - 1, size.Height - 1), radius))
            using (SolidBrush b = new SolidBrush(fill))
                g.FillPath(b, p);
            Rectangle r = focused ? new Rectangle(1, 1, size.Width - 3, size.Height - 3) : new Rectangle(0, 0, size.Width - 1, size.Height - 1);
            using (GraphicsPath p = RoundHelper.Path(r, radius))
            using (Pen pen = new Pen(border, focused ? 2f : 1f))
                g.DrawPath(pen, p);
        }

        public static void DrawGlyph(Graphics g, string glyph, Rectangle r, Color color)
        {
            using (Font f = new Font(FluentIcon.FontName(), 10f))
                TextRenderer.DrawText(g, glyph, f, r, color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        public static Color OuterColor(Control c)
        {
            return c.Parent != null ? c.Parent.BackColor : c.BackColor;
        }
    }

    // TextBox بحواف دائرية وحشوة داخلية وإطار يتلوّن عند التركيز. يبقى TextBox عادياً للكود.
    public class ModernTextBox : TextBox
    {
        const int WM_NCCALCSIZE = 0x83, WM_NCPAINT = 0x85;

        [StructLayout(LayoutKind.Sequential)]
        struct RECT { public int Left, Top, Right, Bottom; }

        [DllImport("user32.dll")] static extern IntPtr GetWindowDC(IntPtr hWnd);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [DllImport("user32.dll")] static extern bool RedrawWindow(IntPtr hWnd, IntPtr rect, IntPtr rgn, uint flags);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hWnd, out RECT r);

        int _radius = 8, _padX = 10;
        bool _hot;

        public int Radius { get { return _radius; } set { _radius = value; RedrawFrame(); } }
        public int TextPadding { get { return _padX; } set { _padX = value; RefreshFrame(); } }

        public ModernTextBox()
        {
            BorderStyle = BorderStyle.None;
            AutoSize = false;
            ForeColor = InputTheme.Text;
            Size = new Size(200, 36);
        }

        int LineHeight { get { return TextRenderer.MeasureText("Ag", Font).Height; } }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCCALCSIZE)
            {
                base.WndProc(ref m);
                RECT r = (RECT)Marshal.PtrToStructure(m.LParam, typeof(RECT));
                int h = r.Bottom - r.Top;
                int top, bottom;
                if (Multiline) { top = 7; bottom = 7; }
                else
                {
                    top = Math.Max(2, (h - LineHeight) / 2);
                    bottom = Math.Max(2, h - LineHeight - top);
                }
                r.Left += _padX; r.Right -= _padX; r.Top += top; r.Bottom -= bottom;
                Marshal.StructureToPtr(r, m.LParam, false);
                return;
            }
            base.WndProc(ref m);
            if (m.Msg == WM_NCPAINT) PaintFrame();
        }

        void PaintFrame()
        {
            if (!IsHandleCreated) return;
            RECT wr;
            GetWindowRect(Handle, out wr);
            Point o = PointToScreen(Point.Empty);
            Rectangle client = new Rectangle(o.X - wr.Left, o.Y - wr.Top, ClientSize.Width, ClientSize.Height);

            IntPtr dc = GetWindowDC(Handle);
            if (dc == IntPtr.Zero) return;
            try
            {
                using (Graphics g = Graphics.FromHdc(dc))
                using (Region rg = new Region(new Rectangle(0, 0, Width, Height)))
                {
                    rg.Exclude(client);
                    g.Clip = rg;
                    Color fill = Enabled ? BackColor : SystemColors.Control;
                    InputTheme.DrawBox(g, Size, _radius, InputTheme.OuterColor(this), fill,
                        InputTheme.BorderFor(Focused, _hot), Focused);
                }
            }
            finally { ReleaseDC(Handle, dc); }
        }

        void RefreshFrame()
        {
            // SWP_FRAMECHANGED | NOMOVE | NOSIZE | NOZORDER | NOACTIVATE
            if (IsHandleCreated) SetWindowPos(Handle, IntPtr.Zero, 0, 0, 0, 0, 0x0020 | 0x0002 | 0x0001 | 0x0004 | 0x0010);
        }

        void RedrawFrame()
        {
            // RDW_FRAME | RDW_INVALIDATE
            if (IsHandleCreated) RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero, 0x0400 | 0x0001);
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); RefreshFrame(); }
        protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); RefreshFrame(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); RefreshFrame(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); RedrawFrame(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); RedrawFrame(); }
        protected override void OnMouseEnter(EventArgs e) { _hot = true; base.OnMouseEnter(e); RedrawFrame(); }
        protected override void OnMouseLeave(EventArgs e) { _hot = false; base.OnMouseLeave(e); RedrawFrame(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); RedrawFrame(); }
        protected override void OnBackColorChanged(EventArgs e) { base.OnBackColorChanged(e); RedrawFrame(); }
        protected override void OnParentBackColorChanged(EventArgs e) { base.OnParentBackColorChanged(e); RedrawFrame(); }
    }

    // ComboBox بنفس شكل ModernTextBox: حواف دائرية، سهم Fluent، وقائمة منسدلة بتحديد أزرق فاتح.
    public class ModernComboBox : ComboBox
    {
        int _radius = 8;
        bool _hot;

        public int Radius { get { return _radius; } set { _radius = value; Invalidate(); } }

        public ModernComboBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            BackColor = Color.White;
            ForeColor = InputTheme.Text;
            ItemHeight = 30;
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0x000F) PaintBox(); // WM_PAINT
        }

        void PaintBox()
        {
            using (Graphics g = Graphics.FromHwnd(Handle))
            {
                bool focused = Focused || DroppedDown;
                InputTheme.DrawBox(g, ClientSize, _radius, InputTheme.OuterColor(this),
                    Enabled ? BackColor : InputTheme.Disabled, InputTheme.BorderFor(focused, _hot), focused);

                string text = SelectedIndex >= 0 ? GetItemText(SelectedItem) : Text;
                Rectangle tr = new Rectangle(10, 0, ClientSize.Width - 44, ClientSize.Height);
                TextRenderer.DrawText(g, text, Font, tr, Enabled ? ForeColor : InputTheme.Muted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                InputTheme.DrawGlyph(g, "", new Rectangle(ClientSize.Width - 34, 0, 24, ClientSize.Height), InputTheme.Muted);
            }
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || (e.State & DrawItemState.ComboBoxEdit) != 0) return; // الحقل نفسه يُرسم في PaintBox
            bool sel = (e.State & DrawItemState.Selected) != 0;
            using (SolidBrush b = new SolidBrush(sel ? Color.FromArgb(219, 234, 254) : Color.White))
                e.Graphics.FillRectangle(b, e.Bounds);
            Rectangle r = new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 12, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, r,
                sel ? Color.FromArgb(15, 42, 92) : ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        protected override void OnMouseEnter(EventArgs e) { _hot = true; base.OnMouseEnter(e); Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { _hot = false; base.OnMouseLeave(e); Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnDropDown(EventArgs e) { base.OnDropDown(e); Invalidate(); }
        protected override void OnDropDownClosed(EventArgs e) { base.OnDropDownClosed(e); Invalidate(); }
        protected override void OnSelectedIndexChanged(EventArgs e) { base.OnSelectedIndexChanged(e); Invalidate(); }
    }

    // DateTimePicker بنفس الشكل. ارتفاع الـ DateTimePicker يتبع خطه (Font)، لذلك Font يحدد الارتفاع
    // بينما يُكتب التاريخ بـ TextFont.
    public class ModernDatePicker : DateTimePicker
    {
        int _radius = 8;
        bool _hot;
        Font _textFont = new Font("Segoe UI", 11.25F);

        public int Radius { get { return _radius; } set { _radius = value; Invalidate(); } }
        public Font TextFont { get { return _textFont; } set { _textFont = value; Invalidate(); } }

        // إزالة إطار Windows ثلاثي الأبعاد حتى يظهر الإطار الدائري فقط.
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle &= ~0x200;      // WS_EX_CLIENTEDGE
                cp.Style &= ~0x00800000;   // WS_BORDER
                return cp;
            }
        }

        [DllImport("user32.dll")] static extern IntPtr GetWindowDC(IntPtr hWnd);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0x000F || m.Msg == 0x0085) PaintBox(); // WM_PAINT / WM_NCPAINT
        }

        // نرسم على كامل النافذة (مع إطارها) حتى لا يظهر الإطار الأصلي.
        void PaintBox()
        {
            if (!IsHandleCreated) return;
            IntPtr dc = GetWindowDC(Handle);
            if (dc == IntPtr.Zero) return;
            try
            {
                using (Graphics g = Graphics.FromHdc(dc))
                {
                    Size sz = Size;
                    bool focused = Focused;
                    InputTheme.DrawBox(g, sz, _radius, InputTheme.OuterColor(this),
                        Enabled ? Color.White : InputTheme.Disabled, InputTheme.BorderFor(focused, _hot), focused);
                    Rectangle tr = new Rectangle(10, 0, sz.Width - 44, sz.Height);
                    TextRenderer.DrawText(g, Text, _textFont, tr, Enabled ? InputTheme.Text : InputTheme.Muted,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                    InputTheme.DrawGlyph(g, "", new Rectangle(sz.Width - 34, 0, 24, sz.Height), InputTheme.Muted);
                }
            }
            finally { ReleaseDC(Handle, dc); }
        }

        protected override void OnMouseEnter(EventArgs e) { _hot = true; base.OnMouseEnter(e); Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { _hot = false; base.OnMouseLeave(e); Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
        protected override void OnValueChanged(EventArgs e) { base.OnValueChanged(e); Invalidate(); }
        protected override void OnCloseUp(EventArgs e) { base.OnCloseUp(e); Invalidate(); }
    }

    // TabControl يعرض التبويبات كخطوات مرقّمة (1، 2...) والصفحات بلا إطار وبخلفية الفورم.
    public class ModernTabControl : TabControl
    {
        const int HeaderGap = 12;
        static readonly Font TabFont = new Font("Segoe UI Semibold", 11.25F);
        static readonly Font NumFont = new Font("Segoe UI Semibold", 10F);

        bool _showNumbers = true;
        // false: تبويبات عادية بدون دوائر الترقيم (للتبويبات التي ليست خطوات).
        public bool ShowNumbers { get { return _showNumbers; } set { _showNumbers = value; Invalidate(); } }

        public ModernTabControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(220, 48);
        }

        public override Rectangle DisplayRectangle
        {
            get
            {
                int top = ItemSize.Height + HeaderGap;
                return new Rectangle(0, top, Width, Math.Max(0, Height - top));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(InputTheme.OuterColor(this));

            for (int i = 0; i < TabCount; i++)
            {
                Rectangle r = GetTabRect(i);
                r = new Rectangle(r.X + 2, 2, r.Width - 8, ItemSize.Height - 4);
                bool sel = i == SelectedIndex;

                if (sel)
                {
                    using (GraphicsPath p = RoundHelper.Path(r, 12))
                    using (SolidBrush b = new SolidBrush(Color.White))
                    using (Pen pen = new Pen(Color.FromArgb(214, 226, 245)))
                    {
                        g.FillPath(b, p);
                        g.DrawPath(pen, p);
                    }
                }

                if (!_showNumbers)
                {
                    TextRenderer.DrawText(g, TabPages[i].Text, TabFont, r,
                        sel ? Color.FromArgb(15, 42, 92) : InputTheme.Muted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                    continue;
                }

                Rectangle c = new Rectangle(r.X + 14, r.Y + (r.Height - 26) / 2, 26, 26);
                using (SolidBrush b = new SolidBrush(sel ? InputTheme.Focus : Color.FromArgb(226, 232, 240)))
                    g.FillEllipse(b, c);
                TextRenderer.DrawText(g, (i + 1).ToString(), NumFont, c, sel ? Color.White : InputTheme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                Rectangle tr = new Rectangle(c.Right + 10, r.Y, r.Right - c.Right - 14, r.Height);
                TextRenderer.DrawText(g, TabPages[i].Text, TabFont, tr,
                    sel ? Color.FromArgb(15, 42, 92) : InputTheme.Muted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }
        }

        protected override void OnSelectedIndexChanged(EventArgs e) { base.OnSelectedIndexChanged(e); Invalidate(); }
    }

    // جدول بتحديث سلس (DoubleBuffered) وتظليل الصف تحت الماوس. كل التنسيق الباقي من الـ Designer.
    public class ModernGrid : DataGridView
    {
        int _hoverRow = -1;
        Color _hoverBackColor = Color.FromArgb(239, 246, 255);

        public Color HoverBackColor { get { return _hoverBackColor; } set { _hoverBackColor = value; } }

        public ModernGrid() { DoubleBuffered = true; }

        void RefreshRow(int row) { if (row >= 0 && row < RowCount) InvalidateRow(row); }

        protected override void OnCellMouseEnter(DataGridViewCellEventArgs e)
        {
            base.OnCellMouseEnter(e);
            if (e.RowIndex == _hoverRow) return;
            int old = _hoverRow;
            _hoverRow = e.RowIndex;
            RefreshRow(old);
            RefreshRow(_hoverRow);
        }

        protected override void OnMouseLeave(System.EventArgs e)
        {
            base.OnMouseLeave(e);
            int old = _hoverRow;
            _hoverRow = -1;
            RefreshRow(old);
        }

        protected override void OnCellFormatting(DataGridViewCellFormattingEventArgs e)
        {
            base.OnCellFormatting(e);
            if (e.RowIndex >= 0 && e.RowIndex == _hoverRow)
                e.CellStyle.BackColor = _hoverBackColor;
        }
    }

    // زر بزوايا مستديرة: لون عند المرور (HoverColor) وعند الضغط (PressColor)، والأيقونة والنص في المنتصف.
    public class RoundedButton : IconButton
    {
        int _radius = 10, _borderSize = 0;
        Color _hoverColor = Color.FromArgb(29, 78, 216);
        Color _pressColor = Color.FromArgb(30, 64, 175);
        Color _borderColor = Color.Transparent;
        bool _hover, _pressed;

        public int Radius { get { return _radius; } set { _radius = value; Invalidate(); } }
        public int BorderSize { get { return _borderSize; } set { _borderSize = value; Invalidate(); } }
        public Color BorderColor { get { return _borderColor; } set { _borderColor = value; Invalidate(); } }
        public Color HoverColor { get { return _hoverColor; } set { _hoverColor = value; Invalidate(); } }
        public Color PressColor { get { return _pressColor; } set { _pressColor = value; Invalidate(); } }

        // الأيقونة بعد النص (مثل زر Next →).
        bool _iconAfterText;
        public bool IconAfterText { get { return _iconAfterText; } set { _iconAfterText = value; Invalidate(); } }

        protected override void OnEnabledChanged(System.EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(System.EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(System.EventArgs e) { _hover = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _pressed = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fill = !Enabled ? Color.FromArgb(226, 232, 240)
                       : _pressed ? _pressColor : (_hover ? _hoverColor : BackColor);
            Color textColor = Enabled ? ForeColor : Color.FromArgb(148, 163, 184);
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = RoundHelper.Path(rect, _radius))
            {
                using (SolidBrush b = new SolidBrush(fill)) g.FillPath(b, path);
                if (_borderSize > 0)
                    using (Pen p = new Pen(_borderColor, _borderSize)) g.DrawPath(p, path);
            }

            Size textSize = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding);
            int gap = (Image != null && Text.Length > 0) ? 10 : 0;
            int imgW = Image != null ? Image.Width : 0;
            int x = (Width - (imgW + gap + textSize.Width)) / 2;
            int textX = IconAfterText ? x : x + imgW + gap;
            int imgX = IconAfterText ? x + textSize.Width + gap : x;

            if (Image != null)
            {
                if (Enabled)
                    g.DrawImage(Image, imgX, (Height - Image.Height) / 2, Image.Width, Image.Height);
                else
                    ControlPaint.DrawImageDisabled(g, Image, imgX, (Height - Image.Height) / 2, fill);
            }

            TextRenderer.DrawText(g, Text, Font, new Point(textX, (Height - textSize.Height) / 2),
                textColor, TextFormatFlags.NoPadding);

            if (Focused && ShowFocusCues)
                using (Pen fp = new Pen(Color.FromArgb(147, 197, 253), 2))
                using (GraphicsPath fpath = RoundHelper.Path(new Rectangle(2, 2, Width - 5, Height - 5), _radius - 2))
                    g.DrawPath(fp, fpath);
        }
    }

    // الأيقونة: مربع بزوايا مستديرة بخلفية فاتحة (BackTint) ورمز ملوّن (IconColor).
    // الرمز: Glyph من خط أيقونات Windows (Segoe Fluent Icons) إن وُجد، وإلا رمز FontAwesome من Icon.
    // إذا تُرك BackTint فارغاً يُرسم التدرج الأزرق القديم.
    public class RoundedIcon : PictureBox
    {
        IconChar _icon = IconChar.None;
        int _radius = 10;
        Color _backTint = Color.Empty;
        Color _iconColor = Color.White;
        string _glyph = "";
        string _glyphFont = "Segoe Fluent Icons";

        public IconChar Icon { get { return _icon; } set { _icon = value; Invalidate(); } }
        public int Radius { get { return _radius; } set { _radius = value; Invalidate(); } }
        public Color BackTint { get { return _backTint; } set { _backTint = value; Invalidate(); } }
        public Color IconColor { get { return _iconColor; } set { _iconColor = value; Invalidate(); } }
        public string Glyph { get { return _glyph; } set { _glyph = value ?? ""; Invalidate(); } }
        public string GlyphFont { get { return _glyphFont; } set { _glyphFont = value; Invalidate(); } }

        // Segoe Fluent Icons موجود في Windows 11 فقط؛ في Windows 10 نستخدم Segoe MDL2 Assets (نفس الرموز).
        static string ResolveFont(string name)
        {
            using (Font f = new Font(name, 10f))
                if (f.Name == name) return name;
            return name == "Segoe Fluent Icons" ? "Segoe MDL2 Assets" : name;
        }

        public RoundedIcon() { DoubleBuffered = true; }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = RoundHelper.Path(rect, _radius))
            {
                if (_backTint.IsEmpty)
                {
                    using (LinearGradientBrush br = new LinearGradientBrush(rect,
                        Color.FromArgb(37, 99, 235), Color.FromArgb(15, 42, 92), 45f))
                        e.Graphics.FillPath(br, path);
                }
                else
                {
                    using (SolidBrush br = new SolidBrush(_backTint))
                        e.Graphics.FillPath(br, path);
                }
            }

            if (_glyph.Length > 0)
            {
                using (Font gf = new Font(ResolveFont(_glyphFont), Height * 0.46f, GraphicsUnit.Pixel))
                    TextRenderer.DrawText(e.Graphics, _glyph, gf, new Rectangle(0, 0, Width, Height), _iconColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            }
            else if (_icon != IconChar.None)
            {
                int size = (int)(Height * 0.52);
                if (size > 0)
                {
                    using (Bitmap bmp = _icon.ToBitmap(IconFont.Auto, size, _iconColor))
                    {
                        e.Graphics.DrawImage(bmp, (Width - bmp.Width) / 2, (Height - bmp.Height) / 2);
                    }
                }
            }
        }
    }
}
