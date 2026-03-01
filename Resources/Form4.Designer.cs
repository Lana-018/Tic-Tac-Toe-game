namespace Test.Resources
{
    partial class Form4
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
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.lbDateByFormating = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.monthCalendar1 = new System.Windows.Forms.MonthCalendar();
            this.lbVacationStartDate = new System.Windows.Forms.Label();
            this.lbVacationEndDate = new System.Windows.Forms.Label();
            this.lbVacationRangeDate = new System.Windows.Forms.Label();
            this.lbNumOfVacationDays = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CalendarFont = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Location = new System.Drawing.Point(387, 51);
            this.dateTimePicker1.MaxDate = new System.DateTime(2026, 2, 8, 0, 0, 0, 0);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(349, 26);
            this.dateTimePicker1.TabIndex = 0;
            this.dateTimePicker1.Value = new System.DateTime(2026, 2, 8, 0, 0, 0, 0);
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(391, 135);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(158, 21);
            this.label11.TabIndex = 12;
            this.label11.Text = "Choose date format";
            // 
            // lbDateByFormating
            // 
            this.lbDateByFormating.AutoSize = true;
            this.lbDateByFormating.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDateByFormating.ForeColor = System.Drawing.Color.Maroon;
            this.lbDateByFormating.Location = new System.Drawing.Point(463, 91);
            this.lbDateByFormating.Name = "lbDateByFormating";
            this.lbDateByFormating.Size = new System.Drawing.Size(57, 19);
            this.lbDateByFormating.TabIndex = 13;
            this.lbDateByFormating.Text = "label12";
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "dd-MMM-yyyy",
            "dddd-MMM-yyyy",
            "MM-dd-yyyy",
            "dd/MM/yyyy",
            "dddd,dd-MM-yyyy"});
            this.comboBox1.Location = new System.Drawing.Point(395, 159);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(201, 21);
            this.comboBox1.TabIndex = 14;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(391, 92);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(47, 19);
            this.label12.TabIndex = 15;
            this.label12.Text = "Date:";
            // 
            // monthCalendar1
            // 
            this.monthCalendar1.Location = new System.Drawing.Point(110, 51);
            this.monthCalendar1.MaxSelectionCount = 30;
            this.monthCalendar1.Name = "monthCalendar1";
            this.monthCalendar1.ShowTodayCircle = false;
            this.monthCalendar1.TabIndex = 16;
            this.monthCalendar1.DateChanged += new System.Windows.Forms.DateRangeEventHandler(this.monthCalendar1_DateChanged);
            // 
            // lbVacationStartDate
            // 
            this.lbVacationStartDate.AutoSize = true;
            this.lbVacationStartDate.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbVacationStartDate.Location = new System.Drawing.Point(107, 244);
            this.lbVacationStartDate.Name = "lbVacationStartDate";
            this.lbVacationStartDate.Size = new System.Drawing.Size(140, 19);
            this.lbVacationStartDate.TabIndex = 17;
            this.lbVacationStartDate.Text = "Vacation start date:";
            // 
            // lbVacationEndDate
            // 
            this.lbVacationEndDate.AutoSize = true;
            this.lbVacationEndDate.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbVacationEndDate.Location = new System.Drawing.Point(107, 263);
            this.lbVacationEndDate.Name = "lbVacationEndDate";
            this.lbVacationEndDate.Size = new System.Drawing.Size(133, 19);
            this.lbVacationEndDate.TabIndex = 18;
            this.lbVacationEndDate.Text = "Vacation end date:";
            // 
            // lbVacationRangeDate
            // 
            this.lbVacationRangeDate.AutoSize = true;
            this.lbVacationRangeDate.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbVacationRangeDate.Location = new System.Drawing.Point(253, 244);
            this.lbVacationRangeDate.Name = "lbVacationRangeDate";
            this.lbVacationRangeDate.Size = new System.Drawing.Size(0, 19);
            this.lbVacationRangeDate.TabIndex = 19;
            // 
            // lbNumOfVacationDays
            // 
            this.lbNumOfVacationDays.AutoSize = true;
            this.lbNumOfVacationDays.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumOfVacationDays.Location = new System.Drawing.Point(337, 257);
            this.lbNumOfVacationDays.Name = "lbNumOfVacationDays";
            this.lbNumOfVacationDays.Size = new System.Drawing.Size(0, 19);
            this.lbNumOfVacationDays.TabIndex = 20;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbNumOfVacationDays);
            this.Controls.Add(this.lbVacationRangeDate);
            this.Controls.Add(this.lbVacationEndDate);
            this.Controls.Add(this.lbVacationStartDate);
            this.Controls.Add(this.monthCalendar1);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.lbDateByFormating);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.dateTimePicker1);
            this.Name = "Form4";
            this.Text = "Form4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbDateByFormating;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.MonthCalendar monthCalendar1;
        private System.Windows.Forms.Label lbVacationStartDate;
        private System.Windows.Forms.Label lbVacationEndDate;
        private System.Windows.Forms.Label lbVacationRangeDate;
        private System.Windows.Forms.Label lbNumOfVacationDays;
    }
}