using System.Drawing;
using System;
using System.Windows.Forms;

namespace Parallel_programming_2._2
{
    partial class Form1
    {

        private System.ComponentModel.IContainer components = null;

        private ListBox lstResumes;
        private TextBox txtReports;
        private Button btnLoadSingle;
        private Button btnLoadMultiple;
        private Button btnLoadAll;
        private Button btnGenerateReports;
        private Button btnClear;
        private Label label1;
        private Label label2;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lstResumes = new ListBox();
            this.txtReports = new TextBox();
            this.btnLoadSingle = new Button();
            this.btnLoadMultiple = new Button();
            this.btnLoadAll = new Button();
            this.btnGenerateReports = new Button();
            this.btnClear = new Button();
            this.label1 = new Label();
            this.label2 = new Label();

            // Form1
            this.ClientSize = new Size(600, 500);
            this.Text = "Анализатор резюме";

            // label1
            this.label1.Location = new Point(20, 20);
            this.label1.Size = new Size(200, 20);
            this.label1.Text = "Загруженные резюме:";

            // lstResumes
            this.lstResumes.Location = new Point(20, 45);
            this.lstResumes.Size = new Size(560, 100);

            // Кнопки загрузки
            this.btnLoadSingle.Location = new Point(20, 160);
            this.btnLoadSingle.Size = new Size(90, 30);
            this.btnLoadSingle.Text = "Одно";
            this.btnLoadSingle.Click += new EventHandler(this.btnLoadSingle_Click);

            this.btnLoadMultiple.Location = new Point(120, 160);
            this.btnLoadMultiple.Size = new Size(90, 30);
            this.btnLoadMultiple.Text = "Несколько";
            this.btnLoadMultiple.Click += new EventHandler(this.btnLoadMultiple_Click);

            this.btnLoadAll.Location = new Point(220, 160);
            this.btnLoadAll.Size = new Size(90, 30);
            this.btnLoadAll.Text = "Все";
            this.btnLoadAll.Click += new EventHandler(this.btnLoadAll_Click);

            this.btnGenerateReports.Location = new Point(320, 160);
            this.btnGenerateReports.Size = new Size(90, 30);
            this.btnGenerateReports.Text = "Отчеты";
            this.btnGenerateReports.Click += new EventHandler(this.btnGenerateReports_Click);

            this.btnClear.Location = new Point(420, 160);
            this.btnClear.Size = new Size(90, 30);
            this.btnClear.Text = "Очистить";
            this.btnClear.Click += new EventHandler(this.btnClear_Click);

            // label2
            this.label2.Location = new Point(20, 210);
            this.label2.Size = new Size(200, 20);
            this.label2.Text = "Отчеты:";

            // txtReports
            this.txtReports.Location = new Point(20, 235);
            this.txtReports.Multiline = true;
            this.txtReports.ScrollBars = ScrollBars.Vertical;
            this.txtReports.Size = new Size(560, 250);
            this.txtReports.ReadOnly = true;

            this.Controls.AddRange(new Control[] {
            this.lstResumes, this.txtReports, this.btnLoadSingle,
            this.btnLoadMultiple, this.btnLoadAll, this.btnGenerateReports,
            this.btnClear, this.label1, this.label2
        });
        }

        #region Код, автоматически созданный конструктором форм Windows

        #endregion
    }
}

