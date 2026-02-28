namespace StudentGradeApplication
{
    partial class frmStudentGradeProgram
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
            this.name = new System.Windows.Forms.Label();
            this.englishText = new System.Windows.Forms.Label();
            this.mathText = new System.Windows.Forms.Label();
            this.scienceText = new System.Windows.Forms.Label();
            this.filipinoText = new System.Windows.Forms.Label();
            this.historyText = new System.Windows.Forms.Label();
            this.englishGrade = new System.Windows.Forms.TextBox();
            this.mathGrade = new System.Windows.Forms.TextBox();
            this.scienceGrade = new System.Windows.Forms.TextBox();
            this.filipinoGrade = new System.Windows.Forms.TextBox();
            this.historyGrade = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.gradesText = new System.Windows.Forms.Label();
            this.resultOutput = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // name
            // 
            this.name.AutoSize = true;
            this.name.Location = new System.Drawing.Point(39, 42);
            this.name.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.name.Name = "name";
            this.name.Size = new System.Drawing.Size(92, 33);
            this.name.TabIndex = 0;
            this.name.Text = "Name: ";
            // 
            // englishText
            // 
            this.englishText.AutoSize = true;
            this.englishText.Location = new System.Drawing.Point(32, 145);
            this.englishText.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.englishText.Name = "englishText";
            this.englishText.Size = new System.Drawing.Size(99, 33);
            this.englishText.TabIndex = 1;
            this.englishText.Text = "English:";
            // 
            // mathText
            // 
            this.mathText.AutoSize = true;
            this.mathText.Location = new System.Drawing.Point(32, 204);
            this.mathText.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.mathText.Name = "mathText";
            this.mathText.Size = new System.Drawing.Size(75, 33);
            this.mathText.TabIndex = 2;
            this.mathText.Text = "Math:";
            // 
            // scienceText
            // 
            this.scienceText.AutoSize = true;
            this.scienceText.Location = new System.Drawing.Point(32, 264);
            this.scienceText.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.scienceText.Name = "scienceText";
            this.scienceText.Size = new System.Drawing.Size(106, 33);
            this.scienceText.TabIndex = 3;
            this.scienceText.Text = "Science:";
            // 
            // filipinoText
            // 
            this.filipinoText.AutoSize = true;
            this.filipinoText.Location = new System.Drawing.Point(32, 326);
            this.filipinoText.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.filipinoText.Name = "filipinoText";
            this.filipinoText.Size = new System.Drawing.Size(95, 33);
            this.filipinoText.TabIndex = 4;
            this.filipinoText.Text = "Filipino:";
            // 
            // historyText
            // 
            this.historyText.AutoSize = true;
            this.historyText.Location = new System.Drawing.Point(32, 389);
            this.historyText.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.historyText.Name = "historyText";
            this.historyText.Size = new System.Drawing.Size(95, 33);
            this.historyText.TabIndex = 5;
            this.historyText.Text = "History:";
            // 
            // englishGrade
            // 
            this.englishGrade.Location = new System.Drawing.Point(141, 142);
            this.englishGrade.Name = "englishGrade";
            this.englishGrade.Size = new System.Drawing.Size(126, 41);
            this.englishGrade.TabIndex = 6;
            this.englishGrade.TextChanged += new System.EventHandler(this.englishGrade_TextChanged);
            // 
            // mathGrade
            // 
            this.mathGrade.Location = new System.Drawing.Point(141, 201);
            this.mathGrade.Name = "mathGrade";
            this.mathGrade.Size = new System.Drawing.Size(126, 41);
            this.mathGrade.TabIndex = 7;
            this.mathGrade.TextChanged += new System.EventHandler(this.mathGrade_TextChanged);
            // 
            // scienceGrade
            // 
            this.scienceGrade.Location = new System.Drawing.Point(141, 261);
            this.scienceGrade.Name = "scienceGrade";
            this.scienceGrade.Size = new System.Drawing.Size(126, 41);
            this.scienceGrade.TabIndex = 8;
            this.scienceGrade.TextChanged += new System.EventHandler(this.scienceGrade_TextChanged);
            // 
            // filipinoGrade
            // 
            this.filipinoGrade.Location = new System.Drawing.Point(141, 322);
            this.filipinoGrade.Name = "filipinoGrade";
            this.filipinoGrade.Size = new System.Drawing.Size(126, 41);
            this.filipinoGrade.TabIndex = 9;
            this.filipinoGrade.TextChanged += new System.EventHandler(this.filipinoGrade_TextChanged);
            // 
            // historyGrade
            // 
            this.historyGrade.Location = new System.Drawing.Point(141, 385);
            this.historyGrade.Name = "historyGrade";
            this.historyGrade.Size = new System.Drawing.Size(126, 41);
            this.historyGrade.TabIndex = 10;
            this.historyGrade.TextChanged += new System.EventHandler(this.historyGrade_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(26, 475);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(267, 67);
            this.button1.TabIndex = 11;
            this.button1.Text = "Generate Average";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // nameBox
            // 
            this.nameBox.Location = new System.Drawing.Point(141, 39);
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(373, 41);
            this.nameBox.TabIndex = 12;
            this.nameBox.TextChanged += new System.EventHandler(this.nameBox_TextChanged);
            // 
            // gradesText
            // 
            this.gradesText.AutoSize = true;
            this.gradesText.Location = new System.Drawing.Point(156, 95);
            this.gradesText.Name = "gradesText";
            this.gradesText.Size = new System.Drawing.Size(94, 33);
            this.gradesText.TabIndex = 13;
            this.gradesText.Text = "Grades";
            // 
            // resultOutput
            // 
            this.resultOutput.AutoSize = true;
            this.resultOutput.Location = new System.Drawing.Point(378, 228);
            this.resultOutput.Name = "resultOutput";
            this.resultOutput.Size = new System.Drawing.Size(87, 33);
            this.resultOutput.TabIndex = 14;
            this.resultOutput.Text = "Output";
            // 
            // frmStudentGradeProgram
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 33F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(842, 568);
            this.Controls.Add(this.resultOutput);
            this.Controls.Add(this.gradesText);
            this.Controls.Add(this.nameBox);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.historyGrade);
            this.Controls.Add(this.filipinoGrade);
            this.Controls.Add(this.scienceGrade);
            this.Controls.Add(this.mathGrade);
            this.Controls.Add(this.englishGrade);
            this.Controls.Add(this.historyText);
            this.Controls.Add(this.filipinoText);
            this.Controls.Add(this.scienceText);
            this.Controls.Add(this.mathText);
            this.Controls.Add(this.englishText);
            this.Controls.Add(this.name);
            this.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(7, 8, 7, 8);
            this.Name = "frmStudentGradeProgram";
            this.Text = "Student Grade Application";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label name;
        private System.Windows.Forms.Label englishText;
        private System.Windows.Forms.Label mathText;
        private System.Windows.Forms.Label scienceText;
        private System.Windows.Forms.Label filipinoText;
        private System.Windows.Forms.Label historyText;
        private System.Windows.Forms.TextBox englishGrade;
        private System.Windows.Forms.TextBox mathGrade;
        private System.Windows.Forms.TextBox scienceGrade;
        private System.Windows.Forms.TextBox filipinoGrade;
        private System.Windows.Forms.TextBox historyGrade;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.Label gradesText;
        private System.Windows.Forms.Label resultOutput;
    }
}

