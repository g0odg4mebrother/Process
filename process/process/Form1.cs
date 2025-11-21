using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace process
{
    public partial class Form1 : Form
    {
        private Timer updateTimer;
        private bool isUpdating = false;
        public Form1()
        {
            InitializeComponent();
            updateTimer = new Timer();
            updateTimer.Tick += UpdateTime_Tick_Click;

            dgvProcesses.ColumnCount = 6;
            dgvProcesses.Columns[0].Name = "ID процесса";
            dgvProcesses.Columns[1].Name = "Имя процесса";
            dgvProcesses.Columns[2].Name = "Время старта";
            dgvProcesses.Columns[3].Name = "Общее кол-во проц времени";
            dgvProcesses.Columns[4].Name = "Количество потоков";
            dgvProcesses.Columns[5].Name = "Количество копий процессов";

            dgvProcesses.ReadOnly = true;
            dgvProcesses.AllowUserToAddRows = false;
        }

        private void start_stop_Click(object sender, EventArgs e)
        {
            if (!isUpdating)
            {
                if (int.TryParse(texttime.Text, out int interval) && interval > 0)
                {
                    updateTimer.Interval = interval; 
                    updateTimer.Start();
                    isUpdating = true;
                    start_stop.Text = "Остановить";
                }
                else
                {
                    MessageBox.Show("Пожалуйста, введите правильный интервал (положительное число).");
                }
            }
            else
            {
                updateTimer.Stop();
                isUpdating = false;
                start_stop.Text = "Запустить";
            }
        }
        private void RefreshProcessList()
        {
            dgvProcesses.Rows.Clear();

            var processes = Process.GetProcesses();

            foreach (var proc in processes)
            {
                string processName = proc.ProcessName;
                DateTime starttime = DateTime.MinValue;
                string starttimeStr = "N/A";
                try
                {
                    starttime = proc.StartTime;
                    starttimeStr = starttime.ToString("dd.MM.yyyy HH:mm:ss");
                }
                catch
                {
                }

                string totalProcessorTime = "N/A";
                try
                {
                    totalProcessorTime = proc.TotalProcessorTime.ToString(@"hh\:mm\:ss");
                }
                catch
                {
                }

                int threadCount = 0;
                try
                {
                    threadCount = proc.Threads.Count;
                }
                catch
                {
                   
                }

                int processCopies = 0;
                try
                {
                    processCopies = Process.GetProcessesByName(processName).Length;
                }
                catch
                {
                    
                }


                dgvProcesses.Rows.Add(proc.Id, proc.ProcessName,  starttimeStr, totalProcessorTime, threadCount, processCopies);
            }
        }

        private void UpdateTime_Tick_Click(object sender, EventArgs e)
        {
            RefreshProcessList();
        }

        private void Terminate_button_Click(object sender, EventArgs e)
        {
            if (dgvProcesses.SelectedRows.Count > 0)
            {
                int processId;
                bool parseSuccess = int.TryParse(dgvProcesses.SelectedRows[0].Cells["ID процесса"].Value.ToString(), out processId);
                if (parseSuccess)
                {
                    try
                    {
                        var processToKill = Process.GetProcessById(processId);
                        
                        processToKill.Kill();

                        MessageBox.Show($"Процесс {processToKill.ProcessName} завершён.");
                        RefreshProcessList(); // Обновляем список процессов
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Не удалось завершить процесс: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите процесс для завершения.");
            }
        }

        private void calk_Click(object sender, EventArgs e)
        {
            string appPatch4 = @"C:\Windows\system32\calculate.exe";
            try
            {
                Process.Start(appPatch4);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска приложения: " + ex.Message);
            }
        }

        private void block_Click(object sender, EventArgs e)
        {
            string appPatch = @"C:\Windows\system32\notepad.exe";
            try
            {
                Process.Start(appPatch);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска приложения: " + ex.Message);
            }
        }

        

        private void paint_Click(object sender, EventArgs e)
        {
            string appPath1 = @"C:\Windows\system32\mspaint.exe";
            try {
                Process.Start(appPath1);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска приложения: " + ex.Message);
            }
        }

        private void undertale(object sender, EventArgs e)
        {
            string appPath2 = @"C:\Program Files (x86)\Steam\steamapps\common\Undertale\UNDERTALE.exe";
            try
            {
                Process.Start(appPath2);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска приложения: " + ex.Message);
            }
        }
    }

}
