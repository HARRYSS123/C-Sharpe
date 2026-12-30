
using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyFirstApp
{
    public partial class Form1 : Form
    {
        TextBox txtNum1;
        TextBox txtNum2;
        Label lblResult;

        public Form1()
        {
            InitializeComponent();

            this.Text = "My Mini Calculator";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightGray;

            Label lbl1 = new Label();
            lbl1.Text = "Enter First Number:";
            lbl1.Location = new Point(30, 40);
            lbl1.Size = new Size(150, 25);

            txtNum1 = new TextBox();
            txtNum1.Location = new Point(200, 40);
            txtNum1.Size = new Size(150, 25);

            Label lbl2 = new Label();
            lbl2.Text = "Enter Second Number:";
            lbl2.Location = new Point(30, 90);
            lbl2.Size = new Size(150, 25);

            txtNum2 = new TextBox();
            txtNum2.Location = new Point(200, 90);
            txtNum2.Size = new Size(150, 25);

            Button btnAdd = new Button();
            btnAdd.Text = "Add";
            btnAdd.Location = new Point(30, 150);
            btnAdd.Size = new Size(80, 35);
            btnAdd.Click += btnAdd_Click;

            Button btnSub = new Button();
            btnSub.Text = "Subtract";
            btnSub.Location = new Point(120, 150);
            btnSub.Size = new Size(90, 35);
            btnSub.Click += btnSub_Click;

            Button btnMul = new Button();
            btnMul.Text = "Multiply";
            btnMul.Location = new Point(220, 150);
            btnMul.Size = new Size(90, 35);
            btnMul.Click += btnMul_Click;

            Button btnDiv = new Button();
            btnDiv.Text = "Divide";
            btnDiv.Location = new Point(320, 150);
            btnDiv.Size = new Size(80, 35);
            btnDiv.Click += btnDiv_Click;

            lblResult = new Label();
            lblResult.Text = "Result: ";
            lblResult.Location = new Point(30, 230);
            lblResult.Size = new Size(400, 40);
            lblResult.Font = new Font("Arial", 16, FontStyle.Bold);
            lblResult.ForeColor = Color.DarkBlue;

            this.Controls.Add(lbl1);
            this.Controls.Add(txtNum1);

            this.Controls.Add(lbl2);
            this.Controls.Add(txtNum2);

            this.Controls.Add(btnAdd);
            this.Controls.Add(btnSub);
            this.Controls.Add(btnMul);
            this.Controls.Add(btnDiv);

            this.Controls.Add(lblResult);
        }

        private bool GetNumbers(out double a, out double b)
        {
            if (!double.TryParse(txtNum1.Text, out a) ||
                !double.TryParse(txtNum2.Text, out b))
            {
                MessageBox.Show(
                    "Please enter valid numbers!",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out double a, out double b))
            {
                lblResult.Text = "Result: " + (a + b);
            }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out double a, out double b))
            {
                lblResult.Text = "Result: " + (a - b);
            }
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out double a, out double b))
            {
                lblResult.Text = "Result: " + (a * b);
            }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            if (GetNumbers(out double a, out double b))
            {
                if (b == 0)
                {
                    MessageBox.Show(
                        "Cannot divide by zero!",
                        "Math Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                lblResult.Text = "Result: " + (a / b);
            }
        }
    }
}
