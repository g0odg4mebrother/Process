namespace process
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
            this.components = new System.ComponentModel.Container();
            this.start_stop = new System.Windows.Forms.Button();
            this.UpdateTime = new System.Windows.Forms.Button();
            this.dgvProcesses = new System.Windows.Forms.DataGridView();
            this.texttime = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.timer3 = new System.Windows.Forms.Timer(this.components);
            this.Terminate_button = new System.Windows.Forms.Button();
            this.block = new System.Windows.Forms.Button();
            this.calk = new System.Windows.Forms.Button();
            this.paint = new System.Windows.Forms.Button();
            this.provodnick = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProcesses)).BeginInit();
            this.SuspendLayout();
            // 
            // start_stop
            // 
            this.start_stop.Location = new System.Drawing.Point(12, 41);
            this.start_stop.Name = "start_stop";
            this.start_stop.Size = new System.Drawing.Size(136, 53);
            this.start_stop.TabIndex = 0;
            this.start_stop.Text = "start/stop";
            this.start_stop.UseVisualStyleBackColor = true;
            this.start_stop.Click += new System.EventHandler(this.start_stop_Click);
            // 
            // UpdateTime
            // 
            this.UpdateTime.Location = new System.Drawing.Point(163, 41);
            this.UpdateTime.Name = "UpdateTime";
            this.UpdateTime.Size = new System.Drawing.Size(136, 53);
            this.UpdateTime.TabIndex = 1;
            this.UpdateTime.Text = "update time";
            this.UpdateTime.UseVisualStyleBackColor = true;
            this.UpdateTime.Click += new System.EventHandler(this.UpdateTime_Tick_Click);
            // 
            // dgvProcesses
            // 
            this.dgvProcesses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProcesses.Location = new System.Drawing.Point(43, 233);
            this.dgvProcesses.Name = "dgvProcesses";
            this.dgvProcesses.Size = new System.Drawing.Size(623, 205);
            this.dgvProcesses.TabIndex = 2;
            // 
            // texttime
            // 
            this.texttime.Location = new System.Drawing.Point(93, 155);
            this.texttime.Name = "texttime";
            this.texttime.Size = new System.Drawing.Size(353, 20);
            this.texttime.TabIndex = 3;
            // 
            // timer3
            // 
            this.timer3.Tick += new System.EventHandler(this.UpdateTime_Tick_Click);
            // 
            // Terminate_button
            // 
            this.Terminate_button.Location = new System.Drawing.Point(12, 155);
            this.Terminate_button.Name = "Terminate_button";
            this.Terminate_button.Size = new System.Drawing.Size(75, 23);
            this.Terminate_button.TabIndex = 4;
            this.Terminate_button.Text = "TerminateTourPC";
            this.Terminate_button.UseVisualStyleBackColor = true;
            this.Terminate_button.Click += new System.EventHandler(this.Terminate_button_Click);
            // 
            // block
            // 
            this.block.Cursor = System.Windows.Forms.Cursors.Default;
            this.block.Location = new System.Drawing.Point(671, 35);
            this.block.Name = "block";
            this.block.Size = new System.Drawing.Size(75, 23);
            this.block.TabIndex = 5;
            this.block.Text = "блокнот";
            this.block.UseVisualStyleBackColor = true;
            this.block.Click += new System.EventHandler(this.block_Click);
            // 
            // calk
            // 
            this.calk.Location = new System.Drawing.Point(671, 65);
            this.calk.Name = "calk";
            this.calk.Size = new System.Drawing.Size(75, 23);
            this.calk.TabIndex = 6;
            this.calk.Text = "calck";
            this.calk.UseVisualStyleBackColor = true;
            this.calk.Click += new System.EventHandler(this.calk_Click);
            // 
            // paint
            // 
            this.paint.Location = new System.Drawing.Point(671, 95);
            this.paint.Name = "paint";
            this.paint.Size = new System.Drawing.Size(75, 23);
            this.paint.TabIndex = 7;
            this.paint.Text = "paint";
            this.paint.UseVisualStyleBackColor = true;
            this.paint.Click += new System.EventHandler(this.paint_Click);
            // 
            // provodnick
            // 
            this.provodnick.Location = new System.Drawing.Point(671, 125);
            this.provodnick.Name = "provodnick";
            this.provodnick.Size = new System.Drawing.Size(75, 23);
            this.provodnick.TabIndex = 8;
            this.provodnick.Text = "undertale";
            this.provodnick.UseVisualStyleBackColor = true;
            this.provodnick.Click += new System.EventHandler(this.undertale);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.provodnick);
            this.Controls.Add(this.paint);
            this.Controls.Add(this.calk);
            this.Controls.Add(this.block);
            this.Controls.Add(this.Terminate_button);
            this.Controls.Add(this.texttime);
            this.Controls.Add(this.dgvProcesses);
            this.Controls.Add(this.UpdateTime);
            this.Controls.Add(this.start_stop);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dgvProcesses)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button start_stop;
        private System.Windows.Forms.Button UpdateTime;
        private System.Windows.Forms.DataGridView dgvProcesses;
        private System.Windows.Forms.TextBox texttime;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Button Terminate_button;
        private System.Windows.Forms.Button block;
        private System.Windows.Forms.Button calk;
        private System.Windows.Forms.Button paint;
        private System.Windows.Forms.Button provodnick;
    }
}

