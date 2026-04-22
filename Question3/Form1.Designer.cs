namespace Question3
{
    partial class Form1
    {
        ///summary
        ///Required designer variable.
        ///summary
        //Container for all components on the form
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        //Handles disposing of components when form closes
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose(); //Free up memory
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        //Initializes all controls on the form
        private void InitializeComponent()
        {
            textLanguage = new TextBox(); //Textbox to enter language
            listLanguages = new ListBox(); //List to display languages
            buttonAdd = new Button(); //Button to add language
            buttonRemove = new Button(); //Button to remove selected language
            label1 = new Label(); //Heading label
            labelRemovedInfo = new Label(); //Shows removed item info
            SuspendLayout();
            // 
            // textLanguage
            // 
            textLanguage.ForeColor = Color.Black;
            textLanguage.Location = new Point(120, 364);
            textLanguage.Name = "textLanguage";
            textLanguage.PlaceholderText = "Enter programming language"; //Hint text
            textLanguage.Size = new Size(514, 27);
            textLanguage.TabIndex = 0;
            textLanguage.TextChanged += textLanguage_TextChanged; //Event when text changes
            // 
            // listLanguages
            // 
            listLanguages.FormattingEnabled = true;
            listLanguages.Location = new Point(120, 44);
            listLanguages.Name = "listLanguages";
            listLanguages.Size = new Size(514, 304);
            listLanguages.TabIndex = 1;
            listLanguages.SelectedIndexChanged += listLanguages_SelectedIndexChanged; //Event when item selected
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = SystemColors.HotTrack;
            buttonAdd.ForeColor = SystemColors.ButtonFace;
            buttonAdd.Location = new Point(120, 397);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(118, 43);
            buttonAdd.TabIndex = 2;
            buttonAdd.Text = "Add Language";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click; //Add button click event
            // 
            // buttonRemove
            // 
            buttonRemove.BackColor = Color.Red;
            buttonRemove.ForeColor = SystemColors.ButtonFace;
            buttonRemove.Location = new Point(244, 397);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(145, 43);
            buttonRemove.TabIndex = 3;
            buttonRemove.Text = "Remove Language";
            buttonRemove.UseVisualStyleBackColor = false;
            buttonRemove.Click += buttonRemove_Click; //Remove button click event
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(160, 9);
            label1.Name = "label1";
            label1.Size = new Size(426, 32);
            label1.TabIndex = 4;
            label1.Text = "My Favourite Programming Languages"; //Main title
            // 
            // labelRemovedInfo
            // 
            labelRemovedInfo.AutoSize = true;
            labelRemovedInfo.Location = new Point(120, 443);
            labelRemovedInfo.Name = "labelRemovedInfo";
            labelRemovedInfo.Size = new Size(0, 20);
            labelRemovedInfo.TabIndex = 5; //Displays info after removal
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(724, 494);
            Controls.Add(labelRemovedInfo);
            Controls.Add(label1);
            Controls.Add(buttonRemove);
            Controls.Add(buttonAdd);
            Controls.Add(listLanguages);
            Controls.Add(textLanguage);
            Name = "Form1";
            Text = "Favourite Programming Languages"; //Form title
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textLanguage;
        private ListBox listLanguages;
        private Button buttonAdd;
        private Button buttonRemove;
        private Label label1;
        private Label labelRemovedInfo;
    }
}