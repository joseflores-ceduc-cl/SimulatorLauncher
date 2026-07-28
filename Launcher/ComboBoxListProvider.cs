
namespace SimulatorLauncher
{
    public static class ComboBoxListProvider
    {
        public static void LoadComboBox(ComboBox comboBox, List<ComboBoxItem> items)
        {
            comboBox.DisplayMember = nameof(ComboBoxItem.DisplayName);
            comboBox.ValueMember = nameof(ComboBoxItem.Code);
            comboBox.DataSource = items;
        }

        public static string GetSelectedCodeFromComboBox(ComboBox comboBoxCategory)
        {
            ComboBoxItem selectedCategory = (ComboBoxItem)comboBoxCategory.SelectedItem;
            string categoryCode = selectedCategory.Code;
            Form1.DebugWriteLine($"Elemento seleccionado: {selectedCategory.DisplayName} ({categoryCode})");
            return categoryCode;
        }
    }

    public struct ComboBoxItem
    {
        public string DisplayName;
        public string Code;
        public override string ToString() => DisplayName; // Muestra el nombre en el ComboBox       
    }
}
