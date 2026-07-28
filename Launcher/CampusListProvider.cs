namespace SimulatorLauncher
{
    public static class CampusListProvider
    {
        public static List<ComboBoxItem> GetCampuses()
        {
            // Lo ideal sería leer la lista de Categorías desde una API del Servidor de Licencias.
            return new List<ComboBoxItem>
            {
                new ComboBoxItem { DisplayName = "Antofagasta", Code = "AN" },
                new ComboBoxItem { DisplayName = "Coquimbo", Code = "CO" },
                new ComboBoxItem { DisplayName = "Choapa", Code = "CV" },
                new ComboBoxItem { DisplayName = "Hualpén", Code = "HU" },
                new ComboBoxItem { DisplayName = "Lebu", Code = "LE" },
                new ComboBoxItem { DisplayName = "Chiloé", Code = "CH" },
            };
        }

    }

}
