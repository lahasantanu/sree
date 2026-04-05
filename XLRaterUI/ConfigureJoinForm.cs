namespace XLRaterUI
{
    public static class ConfigureJoinForm
    {
        private static ConfigureJoin _configureJoin;
        private static int _joinIndex;
        private static TableDetails[] _tableDetails;
        private static string _joinQuery;

        public static string GetJoinQuery(int joinIndex, TableDetails[] tableDetails, string database)
        {
            _joinIndex = joinIndex;
            _tableDetails = tableDetails;
            _configureJoin = new ConfigureJoin();
            _joinQuery = "";

            PopulateJoinTypeComboBox(database);

            _configureJoin.LabelTable1.Content = $"t{joinIndex}";
            _configureJoin.LabelTable1.Tag = joinIndex;
            _configureJoin.TextBlockName1.Text = _tableDetails[joinIndex - 1].Name;
            _configureJoin.ListBox1.ItemsSource = _tableDetails[joinIndex -1].Fields;

            _configureJoin.LabelTable2.Content = $"t{joinIndex + 1}";
            _configureJoin.TextBlockName2.Text = tableDetails[joinIndex].Name;
            _configureJoin.ListBox2.ItemsSource = tableDetails[joinIndex].Fields;

            _configureJoin.ShowDialog();

            return _joinQuery;
        }

        private static void PopulateJoinTypeComboBox(string database)
        {
            if (database.ToLower().Equals("oracle"))
            {
                _configureJoin.ComboBoxJoinType.Items.Clear();
                _configureJoin.ComboBoxJoinType.Items.Add("LEFT OUTER JOIN");
                _configureJoin.ComboBoxJoinType.Items.Add("INNER JOIN");
                _configureJoin.ComboBoxJoinType.Items.Add("RIGHT OUTER JOIN");
                _configureJoin.ComboBoxJoinType.SelectedIndex = 0;
                return;
            }

            _configureJoin.ComboBoxJoinType.Items.Clear();
            _configureJoin.ComboBoxJoinType.Items.Add("LEFT JOIN");
            _configureJoin.ComboBoxJoinType.Items.Add("INNER JOIN");
            _configureJoin.ComboBoxJoinType.Items.Add("RIGHT JOIN");
            _configureJoin.ComboBoxJoinType.SelectedIndex = 0;
        }

        public static void UpdateTextBoxJoinQuery()
        {
            var query = $"{_configureJoin.ComboBoxJoinType.Text} [{_configureJoin.TextBlockName2.Text}] AS {_configureJoin.LabelTable2.Content}" +
                        $" ON {_configureJoin.LabelTable1.Content}.[{_configureJoin.ListBox1.SelectedItem}] = {_configureJoin.LabelTable2.Content}.[{_configureJoin.ListBox2.SelectedItem}]";

            _configureJoin.TextBoxJoinQuery.Text = _joinIndex.Equals(1) 
                ? $"[{_configureJoin.TextBlockName1.Text}] AS {_configureJoin.LabelTable1.Content} {query}" 
                : query;
        }


        public static void ChangeTable()
        {
            if (_joinIndex.Equals(2))
            {
                var tag = _configureJoin.LabelTable1.Tag.ToString();
                int.TryParse(tag, out var index);

                if (index != 0)
                {
                    index = index > 1 ? 1 : 2;
                    _configureJoin.LabelTable1.Content = $"t{index}";
                    _configureJoin.LabelTable1.Tag = index;
                    _configureJoin.TextBlockName1.Text = _tableDetails[index - 1].Name;
                    _configureJoin.ListBox1.ItemsSource = _tableDetails[index - 1].Fields;
                }
            }
        }

        public static void UpdateJoinQuery()
        {
            _joinQuery = _configureJoin.TextBoxJoinQuery.Text;
            _configureJoin.Hide();
            _configureJoin.Close();
        }
    }
}
