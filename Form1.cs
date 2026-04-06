using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculatorApp
{
    public partial class Form1 : Form
    {
        TextBox display;
        double currentValue = 0;
        string operation = "";
        bool isOperationPerformed = false;

        public Form1()
        {
            this.Text = "Calculator";
            this.Size = new Size(300, 400);

            display = new TextBox();
            display.Font = new Font("Arial", 20);
            display.ReadOnly = true;
            display.Text = "0";
            display.TextAlign = HorizontalAlignment.Right;
            display.Dock = DockStyle.Top;
            this.Controls.Add(display);

            TableLayoutPanel panel = new TableLayoutPanel();
            panel.RowCount = 5;
            panel.ColumnCount = 4;
            panel.Dock = DockStyle.Fill;

            string[] buttons = {
                "7","8","9","/",
                "4","5","6","*",
                "1","2","3","-",
                "0","C","=","+"
            };

            int index = 0;

            for (int i = 0; i < 5; i++)
            {
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
                for (int j = 0; j < 4; j++)
                {
                    if (index >= buttons.Length) break;

                    Button btn = new Button();
                    btn.Text = buttons[index];
                    btn.Dock = DockStyle.Fill;
                    btn.Font = new Font("Arial", 14);
                    btn.Click += Button_Click;

                    panel.Controls.Add(btn, j, i);
                    index++;
                }
            }

            this.Controls.Add(panel);
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (double.TryParse(btn.Text, out double num))
            {
                if (display.Text == "0" || isOperationPerformed)
                    display.Text = "";

                display.Text += btn.Text;
                isOperationPerformed = false;
            }
            else if (btn.Text == "C")
            {
                display.Text = "0";
                currentValue = 0;
            }
            else if (btn.Text == "=")
            {
                switch (operation)
                {
                    case "+":
                        display.Text = (currentValue + double.Parse(display.Text)).ToString();
                        break;
                    case "-":
                        display.Text = (currentValue - double.Parse(display.Text)).ToString();
                        break;
                    case "*":
                        display.Text = (currentValue * double.Parse(display.Text)).ToString();
                        break;
                    case "/":
                        display.Text = (currentValue / double.Parse(display.Text)).ToString();
                        break;
                }

                currentValue = double.Parse(display.Text);
                operation = "";
            }
            else
            {
                operation = btn.Text;
                currentValue = double.Parse(display.Text);
                isOperationPerformed = true;
            }
        }
    }
}