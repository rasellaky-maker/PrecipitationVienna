namespace Wetter_WinForms
{
    partial class FormWetter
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormWetter));
            timerZeit = new System.Windows.Forms.Timer(components);
            tabControlDaten = new TabControl();
            tabPageTextInfo = new TabPage();
            richTextBox3HuInfo = new RichTextBox();
            tabPageDataTabelle = new TabPage();
            dataGridViewInfo = new DataGridView();
            tabPageEinstelungen = new TabPage();
            labelLand = new Label();
            comboBoxLand = new ComboBox();
            labelStadt = new Label();
            comboBoxStadt = new ComboBox();
            groupBoxAlgemeineInfo = new GroupBox();
            labelDatum = new Label();
            textBoxMainInfo = new TextBox();
            labelDatumUhrzeit = new Label();
            tabControlDaten.SuspendLayout();
            tabPageTextInfo.SuspendLayout();
            tabPageDataTabelle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInfo).BeginInit();
            tabPageEinstelungen.SuspendLayout();
            groupBoxAlgemeineInfo.SuspendLayout();
            SuspendLayout();
            // 
            // timerZeit
            // 
            timerZeit.Tick += timerZeit_Tick;
            // 
            // tabControlDaten
            // 
            tabControlDaten.Alignment = TabAlignment.Bottom;
            tabControlDaten.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControlDaten.Controls.Add(tabPageTextInfo);
            tabControlDaten.Controls.Add(tabPageDataTabelle);
            tabControlDaten.Controls.Add(tabPageEinstelungen);
            tabControlDaten.Location = new Point(0, 78);
            tabControlDaten.Multiline = true;
            tabControlDaten.Name = "tabControlDaten";
            tabControlDaten.SelectedIndex = 0;
            tabControlDaten.Size = new Size(546, 372);
            tabControlDaten.TabIndex = 3;
            // 
            // tabPageTextInfo
            // 
            tabPageTextInfo.Controls.Add(richTextBox3HuInfo);
            tabPageTextInfo.Location = new Point(4, 4);
            tabPageTextInfo.Name = "tabPageTextInfo";
            tabPageTextInfo.Padding = new Padding(3);
            tabPageTextInfo.Size = new Size(538, 344);
            tabPageTextInfo.TabIndex = 0;
            tabPageTextInfo.Text = "Text Daten";
            tabPageTextInfo.UseVisualStyleBackColor = true;
            // 
            // richTextBox3HuInfo
            // 
            richTextBox3HuInfo.BackColor = SystemColors.Control;
            richTextBox3HuInfo.Dock = DockStyle.Fill;
            richTextBox3HuInfo.Location = new Point(3, 3);
            richTextBox3HuInfo.Name = "richTextBox3HuInfo";
            richTextBox3HuInfo.Size = new Size(532, 338);
            richTextBox3HuInfo.TabIndex = 5;
            richTextBox3HuInfo.Text = "";
            // 
            // tabPageDataTabelle
            // 
            tabPageDataTabelle.Controls.Add(dataGridViewInfo);
            tabPageDataTabelle.Location = new Point(4, 4);
            tabPageDataTabelle.Name = "tabPageDataTabelle";
            tabPageDataTabelle.Padding = new Padding(3);
            tabPageDataTabelle.Size = new Size(538, 344);
            tabPageDataTabelle.TabIndex = 1;
            tabPageDataTabelle.Text = "Tabelle";
            tabPageDataTabelle.UseVisualStyleBackColor = true;
            // 
            // dataGridViewInfo
            // 
            dataGridViewCellStyle1.BackColor = Color.LightSkyBlue;
            dataGridViewCellStyle1.SelectionBackColor = Color.Navy;
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewInfo.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInfo.Dock = DockStyle.Fill;
            dataGridViewInfo.ImeMode = ImeMode.NoControl;
            dataGridViewInfo.Location = new Point(3, 3);
            dataGridViewInfo.Name = "dataGridViewInfo";
            dataGridViewInfo.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.GradientActiveCaption;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridViewInfo.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewInfo.Size = new Size(532, 338);
            dataGridViewInfo.TabIndex = 0;
            // 
            // tabPageEinstelungen
            // 
            tabPageEinstelungen.Controls.Add(labelLand);
            tabPageEinstelungen.Controls.Add(comboBoxLand);
            tabPageEinstelungen.Controls.Add(labelStadt);
            tabPageEinstelungen.Controls.Add(comboBoxStadt);
            tabPageEinstelungen.Location = new Point(4, 4);
            tabPageEinstelungen.Name = "tabPageEinstelungen";
            tabPageEinstelungen.Padding = new Padding(3);
            tabPageEinstelungen.Size = new Size(538, 344);
            tabPageEinstelungen.TabIndex = 2;
            tabPageEinstelungen.Text = "Einstelungen";
            tabPageEinstelungen.UseVisualStyleBackColor = true;
            // 
            // labelLand
            // 
            labelLand.AutoSize = true;
            labelLand.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelLand.Location = new Point(58, 46);
            labelLand.Name = "labelLand";
            labelLand.Size = new Size(44, 20);
            labelLand.TabIndex = 3;
            labelLand.Text = "Land:";
            // 
            // comboBoxLand
            // 
            comboBoxLand.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxLand.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            comboBoxLand.FormattingEnabled = true;
            comboBoxLand.Location = new Point(108, 43);
            comboBoxLand.Name = "comboBoxLand";
            comboBoxLand.Size = new Size(121, 28);
            comboBoxLand.TabIndex = 2;
            comboBoxLand.SelectedIndexChanged += comboBoxLand_SelectedIndexChanged;
            // 
            // labelStadt
            // 
            labelStadt.AutoSize = true;
            labelStadt.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelStadt.Location = new Point(55, 80);
            labelStadt.Name = "labelStadt";
            labelStadt.Size = new Size(47, 20);
            labelStadt.TabIndex = 1;
            labelStadt.Text = "Stadt:";
            // 
            // comboBoxStadt
            // 
            comboBoxStadt.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStadt.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            comboBoxStadt.FormattingEnabled = true;
            comboBoxStadt.Location = new Point(108, 77);
            comboBoxStadt.Name = "comboBoxStadt";
            comboBoxStadt.Size = new Size(121, 28);
            comboBoxStadt.TabIndex = 0;
            comboBoxStadt.SelectedIndexChanged += comboBoxStadt_SelectedIndexChanged;
            // 
            // groupBoxAlgemeineInfo
            // 
            groupBoxAlgemeineInfo.Controls.Add(labelDatum);
            groupBoxAlgemeineInfo.Controls.Add(textBoxMainInfo);
            groupBoxAlgemeineInfo.Controls.Add(labelDatumUhrzeit);
            groupBoxAlgemeineInfo.Dock = DockStyle.Top;
            groupBoxAlgemeineInfo.Location = new Point(0, 0);
            groupBoxAlgemeineInfo.Name = "groupBoxAlgemeineInfo";
            groupBoxAlgemeineInfo.Size = new Size(546, 72);
            groupBoxAlgemeineInfo.TabIndex = 8;
            groupBoxAlgemeineInfo.TabStop = false;
            groupBoxAlgemeineInfo.Text = "Algemeine Info";
            // 
            // labelDatum
            // 
            labelDatum.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelDatum.AutoSize = true;
            labelDatum.BorderStyle = BorderStyle.Fixed3D;
            labelDatum.Font = new Font("Roboto", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDatum.Location = new Point(221, 27);
            labelDatum.Name = "labelDatum";
            labelDatum.Size = new Size(88, 25);
            labelDatum.TabIndex = 10;
            labelDatum.Text = "12.34.56";
            // 
            // textBoxMainInfo
            // 
            textBoxMainInfo.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxMainInfo.ForeColor = SystemColors.WindowText;
            textBoxMainInfo.Location = new Point(12, 22);
            textBoxMainInfo.MaxLength = 10;
            textBoxMainInfo.Name = "textBoxMainInfo";
            textBoxMainInfo.ReadOnly = true;
            textBoxMainInfo.Size = new Size(87, 33);
            textBoxMainInfo.TabIndex = 9;
            // 
            // labelDatumUhrzeit
            // 
            labelDatumUhrzeit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelDatumUhrzeit.AutoSize = true;
            labelDatumUhrzeit.Font = new Font("Roboto", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDatumUhrzeit.Location = new Point(448, 19);
            labelDatumUhrzeit.Name = "labelDatumUhrzeit";
            labelDatumUhrzeit.Size = new Size(86, 23);
            labelDatumUhrzeit.TabIndex = 8;
            labelDatumUhrzeit.Text = "12.34.56";
            // 
            // FormWetter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(546, 450);
            Controls.Add(groupBoxAlgemeineInfo);
            Controls.Add(tabControlDaten);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormWetter";
            Text = "Wetter :";
            tabControlDaten.ResumeLayout(false);
            tabPageTextInfo.ResumeLayout(false);
            tabPageDataTabelle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewInfo).EndInit();
            tabPageEinstelungen.ResumeLayout(false);
            tabPageEinstelungen.PerformLayout();
            groupBoxAlgemeineInfo.ResumeLayout(false);
            groupBoxAlgemeineInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Timer timerZeit;
        private TabControl tabControlDaten;
        private TabPage tabPageTextInfo;
        private TabPage tabPageDataTabelle;
        private RichTextBox richTextBox3HuInfo;
        private DataGridView dataGridViewInfo;
        private GroupBox groupBoxAlgemeineInfo;
        private Label labelDatum;
        private TextBox textBoxMainInfo;
        private Label labelDatumUhrzeit;
        private TabPage tabPageEinstelungen;
        private Label labelStadt;
        private ComboBox comboBoxStadt;
        private Label labelLand;
        private ComboBox comboBoxLand;
    }
}
