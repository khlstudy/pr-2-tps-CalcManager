using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pr_2_tps_CalcManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Text = "Варіант 10 - Керування калькуляторами";
        }

        private void btnStartCalculators_Click(object sender, EventArgs e)
        {
            // 1. Зчитуємо число N з елемента numN
            int n = (int)numN.Value;

            if (listBoxLogs != null)
                listBoxLogs.Items.Add($"--- Спроба запустити {n} калькуляторів ---");

            // 2. Цикл для запуску N процесів
            for (int i = 1; i <= n; i++)
            {
                Process p = new Process();

                p.StartInfo.FileName = "calc.exe";

                p.EnableRaisingEvents = true;

                int calculatorIndex = i;

                // 3. Підписка на подію закриття процесу (Exited)
                p.Exited += (s, ev) =>
                {
                    if (!this.IsDisposed && this.IsHandleCreated)
                    {
                        this.Invoke(new Action(() =>
                        {
                            if (listBoxLogs != null)
                                listBoxLogs.Items.Add($"[{DateTime.Now.ToShortTimeString()}] Калькулятор №{calculatorIndex} закритий.");

                            MessageBox.Show($"{calculatorIndex}-ий калькулятор закритий", "Сповіщення про закриття");
                        }));
                    }
                };

                try
                {
                    // 4. Безпосередній запуск процесу
                    p.Start();

                    if (listBoxLogs != null)
                        listBoxLogs.Items.Add($"Запущено калькулятор №{i} (PID: {p.Id})");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка запуску: {ex.Message}");
                }
            }
        }
    }
}
