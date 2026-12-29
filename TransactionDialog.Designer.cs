namespace FinanceTracker
{
    partial class TransactionDialog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TransactionDialog));
            labelAmount = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnSave = new Button();
            comboBoxType = new ComboBox();
            comboBoxCategory = new ComboBox();
            textBoxAmount = new TextBox();
            this.dateTimePicker = new DateTimePicker();
            labelNote = new Label();
            textBoxNote = new TextBox();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // labelAmount
            // 
            labelAmount.AutoSize = true;
            labelAmount.Location = new Point(12, 69);
            labelAmount.Name = "labelAmount";
            labelAmount.Size = new Size(45, 15);
            labelAmount.TabIndex = 0;
            labelAmount.Text = "Částka:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 14);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 1;
            label2.Text = "Typ:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 41);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 2;
            label3.Text = "Kategorie:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 99);
            label4.Name = "label4";
            label4.Size = new Size(46, 15);
            label4.TabIndex = 3;
            label4.Text = "Datum:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(50, 160);
            btnSave.Margin = new Padding(3, 2, 3, 2);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(82, 36);
            btnSave.TabIndex = 4;
            btnSave.Text = "Přidat";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // comboBoxType
            // 
            comboBoxType.BackColor = Color.White;
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Items.AddRange(new object[] { "Příjem", "Výdaj" });
            comboBoxType.Location = new Point(87, 11);
            comboBoxType.Margin = new Padding(3, 2, 3, 2);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(133, 23);
            comboBoxType.TabIndex = 5;
            comboBoxType.Text = "---";
            comboBoxType.SelectedIndexChanged += comboBoxType_SelectedIndexChanged;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(87, 38);
            comboBoxCategory.Margin = new Padding(3, 2, 3, 2);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(133, 23);
            comboBoxCategory.TabIndex = 6;
            comboBoxCategory.Text = "---";
            // 
            // textBoxAmount
            // 
            textBoxAmount.Location = new Point(87, 65);
            textBoxAmount.Margin = new Padding(3, 2, 3, 2);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(133, 23);
            textBoxAmount.TabIndex = 7;
            // 
            // dateTimePicker
            // 
            this.dateTimePicker.Format = DateTimePickerFormat.Short;
            this.dateTimePicker.Location = new Point(87, 93);
            this.dateTimePicker.Name = "dateTimePicker";
            this.dateTimePicker.Size = new Size(133, 23);
            this.dateTimePicker.TabIndex = 8;
            // 
            // labelNote
            // 
            labelNote.AutoSize = true;
            labelNote.Location = new Point(12, 125);
            labelNote.Name = "labelNote";
            labelNote.Size = new Size(65, 15);
            labelNote.TabIndex = 9;
            labelNote.Text = "Poznámka:";
            // 
            // textBoxNote
            // 
            textBoxNote.Location = new Point(87, 122);
            textBoxNote.Name = "textBoxNote";
            textBoxNote.Size = new Size(133, 23);
            textBoxNote.TabIndex = 10;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(138, 160);
            btnCancel.Margin = new Padding(3, 2, 3, 2);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(82, 36);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "Storno";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // TransactionDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(234, 207);
            Controls.Add(btnCancel);
            Controls.Add(textBoxNote);
            Controls.Add(labelNote);
            Controls.Add(this.dateTimePicker);
            Controls.Add(textBoxAmount);
            Controls.Add(comboBoxCategory);
            Controls.Add(comboBoxType);
            Controls.Add(btnSave);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(labelAmount);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TransactionDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Přidat transakci";
            FormClosed += TransactionDialog_FormClosed;
            Load += TransactionDialog_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label labelAmount;
        private Button btnAddTransaction;
        private ComboBox comboBoxType;
        private ComboBox comboBoxCategory;
        private TextBox textBoxAmount;
        private DateTimePicker dateTimePicker;
        private Label labelNote;
        private TextBox textBoxNote;
        private Button btnCancel;
        private Button btnSave;
    }
}