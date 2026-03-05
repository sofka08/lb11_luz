namespace lb11_luz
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
            this.lstGreetings = new System.Windows.Forms.ListBox();
            this.btnSayHello = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lstGreetings
            // 
            this.lstGreetings.Font = new System.Drawing.Font("Century Gothic", 8F);
            this.lstGreetings.FormattingEnabled = true;
            this.lstGreetings.ItemHeight = 17;
            this.lstGreetings.Location = new System.Drawing.Point(38, 137);
            this.lstGreetings.Name = "lstGreetings";
            this.lstGreetings.Size = new System.Drawing.Size(349, 259);
            this.lstGreetings.TabIndex = 64;
            // 
            // btnSayHello
            // 
            this.btnSayHello.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnSayHello.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSayHello.Font = new System.Drawing.Font("Century Gothic", 7.8F);
            this.btnSayHello.Location = new System.Drawing.Point(38, 101);
            this.btnSayHello.Name = "btnSayHello";
            this.btnSayHello.Size = new System.Drawing.Size(349, 30);
            this.btnSayHello.TabIndex = 58;
            this.btnSayHello.Text = "Поздороваться";
            this.btnSayHello.UseVisualStyleBackColor = false;
            this.btnSayHello.Click += new System.EventHandler(this.btnSayHello_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Century Gothic", 9.8F);
            this.label11.Location = new System.Drawing.Point(34, 46);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(120, 21);
            this.label11.TabIndex = 57;
            this.label11.Text = "Введите имя:";
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Century Gothic", 8.8F);
            this.txtName.Location = new System.Drawing.Point(38, 70);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(349, 25);
            this.txtName.TabIndex = 52;
            // 
            // Form1
            // 
            this.AcceptButton = this.btnSayHello;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::lb11_luz.Properties.Resources.laba;
            this.ClientSize = new System.Drawing.Size(438, 450);
            this.Controls.Add(this.lstGreetings);
            this.Controls.Add(this.btnSayHello);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtName);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstGreetings;
        private System.Windows.Forms.Button btnSayHello;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtName;
    }
}

