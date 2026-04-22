namespace Question3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listLanguages_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string language = textLanguage.Text.Trim();

            //Check for empty input
            if (language == "")
            {
                MessageBox.Show("Please enter a language.");
                return;
            }

            //Check for duplicates
            if (listLanguages.Items.Contains(language))
            {
                MessageBox.Show("Language already exists.");
                return;
            }

            //Add an item
            listLanguages.Items.Add(language);

            textLanguage.Clear();
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (listLanguages.SelectedItem != null)
            {
                string removedItem = listLanguages.SelectedItem.ToString();
                string timeRemoved = DateTime.Now.ToString();

                listLanguages.Items.Remove(listLanguages.SelectedItem);

                //Display in label
                labelRemovedInfo.Text = "Removed '" + removedItem + "' at " + timeRemoved;
            }
            else
            {
                MessageBox.Show("Please select an item to remove.");
            }
        }

        private void textLanguage_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
