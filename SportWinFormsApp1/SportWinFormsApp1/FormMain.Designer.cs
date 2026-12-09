namespace SportWinFormsApp1
{
    partial class FormMain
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
            openFileDialog1 = new OpenFileDialog();
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            открытьФайлToolStripMenuItem = new ToolStripMenuItem();
            выходToolStripMenuItem = new ToolStripMenuItem();
            listBox1 = new ListBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            dataGridViewWorkoutInterval = new DataGridView();
            workoutBindingSource1 = new BindingSource(components);
            workoutBindingSource = new BindingSource(components);
            label1 = new Label();
            label2 = new Label();
            dataGridViewWorkout = new DataGridView();
            idDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            fileNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateTimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            distanceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            idDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            workoutIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            avgDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            maxDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            minDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWorkoutInterval).BeginInit();
            ((System.ComponentModel.ISupportInitialize)workoutBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)workoutBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWorkout).BeginInit();
            SuspendLayout();
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "Json|*.json|FIT|*.fit";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(888, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { открытьФайлToolStripMenuItem, выходToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // открытьФайлToolStripMenuItem
            // 
            открытьФайлToolStripMenuItem.Name = "открытьФайлToolStripMenuItem";
            открытьФайлToolStripMenuItem.Size = new Size(153, 22);
            открытьФайлToolStripMenuItem.Text = "Открыть файл";
            открытьФайлToolStripMenuItem.Click += открытьФайлToolStripMenuItem_Click;
            // 
            // выходToolStripMenuItem
            // 
            выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            выходToolStripMenuItem.Size = new Size(153, 22);
            выходToolStripMenuItem.Text = "Выход";
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(32, 55);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(289, 139);
            listBox1.TabIndex = 1;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // dataGridViewWorkoutInterval
            // 
            dataGridViewWorkoutInterval.AutoGenerateColumns = false;
            dataGridViewWorkoutInterval.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewWorkoutInterval.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn1, workoutIdDataGridViewTextBoxColumn, avgDataGridViewTextBoxColumn, maxDataGridViewTextBoxColumn, minDataGridViewTextBoxColumn });
            dataGridViewWorkoutInterval.DataSource = workoutBindingSource1;
            dataGridViewWorkoutInterval.Location = new Point(32, 337);
            dataGridViewWorkoutInterval.Name = "dataGridViewWorkoutInterval";
            dataGridViewWorkoutInterval.Size = new Size(543, 218);
            dataGridViewWorkoutInterval.TabIndex = 3;
            // 
            // workoutBindingSource1
            // 
            workoutBindingSource1.DataSource = typeof(Data.WorkoutInterval);
            workoutBindingSource1.CurrentChanged += workoutBindingSource1_CurrentChanged;
            // 
            // workoutBindingSource
            // 
            workoutBindingSource.DataSource = typeof(Data.Workout);
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 27);
            label1.Name = "label1";
            label1.Size = new Size(123, 15);
            label1.TabIndex = 4;
            label1.Text = "Общая Информация";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 302);
            label2.Name = "label2";
            label2.Size = new Size(101, 15);
            label2.TabIndex = 5;
            label2.Text = "Данные о пульсе";
            // 
            // dataGridViewWorkout
            // 
            dataGridViewWorkout.AllowUserToAddRows = false;
            dataGridViewWorkout.AutoGenerateColumns = false;
            dataGridViewWorkout.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewWorkout.Columns.AddRange(new DataGridViewColumn[] { idDataGridViewTextBoxColumn, fileNameDataGridViewTextBoxColumn, dateTimeDataGridViewTextBoxColumn, distanceDataGridViewTextBoxColumn });
            dataGridViewWorkout.DataSource = workoutBindingSource;
            dataGridViewWorkout.Location = new Point(362, 55);
            dataGridViewWorkout.Name = "dataGridViewWorkout";
            dataGridViewWorkout.Size = new Size(445, 221);
            dataGridViewWorkout.TabIndex = 6;
            dataGridViewWorkout.CellContentClick += dataGridView2_CellContentClick;
            // 
            // idDataGridViewTextBoxColumn
            // 
            idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn.HeaderText = "Id";
            idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            // 
            // fileNameDataGridViewTextBoxColumn
            // 
            fileNameDataGridViewTextBoxColumn.DataPropertyName = "FileName";
            fileNameDataGridViewTextBoxColumn.HeaderText = "FileName";
            fileNameDataGridViewTextBoxColumn.Name = "fileNameDataGridViewTextBoxColumn";
            // 
            // dateTimeDataGridViewTextBoxColumn
            // 
            dateTimeDataGridViewTextBoxColumn.DataPropertyName = "DateTime";
            dateTimeDataGridViewTextBoxColumn.HeaderText = "DateTime";
            dateTimeDataGridViewTextBoxColumn.Name = "dateTimeDataGridViewTextBoxColumn";
            // 
            // distanceDataGridViewTextBoxColumn
            // 
            distanceDataGridViewTextBoxColumn.DataPropertyName = "Distance";
            distanceDataGridViewTextBoxColumn.HeaderText = "Distance";
            distanceDataGridViewTextBoxColumn.Name = "distanceDataGridViewTextBoxColumn";
            // 
            // idDataGridViewTextBoxColumn1
            // 
            idDataGridViewTextBoxColumn1.DataPropertyName = "Id";
            idDataGridViewTextBoxColumn1.HeaderText = "Id";
            idDataGridViewTextBoxColumn1.Name = "idDataGridViewTextBoxColumn1";
            // 
            // workoutIdDataGridViewTextBoxColumn
            // 
            workoutIdDataGridViewTextBoxColumn.DataPropertyName = "WorkoutId";
            workoutIdDataGridViewTextBoxColumn.HeaderText = "WorkoutId";
            workoutIdDataGridViewTextBoxColumn.Name = "workoutIdDataGridViewTextBoxColumn";
            // 
            // avgDataGridViewTextBoxColumn
            // 
            avgDataGridViewTextBoxColumn.DataPropertyName = "Avg";
            avgDataGridViewTextBoxColumn.HeaderText = "Avg";
            avgDataGridViewTextBoxColumn.Name = "avgDataGridViewTextBoxColumn";
            // 
            // maxDataGridViewTextBoxColumn
            // 
            maxDataGridViewTextBoxColumn.DataPropertyName = "Max";
            maxDataGridViewTextBoxColumn.HeaderText = "Max";
            maxDataGridViewTextBoxColumn.Name = "maxDataGridViewTextBoxColumn";
            // 
            // minDataGridViewTextBoxColumn
            // 
            minDataGridViewTextBoxColumn.DataPropertyName = "Min";
            minDataGridViewTextBoxColumn.HeaderText = "Min";
            minDataGridViewTextBoxColumn.Name = "minDataGridViewTextBoxColumn";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(888, 579);
            Controls.Add(dataGridViewWorkout);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dataGridViewWorkoutInterval);
            Controls.Add(listBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormMain";
            Text = "Form1";
            Load += FormMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWorkoutInterval).EndInit();
            ((System.ComponentModel.ISupportInitialize)workoutBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)workoutBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWorkout).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private OpenFileDialog openFileDialog1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem открытьФайлToolStripMenuItem;
        private ToolStripMenuItem выходToolStripMenuItem;
        private ListBox listBox1;
        private ContextMenuStrip contextMenuStrip1;
        private DataGridView dataGridViewWorkoutInterval;
        private Label label1;
        private Label label2;
        private DataGridView dataGridViewWorkout;
        private DataGridViewTextBoxColumn distanceKmDataGridViewTextBoxColumn;
        private BindingSource workoutBindingSource1;
        private BindingSource workoutBindingSource;
        private DataGridViewTextBoxColumn fileNameDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dateTimeDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn workoutIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn avgDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn maxDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn minDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fileNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn distanceDataGridViewTextBoxColumn;
    }
}
