namespace NFe.Classes.Informacoes.Detalhe.Tributacao
{
    /// <summary>
    /// UB11a - Grupo de informações da Tributação Regular do Imposto Seletivo (NT 2026.013).
    /// </summary>
    public class gTribRegularIS
    {
        private decimal _pAliqEfetRegIs;
        private decimal? _adRemRegIs;
        private decimal _vTribRegIs;

        // UB11b
        public string CSTRegIS { get; set; }

        // UB11c
        public string cClassTribRegIS { get; set; }

        // UB11d
        public decimal pAliqEfetRegIS
        {
            get => _pAliqEfetRegIs.Arredondar(4);
            set => _pAliqEfetRegIs = value.Arredondar(4);
        }

        // UB11e
        public decimal? adRemRegIS
        {
            get => _adRemRegIs.Arredondar(4);
            set => _adRemRegIs = value.Arredondar(4);
        }
        public bool ShouldSerializeadRemRegIS() => adRemRegIS.HasValue;

        // UB11f
        public decimal vTribRegIS
        {
            get => _vTribRegIs.Arredondar(2);
            set => _vTribRegIs = value.Arredondar(2);
        }
    }
}
