namespace Notes020526
{
    partial class Form1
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
            tabControl1 = new TabControl();
            price_tab1 = new TabPage();
            CalcPrice_Btn = new Button();
            Result_Txtbx = new TextBox();
            Qty_Txtbx = new TextBox();
            Price_Txt = new TextBox();
            Result_Txt = new Label();
            Qty_Txt = new Label();
            label1 = new Label();
            calc_tab2 = new TabPage();
            CalcResult_lbl = new Label();
            CalcTotal_Btn = new Button();
            val2_txtbx = new TextBox();
            val1_txtbx = new TextBox();
            label2 = new Label();
            val1Label = new Label();
            Operator_CB = new ComboBox();
            groupBox1 = new GroupBox();
            Sub_RB = new RadioButton();
            Add_RB = new RadioButton();
            Reset_Btn = new Button();
            Exit_Btn = new Button();
            tabControl1.SuspendLayout();
            price_tab1.SuspendLayout();
            calc_tab2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(price_tab1);
            tabControl1.Controls.Add(calc_tab2);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(650, 274);
            tabControl1.TabIndex = 0;
            // 
            // price_tab1
            // 
            price_tab1.Controls.Add(CalcPrice_Btn);
            price_tab1.Controls.Add(Result_Txtbx);
            price_tab1.Controls.Add(Qty_Txtbx);
            price_tab1.Controls.Add(Price_Txt);
            price_tab1.Controls.Add(Result_Txt);
            price_tab1.Controls.Add(Qty_Txt);
            price_tab1.Controls.Add(label1);
            price_tab1.Location = new Point(4, 24);
            price_tab1.Name = "price_tab1";
            price_tab1.Padding = new Padding(3);
            price_tab1.Size = new Size(642, 246);
            price_tab1.TabIndex = 0;
            price_tab1.Text = "Calc Price";
            price_tab1.UseVisualStyleBackColor = true;
            price_tab1.Click += price_tab1_Click;
            // 
            // CalcPrice_Btn
            // 
            CalcPrice_Btn.BackColor = Color.Gainsboro;
            CalcPrice_Btn.Location = new Point(313, 78);
            CalcPrice_Btn.Name = "CalcPrice_Btn";
            CalcPrice_Btn.Size = new Size(75, 48);
            CalcPrice_Btn.TabIndex = 6;
            CalcPrice_Btn.Text = "Calculate";
            CalcPrice_Btn.UseVisualStyleBackColor = false;
            CalcPrice_Btn.Click += CalcPrice_Btn_Click;
            // 
            // Result_Txtbx
            // 
            Result_Txtbx.Enabled = false;
            Result_Txtbx.Location = new Point(99, 130);
            Result_Txtbx.Name = "Result_Txtbx";
            Result_Txtbx.Size = new Size(159, 23);
            Result_Txtbx.TabIndex = 5;
            Result_Txtbx.Visible = false;
            // 
            // Qty_Txtbx
            // 
            Qty_Txtbx.Location = new Point(99, 92);
            Qty_Txtbx.Name = "Qty_Txtbx";
            Qty_Txtbx.Size = new Size(162, 23);
            Qty_Txtbx.TabIndex = 4;
            // 
            // Price_Txt
            // 
            Price_Txt.Location = new Point(99, 52);
            Price_Txt.Name = "Price_Txt";
            Price_Txt.Size = new Size(158, 23);
            Price_Txt.TabIndex = 3;
            // 
            // Result_Txt
            // 
            Result_Txt.AutoSize = true;
            Result_Txt.Location = new Point(43, 138);
            Result_Txt.Name = "Result_Txt";
            Result_Txt.Size = new Size(39, 15);
            Result_Txt.TabIndex = 2;
            Result_Txt.Text = "Result";
            Result_Txt.Visible = false;
            // 
            // Qty_Txt
            // 
            Qty_Txt.AutoSize = true;
            Qty_Txt.Location = new Point(29, 100);
            Qty_Txt.Name = "Qty_Txt";
            Qty_Txt.Size = new Size(53, 15);
            Qty_Txt.TabIndex = 1;
            Qty_Txt.Text = "Quantity";
            Qty_Txt.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 60);
            label1.Name = "label1";
            label1.Size = new Size(33, 15);
            label1.TabIndex = 0;
            label1.Text = "Price";
            label1.Click += label1_Click;
            // 
            // calc_tab2
            // 
            calc_tab2.Controls.Add(CalcResult_lbl);
            calc_tab2.Controls.Add(CalcTotal_Btn);
            calc_tab2.Controls.Add(val2_txtbx);
            calc_tab2.Controls.Add(val1_txtbx);
            calc_tab2.Controls.Add(label2);
            calc_tab2.Controls.Add(val1Label);
            calc_tab2.Controls.Add(Operator_CB);
            calc_tab2.Controls.Add(groupBox1);
            calc_tab2.Location = new Point(4, 24);
            calc_tab2.Name = "calc_tab2";
            calc_tab2.Padding = new Padding(3);
            calc_tab2.Size = new Size(642, 246);
            calc_tab2.TabIndex = 1;
            calc_tab2.Text = "Calculator";
            calc_tab2.UseVisualStyleBackColor = true;
            // 
            // CalcResult_lbl
            // 
            CalcResult_lbl.AutoSize = true;
            CalcResult_lbl.Location = new Point(271, 224);
            CalcResult_lbl.Name = "CalcResult_lbl";
            CalcResult_lbl.Size = new Size(0, 15);
            CalcResult_lbl.TabIndex = 10;
            CalcResult_lbl.Visible = false;
            // 
            // CalcTotal_Btn
            // 
            CalcTotal_Btn.BackColor = Color.Goldenrod;
            CalcTotal_Btn.Location = new Point(271, 148);
            CalcTotal_Btn.Name = "CalcTotal_Btn";
            CalcTotal_Btn.Size = new Size(145, 45);
            CalcTotal_Btn.TabIndex = 9;
            CalcTotal_Btn.Text = "Calculate";
            CalcTotal_Btn.UseVisualStyleBackColor = false;
            CalcTotal_Btn.Click += CalcTotal_Btn_Click;
            // 
            // val2_txtbx
            // 
            val2_txtbx.Location = new Point(297, 100);
            val2_txtbx.Name = "val2_txtbx";
            val2_txtbx.Size = new Size(162, 23);
            val2_txtbx.TabIndex = 8;
            // 
            // val1_txtbx
            // 
            val1_txtbx.Location = new Point(297, 60);
            val1_txtbx.Name = "val1_txtbx";
            val1_txtbx.Size = new Size(158, 23);
            val1_txtbx.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(263, 108);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 6;
            label2.Text = "val2";
            // 
            // val1Label
            // 
            val1Label.AutoSize = true;
            val1Label.Location = new Point(263, 68);
            val1Label.Name = "val1Label";
            val1Label.Size = new Size(28, 15);
            val1Label.TabIndex = 5;
            val1Label.Text = "val1";
            // 
            // Operator_CB
            // 
            Operator_CB.FormattingEnabled = true;
            Operator_CB.Items.AddRange(new object[] { "Divide", "Multiply" });
            Operator_CB.Location = new Point(69, 184);
            Operator_CB.Name = "Operator_CB";
            Operator_CB.Size = new Size(171, 23);
            Operator_CB.TabIndex = 1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(Sub_RB);
            groupBox1.Controls.Add(Add_RB);
            groupBox1.Location = new Point(69, 60);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(171, 108);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Choose One:";
            // 
            // Sub_RB
            // 
            Sub_RB.AutoSize = true;
            Sub_RB.Location = new Point(38, 64);
            Sub_RB.Name = "Sub_RB";
            Sub_RB.Size = new Size(69, 19);
            Sub_RB.TabIndex = 1;
            Sub_RB.TabStop = true;
            Sub_RB.Text = "Subtract";
            Sub_RB.UseVisualStyleBackColor = true;
            // 
            // Add_RB
            // 
            Add_RB.AutoSize = true;
            Add_RB.Location = new Point(38, 22);
            Add_RB.Name = "Add_RB";
            Add_RB.Size = new Size(47, 19);
            Add_RB.TabIndex = 0;
            Add_RB.TabStop = true;
            Add_RB.Text = "Add";
            Add_RB.UseVisualStyleBackColor = true;
            // 
            // Reset_Btn
            // 
            Reset_Btn.Location = new Point(689, 77);
            Reset_Btn.Name = "Reset_Btn";
            Reset_Btn.Size = new Size(91, 29);
            Reset_Btn.TabIndex = 1;
            Reset_Btn.Text = "Reset";
            Reset_Btn.UseVisualStyleBackColor = true;
            Reset_Btn.Click += Reset_Btn_Click;
            // 
            // Exit_Btn
            // 
            Exit_Btn.Location = new Point(687, 131);
            Exit_Btn.Name = "Exit_Btn";
            Exit_Btn.Size = new Size(93, 31);
            Exit_Btn.TabIndex = 2;
            Exit_Btn.Text = "Exit";
            Exit_Btn.UseVisualStyleBackColor = true;
            Exit_Btn.Click += Exit_Btn_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Olive;
            ClientSize = new Size(800, 311);
            Controls.Add(Exit_Btn);
            Controls.Add(Reset_Btn);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Alli's Win App";
            tabControl1.ResumeLayout(false);
            price_tab1.ResumeLayout(false);
            price_tab1.PerformLayout();
            calc_tab2.ResumeLayout(false);
            calc_tab2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage price_tab1;
        private TabPage calc_tab2;
        private TextBox Result_Txtbx;
        private TextBox Qty_Txtbx;
        private TextBox Price_Txt;
        private Label Result_Txt;
        private Label Qty_Txt;
        private Label label1;
        private Button CalcPrice_Btn;
        private ComboBox Operator_CB;
        private GroupBox groupBox1;
        private RadioButton Sub_RB;
        private RadioButton Add_RB;
        private Button CalcTotal_Btn;
        private TextBox val2_txtbx;
        private TextBox val1_txtbx;
        private Label label2;
        private Label val1Label;
        private Label CalcResult_lbl;
        private Button Reset_Btn;
        private Button Exit_Btn;
    }
}
