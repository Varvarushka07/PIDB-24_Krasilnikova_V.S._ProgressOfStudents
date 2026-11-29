namespace ProgressOfStudents.Forms
{
    partial class FormChartReport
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
            dateTimePickerDate = new DateTimePicker();
            labelFilePath = new Label();
            buttonSelectPath = new Button();
            buttonBuild = new Button();
            labelDate = new Label();
            SuspendLayout();
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Location = new Point(116, 130);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(300, 31);
            dateTimePickerDate.TabIndex = 0;
            // 
            // labelFilePath
            // 
            labelFilePath.AutoSize = true;
            labelFilePath.Location = new Point(219, 51);
            labelFilePath.Name = "labelFilePath";
            labelFilePath.Size = new Size(53, 25);
            labelFilePath.TabIndex = 1;
            labelFilePath.Text = "Файл";
            // 
            // buttonSelectPath
            // 
            buttonSelectPath.Location = new Point(59, 46);
            buttonSelectPath.Name = "buttonSelectPath";
            buttonSelectPath.Size = new Size(112, 34);
            buttonSelectPath.TabIndex = 2;
            buttonSelectPath.Text = "Выбрать";
            buttonSelectPath.UseVisualStyleBackColor = true;
            buttonSelectPath.Click += ButtonSelectPath_Click;
            // 
            // buttonBuild
            // 
            buttonBuild.Location = new Point(136, 221);
            buttonBuild.Name = "buttonBuild";
            buttonBuild.Size = new Size(165, 34);
            buttonBuild.TabIndex = 5;
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += ButtonBuild_Click;
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(42, 130);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(53, 25);
            labelDate.TabIndex = 6;
            labelDate.Text = "Дата:";
            // 
            // FormChartReport
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(496, 294);
            Controls.Add(labelDate);
            Controls.Add(buttonBuild);
            Controls.Add(buttonSelectPath);
            Controls.Add(labelFilePath);
            Controls.Add(dateTimePickerDate);
            Name = "FormChartReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет по распределению оценок";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePickerDate;
        private Label labelFilePath;
        private Button buttonSelectPath;
        private Button buttonBuild;
        private Label labelDate;
    }
}