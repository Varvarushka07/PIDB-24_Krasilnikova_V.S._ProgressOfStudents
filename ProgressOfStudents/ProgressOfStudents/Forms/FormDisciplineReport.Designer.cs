namespace ProgressOfStudents.Forms
{
    partial class FormDisciplineReport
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
            dateTimePickerStart = new DateTimePicker();
            dateTimePickerEnd = new DateTimePicker();
            comboBoxDiscipline = new ComboBox();
            buttonBuild = new Button();
            textBoxFilePath = new TextBox();
            buttonSelectPath = new Button();
            labelDiscipline = new Label();
            labelStart = new Label();
            labelEnd = new Label();
            labelFilePath = new Label();
            SuspendLayout();
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Location = new Point(194, 228);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(300, 31);
            dateTimePickerStart.TabIndex = 0;
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.Location = new Point(194, 293);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(300, 31);
            dateTimePickerEnd.TabIndex = 1;
            // 
            // comboBoxDiscipline
            // 
            comboBoxDiscipline.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDiscipline.FormattingEnabled = true;
            comboBoxDiscipline.Location = new Point(194, 150);
            comboBoxDiscipline.Name = "comboBoxDiscipline";
            comboBoxDiscipline.Size = new Size(300, 33);
            comboBoxDiscipline.TabIndex = 2;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(278, 369);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(165, 34);
            buttonBuild.TabIndex = 5;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += ButtonBuild_Click;
            // 
            // textBoxFilePath
            // 
            textBoxFilePath.Location = new Point(194, 62);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.Size = new Size(235, 31);
            textBoxFilePath.TabIndex = 7;
            // 
            // buttonSelectPath
            // 
            buttonSelectPath.Location = new Point(448, 59);
            buttonSelectPath.Name = "buttonSelectPath";
            buttonSelectPath.Size = new Size(46, 34);
            buttonSelectPath.TabIndex = 8;
            buttonSelectPath.Text = "...";
            buttonSelectPath.UseVisualStyleBackColor = true;
            buttonSelectPath.Click += ButtonSelectPath_Click;
            // 
            // labelDiscipline
            // 
            labelDiscipline.AutoSize = true;
            labelDiscipline.Location = new Point(26, 153);
            labelDiscipline.Name = "labelDiscipline";
            labelDiscipline.Size = new Size(115, 25);
            labelDiscipline.TabIndex = 9;
            labelDiscipline.Text = "Дисциплина:";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(26, 234);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(114, 25);
            labelStart.TabIndex = 10;
            labelStart.Text = "Дата начала:";
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Location = new Point(26, 299);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(147, 25);
            labelEnd.TabIndex = 11;
            labelEnd.Text = "Дата окончания:";
            // 
            // labelFilePath
            // 
            labelFilePath.AutoSize = true;
            labelFilePath.Location = new Point(26, 68);
            labelFilePath.Name = "labelFilePath";
            labelFilePath.Size = new Size(134, 25);
            labelFilePath.TabIndex = 12;
            labelFilePath.Text = "Путь до файла:";
            // 
            // FormDisciplineReport
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 431);
            Controls.Add(labelFilePath);
            Controls.Add(labelEnd);
            Controls.Add(labelStart);
            Controls.Add(labelDiscipline);
            Controls.Add(buttonSelectPath);
            Controls.Add(textBoxFilePath);
            Controls.Add(buttonBuild);
            Controls.Add(comboBoxDiscipline);
            Controls.Add(dateTimePickerEnd);
            Controls.Add(dateTimePickerStart);
            Name = "FormDisciplineReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет по успеваемости";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePickerStart;
        private DateTimePicker dateTimePickerEnd;
        private ComboBox comboBoxDiscipline;
        private Button buttonBuild;
        private TextBox textBoxFilePath;
        private Button buttonSelectPath;
        private Label labelDiscipline;
        private Label labelStart;
        private Label labelEnd;
        private Label labelFilePath;
    }
}