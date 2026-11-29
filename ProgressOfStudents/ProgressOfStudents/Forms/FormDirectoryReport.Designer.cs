namespace ProgressOfStudents.Forms
{
    partial class FormDirectoryReport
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
            checkBoxDeanOffices = new CheckBox();
            checkBoxDepartments = new CheckBox();
            checkBoxDisciplines = new CheckBox();
            checkBoxTeachers = new CheckBox();
            buttonBuild = new Button();
            SuspendLayout();
            // 
            // checkBoxDeanOffices
            // 
            checkBoxDeanOffices.AutoSize = true;
            checkBoxDeanOffices.Location = new Point(62, 53);
            checkBoxDeanOffices.Name = "checkBoxDeanOffices";
            checkBoxDeanOffices.Size = new Size(116, 29);
            checkBoxDeanOffices.TabIndex = 0;
            checkBoxDeanOffices.Text = "Деканаты";
            checkBoxDeanOffices.UseVisualStyleBackColor = true;
            // 
            // checkBoxDepartments
            // 
            checkBoxDepartments.AutoSize = true;
            checkBoxDepartments.Location = new Point(62, 112);
            checkBoxDepartments.Name = "checkBoxDepartments";
            checkBoxDepartments.Size = new Size(112, 29);
            checkBoxDepartments.TabIndex = 1;
            checkBoxDepartments.Text = "Кафедры";
            checkBoxDepartments.UseVisualStyleBackColor = true;
            // 
            // checkBoxDisciplines
            // 
            checkBoxDisciplines.AutoSize = true;
            checkBoxDisciplines.Location = new Point(62, 170);
            checkBoxDisciplines.Name = "checkBoxDisciplines";
            checkBoxDisciplines.Size = new Size(141, 29);
            checkBoxDisciplines.TabIndex = 2;
            checkBoxDisciplines.Text = "Дисциплины";
            checkBoxDisciplines.UseVisualStyleBackColor = true;
            // 
            // checkBoxTeachers
            // 
            checkBoxTeachers.AutoSize = true;
            checkBoxTeachers.Location = new Point(62, 230);
            checkBoxTeachers.Name = "checkBoxTeachers";
            checkBoxTeachers.Size = new Size(165, 29);
            checkBoxTeachers.TabIndex = 3;
            checkBoxTeachers.Text = "Преподаватели";
            checkBoxTeachers.UseVisualStyleBackColor = true;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(278, 134);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(165, 34);
            buttonBuild.TabIndex = 4;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += this.buttonBuild_Click;
            // 
            // FormDirectoryReport
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(491, 329);
            Controls.Add(buttonBuild);
            Controls.Add(checkBoxTeachers);
            Controls.Add(checkBoxDisciplines);
            Controls.Add(checkBoxDepartments);
            Controls.Add(checkBoxDeanOffices);
            KeyPreview = true;
            Name = "FormDirectoryReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выгрузка справочников";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxDeanOffices;
        private CheckBox checkBoxDepartments;
        private CheckBox checkBoxDisciplines;
        private CheckBox checkBoxTeachers;
        private Button buttonBuild;
    }
}