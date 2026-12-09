using SportWinFormsApp1.Data;
using SportWinFormsApp1.Extrension;
using SportWinFormsApp1.modles;
using SportWinFormsApp1.modles.Activity;
using SportWinFormsApp1.Service;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.Intrinsics.X86;
using System.Text.Json;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SportWinFormsApp1
{
    public partial class FormMain : Form
    {
        private readonly Service<Workout> _workoutService;
        private readonly Service<WorkoutInterval> _workoutIntervalService;
        private readonly WorkoutReaderFactory _readerFactory;
        public FormMain(Service<Workout> workoutService, Service<WorkoutInterval> workoutIntervalService)
        {
            InitializeComponent();

            dataGridViewWorkout.ConfigureGrid<Workout>();
            dataGridViewWorkoutInterval.ConfigureGrid<WorkoutInterval>();
            _workoutService = workoutService;
            _workoutIntervalService = workoutIntervalService;
            _readerFactory = new WorkoutReaderFactory();

            LoadWorkouts();
            var x = _workoutService.GetAll();
        }
        private void LoadWorkouts()
        {
            workoutBindingSource.DataSource = _workoutService.GetAll();
        }
        private void LoadWorkoutIntervals(int workoutId)
        {
            workoutBindingSource1.DataSource = _workoutIntervalService.Get(x => x.WorkoutId == workoutId);
        }
        private void открытьФайлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            var fileName = openFileDialog1.FileName;

            try
            {
                IWorkoutReader reader =
                    _readerFactory.Create(fileName);

                WorkoutData data =
                    reader.Read(fileName);

                var workout =
                    _workoutService.Add(data.Workout);

                foreach (var interval in data.Intervals)
                {
                    interval.WorkoutId = workout.Id;

                    _workoutIntervalService.Add(interval);
                }

                LoadWorkouts();
                LoadWorkoutIntervals(workout.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Некорректный файл ({ex.Message})");
            }
        }







        //    if (openFileDialog1.ShowDialog() == DialogResult.OK)
        //    {
        //        ActivityModel Avg = null; // объявили снаружи try

        //        try
        //        {
        //            var fileName = openFileDialog1.FileName;

        //            var content = File.ReadAllText(fileName);

        //            Avg = JsonSerializer.Deserialize<ActivityModel>(content);
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show($"Некорректный файл ({ex.Message})");
        //            return;
        //        }
        //        var workout = _workoutService.Add(new Workout
        //        {
        //            FileName = Path.GetFileName(openFileDialog1.FileName),
        //            DateTime = Avg.DeviceLog.Header.DateTime,
        //            Distance = Avg.DeviceLog.Header.Distance
        //        });
        //        var workoutIntervals = Avg.DeviceLog.Windows.Select(x => new WorkoutInterval
        //        {
        //            WorkoutId = workout.Id,
        //            Avg = Math.Round((x.Window.HR.FirstOrDefault()?.Avg ?? 0) * 60, 1),
        //            Max = Math.Round((x.Window.HR.FirstOrDefault()?.Max ?? 0) * 60, 1),
        //            Min = Math.Round((x.Window.HR.FirstOrDefault()?.Min ?? 0) * 60, 1)
        //        }).ToList();

        //        foreach (var interval in workoutIntervals)
        //        {
        //            _workoutIntervalService.Add(interval);
        //        }

        //        LoadWorkouts();
        //        LoadWorkoutIntervals(workout.Id);
        //    }
        //}

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            var workoutId = (int)dataGridViewWorkout.Rows[e.RowIndex].Cells[0].Value;
            var workout = _workoutService.GetById(workoutId);

            if (workout != null)
            {
                listBox1.Items.Clear();
                listBox1.Items.Add($"Файл: {workout.FileName}");
                listBox1.Items.Add($"Время тренировки: {workout.DateTime:dd.MM.yyyy HH:mm:ss}");
                listBox1.Items.Add($"Дистанция: {workout.Distance} км");


            }

            LoadWorkoutIntervals(workoutId);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void workoutBindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }
    }
}