namespace SemestralkaPrvniIterace
{
    partial class AddTransactionForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddTransactionForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnAddTransaction = new Button();
            comboBoxType = new ComboBox();
            comboBoxCategory = new ComboBox();
            textBoxValue = new TextBox();
            comboBoxMonth = new ComboBox();
            comboBoxDay = new ComboBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 37);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "Částka:";
            label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(204, 37);
            label2.Name = "label2";
            label2.Size = new Size(35, 20);
            label2.TabIndex = 1;
            label2.Text = "Typ:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(399, 37);
            label3.Name = "label3";
            label3.Size = new Size(77, 20);
            label3.TabIndex = 2;
            label3.Text = "Kategorie:";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(639, 37);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 3;
            label4.Text = "Měsíc:";
            label4.Click += label4_Click;
            // 
            // btnAddTransaction
            // 
            btnAddTransaction.Location = new Point(752, 102);
            btnAddTransaction.Name = "btnAddTransaction";
            btnAddTransaction.Size = new Size(94, 29);
            btnAddTransaction.TabIndex = 4;
            btnAddTransaction.Text = "Přidat";
            btnAddTransaction.UseVisualStyleBackColor = true;
            btnAddTransaction.Click += button1_Click;
            // 
            // comboBoxType
            // 
            comboBoxType.BackColor = Color.White;
            comboBoxType.FormattingEnabled = true;
            comboBoxType.Items.AddRange(new object[] { "Příjem", "Výdaj" });
            comboBoxType.Location = new Point(245, 34);
            comboBoxType.Name = "comboBoxType";
            comboBoxType.Size = new Size(151, 28);
            comboBoxType.TabIndex = 5;
            comboBoxType.Text = "---";
            comboBoxType.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(482, 33);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(151, 28);
            comboBoxCategory.TabIndex = 6;
            comboBoxCategory.Text = "---";
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged;
            // 
            // textBoxValue
            // 
            textBoxValue.Location = new Point(73, 34);
            textBoxValue.Name = "textBoxValue";
            textBoxValue.Size = new Size(125, 27);
            textBoxValue.TabIndex = 7;
            textBoxValue.Text = "---";
            // 
            // comboBoxMonth
            // 
            comboBoxMonth.FormattingEnabled = true;
            comboBoxMonth.Items.AddRange(new object[] { "Leden", "Únor", "Březen", "Duben", "Květen", "Červen", "Červenec", "Srpen", "Září", "Říjen", "Listopad", "Prosinec" });
            comboBoxMonth.Location = new Point(695, 34);
            comboBoxMonth.Name = "comboBoxMonth";
            comboBoxMonth.Size = new Size(151, 28);
            comboBoxMonth.TabIndex = 8;
            comboBoxMonth.Text = "---";
            // 
            // comboBoxDay
            // 
            comboBoxDay.FormattingEnabled = true;
            comboBoxDay.Items.AddRange(new object[] { "Leden", "Únor", "Březen", "Duben", "Květen", "Červen", "Červenec", "Srpen", "Září", "Říjen", "Listopad", "Prosinec" });
            comboBoxDay.Location = new Point(695, 68);
            comboBoxDay.Name = "comboBoxDay";
            comboBoxDay.Size = new Size(151, 28);
            comboBoxDay.TabIndex = 10;
            comboBoxDay.Text = "---";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(650, 71);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 9;
            label5.Text = "Den:";
            label5.TextAlign = ContentAlignment.MiddleRight;
            // 
            // AddTransactionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(862, 146);
            Controls.Add(comboBoxDay);
            Controls.Add(label5);
            Controls.Add(comboBoxMonth);
            Controls.Add(textBoxValue);
            Controls.Add(comboBoxCategory);
            Controls.Add(comboBoxType);
            Controls.Add(btnAddTransaction);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddTransactionForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Přidat transakci";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnAddTransaction;
        private ComboBox comboBoxType;
        private ComboBox comboBoxCategory;
        private TextBox textBoxValue;
        private ComboBox comboBoxMonth;
        private ComboBox comboBoxDay;
        private Label label5;
    }
}