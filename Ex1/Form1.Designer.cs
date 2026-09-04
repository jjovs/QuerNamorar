namespace Ex1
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
            buttonSim = new Button();
            buttonNao = new Button();
            lblPergunta = new Label();
            SuspendLayout();
            // 
            // buttonSim
            // 
            buttonSim.Location = new Point(253, 219);
            buttonSim.Name = "buttonSim";
            buttonSim.Size = new Size(94, 29);
            buttonSim.TabIndex = 1;
            buttonSim.Text = "sim";
            buttonSim.UseVisualStyleBackColor = true;
            buttonSim.Click += buttonSim_Click;
            // 
            // buttonNao
            // 
            buttonNao.Location = new Point(436, 219);
            buttonNao.Name = "buttonNao";
            buttonNao.Size = new Size(94, 29);
            buttonNao.TabIndex = 2;
            buttonNao.Text = "não";
            buttonNao.UseVisualStyleBackColor = true;
            buttonNao.Click += buttonNao_Click;
            buttonNao.MouseEnter += buttonNao_MouseEnter;
            // 
            // lblPergunta
            // 
            lblPergunta.AutoSize = true;
            lblPergunta.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPergunta.Location = new Point(180, 45);
            lblPergunta.Name = "lblPergunta";
            lblPergunta.Size = new Size(389, 46);
            lblPergunta.TabIndex = 3;
            lblPergunta.Text = "Quer namorar comigo?";
            lblPergunta.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPergunta);
            Controls.Add(buttonNao);
            Controls.Add(buttonSim);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonSim;
        private Button buttonNao;
        private Label lblPergunta;
    }
}
