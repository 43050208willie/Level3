

using System;
using System.Windows.Forms;

namespace Level3
{
    public partial class Form1 : Form
    {
        // 固定長度 50 的陣列與計數變數
        double[] scores = new double[50];
        int count = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // 加入按鍵
        private void button1_Click(object sender, EventArgs e)
        {
            // 檢查是否已經滿 50 筆
            if (count >= 50)
            {
                label2.Text = "最多只能輸入 50 筆分數喔！";
                return;
            }

            // 型別轉換，檢查是否為 0 ~ 100 的數字
            if (double.TryParse(textBox1.Text, out double score) && score >= 0 && score <= 100)
            {
                scores[count] = score; // 存進陣列
                count++;               // 筆數加 1

               
                listBox1.Items.Add(score);

                textBox1.Clear();
                textBox1.Focus();
            }
            else
            {
                label2.Text = "請輸入 0 ~ 100 之間的正確分數！";
            }
        }

        // 統計按鍵
        private void button2_Click(object sender, EventArgs e)
        {
            if (count == 0)
            {
                label2.Text = "目前還沒有任何分數，請先加入分數！";
                return;
            }

            double total = 0;
            double maxScore = scores[0];
            double minScore = scores[0];
            int failCount = 0; // 不及格人數

            // 使用 for 迴圈經過已輸入的筆數 (0 到 count-1)
            for (int i = 0; i < count; i++)
            {
                total += scores[i];

                if (scores[i] > maxScore)
                {
                    maxScore = scores[i];
                }

                if (scores[i] < minScore)
                {
                    minScore = scores[i];
                }

                if (scores[i] < 60)
                {
                    failCount++;
                }
            }

            double average = total / count;

            // 顯示在 label2
            label2.Text = $"筆數：{count} 筆\n" +
                          $"平均：{average:F2} 分\n" +
                          $"最高分：{maxScore} 分\n" +
                          $"最低分：{minScore} 分\n" +
                          $"不及格人數（低於60）：{failCount} 人";
        }

        // 排序按鍵
        private void button3_Click(object sender, EventArgs e)
        {
            if (count == 0)
            {
                label2.Text = "目前還沒有任何分數可以排序！";
                return;
            }
            // 只對已輸入的 count 筆進行排序與反轉
            Array.Sort(scores, 0, count);
            Array.Reverse(scores, 0, count);
            // 清空 ListBox 並由高到低重新列出
            listBox1.Items.Clear();
            for (int i = 0; i < count; i++)
            {
                listBox1.Items.Add($"第 {i + 1} 名：{scores[i]}");
            }
        }
        private void button4_Click(object sender, EventArgs e)
        {
            // 清除
            // 將陣列內容歸零，並把筆數重置為 0
            Array.Clear(scores, 0, scores.Length);
            count = 0;
            // 清空畫面上的輸入框、清單與統計結果
            textBox1.Clear();
            listBox1.Items.Clear();
            label2.Text = "";
            // 讓游標自動回到輸入框
            textBox1.Focus();
        }
        private void listBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
        }
        private void button5_Click(object sender, EventArgs e)
        {
            // 檢查目前是不是已經沒有分數了
            if (count == 0)
            {
                label2.Text = "目前已經沒有分數可以刪除了！";
                return;
            }
            // 筆數減 1，並把陣列最後那一格歸零
            count--;
            scores[count] = 0;
            // 把 ListBox 最後一列移除
            listBox1.Items.RemoveAt(listBox1.Items.Count - 1);
            //把原本的統計結果清空
            label2.Text = "";
        }
    }
}

