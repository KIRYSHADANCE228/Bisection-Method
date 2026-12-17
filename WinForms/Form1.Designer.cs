namespace WinForms
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.funcInputTB = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.end_interval_TextBox = new System.Windows.Forms.TextBox();
            this.start_interval_TextBox = new System.Windows.Forms.TextBox();
            this.end_label = new System.Windows.Forms.Label();
            this.start_label = new System.Windows.Forms.Label();
            this.accuracy_TextBox = new System.Windows.Forms.TextBox();
            this.accuracy_label = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.result_label = new System.Windows.Forms.Label();
            this.answer_label = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.действияToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.рассчитатьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.очиститьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.panel4 = new System.Windows.Forms.Panel();
            this.formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.funcInputTB);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(12, 31);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(947, 48);
            this.panel1.TabIndex = 3;
            // 
            // funcInputTB
            // 
            this.funcInputTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.funcInputTB.Location = new System.Drawing.Point(178, 7);
            this.funcInputTB.Name = "funcInputTB";
            this.funcInputTB.Size = new System.Drawing.Size(494, 27);
            this.funcInputTB.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(3, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(169, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Введите функцию:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.end_interval_TextBox);
            this.panel2.Controls.Add(this.start_interval_TextBox);
            this.panel2.Controls.Add(this.end_label);
            this.panel2.Controls.Add(this.start_label);
            this.panel2.Controls.Add(this.accuracy_TextBox);
            this.panel2.Controls.Add(this.accuracy_label);
            this.panel2.Location = new System.Drawing.Point(12, 85);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(380, 135);
            this.panel2.TabIndex = 4;
            // 
            // end_interval_TextBox
            // 
            this.end_interval_TextBox.Location = new System.Drawing.Point(250, 93);
            this.end_interval_TextBox.Name = "end_interval_TextBox";
            this.end_interval_TextBox.Size = new System.Drawing.Size(100, 22);
            this.end_interval_TextBox.TabIndex = 7;
            // 
            // start_interval_TextBox
            // 
            this.start_interval_TextBox.Location = new System.Drawing.Point(250, 59);
            this.start_interval_TextBox.Name = "start_interval_TextBox";
            this.start_interval_TextBox.Size = new System.Drawing.Size(100, 22);
            this.start_interval_TextBox.TabIndex = 6;
            // 
            // end_label
            // 
            this.end_label.AutoSize = true;
            this.end_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.end_label.Location = new System.Drawing.Point(7, 93);
            this.end_label.Name = "end_label";
            this.end_label.Size = new System.Drawing.Size(237, 20);
            this.end_label.TabIndex = 5;
            this.end_label.Text = "Введите конец интервала:";
            // 
            // start_label
            // 
            this.start_label.AutoSize = true;
            this.start_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.start_label.Location = new System.Drawing.Point(7, 61);
            this.start_label.Name = "start_label";
            this.start_label.Size = new System.Drawing.Size(238, 20);
            this.start_label.TabIndex = 4;
            this.start_label.Text = "Ввдите начало интервала:";
            // 
            // accuracy_TextBox
            // 
            this.accuracy_TextBox.Location = new System.Drawing.Point(185, 14);
            this.accuracy_TextBox.Name = "accuracy_TextBox";
            this.accuracy_TextBox.Size = new System.Drawing.Size(100, 22);
            this.accuracy_TextBox.TabIndex = 1;
            // 
            // accuracy_label
            // 
            this.accuracy_label.AutoSize = true;
            this.accuracy_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.accuracy_label.Location = new System.Drawing.Point(6, 14);
            this.accuracy_label.Name = "accuracy_label";
            this.accuracy_label.Size = new System.Drawing.Size(172, 20);
            this.accuracy_label.TabIndex = 0;
            this.accuracy_label.Text = "Введите точность:";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.result_label);
            this.panel3.Controls.Add(this.answer_label);
            this.panel3.Location = new System.Drawing.Point(12, 226);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(380, 937);
            this.panel3.TabIndex = 5;
            // 
            // result_label
            // 
            this.result_label.AutoSize = true;
            this.result_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.result_label.ForeColor = System.Drawing.Color.Red;
            this.result_label.Location = new System.Drawing.Point(10, 51);
            this.result_label.Name = "result_label";
            this.result_label.Size = new System.Drawing.Size(0, 20);
            this.result_label.TabIndex = 1;
            // 
            // answer_label
            // 
            this.answer_label.AutoSize = true;
            this.answer_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.answer_label.Location = new System.Drawing.Point(9, 4);
            this.answer_label.Name = "answer_label";
            this.answer_label.Size = new System.Drawing.Size(89, 20);
            this.answer_label.TabIndex = 0;
            this.answer_label.Text = "Решение:";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.действияToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1924, 30);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // действияToolStripMenuItem
            // 
            this.действияToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.рассчитатьToolStripMenuItem,
            this.очиститьToolStripMenuItem});
            this.действияToolStripMenuItem.Name = "действияToolStripMenuItem";
            this.действияToolStripMenuItem.Size = new System.Drawing.Size(88, 24);
            this.действияToolStripMenuItem.Text = "Действия";
            // 
            // рассчитатьToolStripMenuItem
            // 
            this.рассчитатьToolStripMenuItem.Name = "рассчитатьToolStripMenuItem";
            this.рассчитатьToolStripMenuItem.Size = new System.Drawing.Size(167, 26);
            this.рассчитатьToolStripMenuItem.Text = "Рассчитать";
            this.рассчитатьToolStripMenuItem.Click += new System.EventHandler(this.рассчитатьToolStripMenuItem_Click);
            // 
            // очиститьToolStripMenuItem
            // 
            this.очиститьToolStripMenuItem.Name = "очиститьToolStripMenuItem";
            this.очиститьToolStripMenuItem.Size = new System.Drawing.Size(167, 26);
            this.очиститьToolStripMenuItem.Text = "Очистить";
            this.очиститьToolStripMenuItem.Click += new System.EventHandler(this.очиститьToolStripMenuItem_Click);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.formsPlot1);
            this.panel4.Controls.Add(this.label1);
            this.panel4.Location = new System.Drawing.Point(398, 85);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1514, 1078);
            this.panel4.TabIndex = 7;
            // 
            // formsPlot1
            // 
            this.formsPlot1.Location = new System.Drawing.Point(93, 14);
            this.formsPlot1.Name = "formsPlot1";
            this.formsPlot1.Size = new System.Drawing.Size(1413, 966);
            this.formsPlot1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(3, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "График: ";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1924, 1175);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Метод дихотомии";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox accuracy_TextBox;
        private System.Windows.Forms.Label accuracy_label;
        private System.Windows.Forms.TextBox end_interval_TextBox;
        private System.Windows.Forms.TextBox start_interval_TextBox;
        private System.Windows.Forms.Label end_label;
        private System.Windows.Forms.Label start_label;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label answer_label;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem действияToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem рассчитатьToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem очиститьToolStripMenuItem;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label result_label;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox funcInputTB;
    }
}

