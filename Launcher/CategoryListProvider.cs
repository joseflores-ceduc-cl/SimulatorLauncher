namespace SimulatorLauncher
{
    public static class CategoryListProvider
    {
        public static List<ComboBoxItem> GetCategories()
        {
            // Lo ideal sería leer la lista de Categorías desde una API del Servidor de Licencias.
            return new List<ComboBoxItem>
            {
                new ComboBoxItem { DisplayName = "Capacitación", Code = "CAPACITACION" },
                new ComboBoxItem { DisplayName = "Uso en Exposición", Code = "EXPOSICION" },
                new ComboBoxItem { DisplayName = "Uso Personal", Code = "PERSONAL" },
                new ComboBoxItem { DisplayName = "Pruebas / Desarrollo", Code = "DESARROLLO" },
            };
        }        

    }

}
