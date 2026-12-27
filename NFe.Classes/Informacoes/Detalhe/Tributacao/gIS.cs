namespace NFe.Classes.Informacoes.Detalhe.Tributacao
{
    /// <summary>
    /// UB04 - Grupo de Informações do Imposto Seletivo (NT 2026.013).
    /// </summary>
    public class gIS
    {
        private decimal _vBcIs;
        private decimal _pIs;
        private decimal? _adRemIs;
        private decimal _qTrib;
        private decimal _vIs;

        // UB05
        public decimal vBCIS
        {
            get => _vBcIs.Arredondar(2);
            set => _vBcIs = value.Arredondar(2);
        }

        // UB05a
        public gInfAlcool gInfAlcool { get; set; }

        // UB06
        public decimal pIS
        {
            get => _pIs.Arredondar(4);
            set => _pIs = value.Arredondar(4);
        }

        // UB07
        public decimal? adRemIS
        {
            get => _adRemIs.Arredondar(4);
            set => _adRemIs = value.Arredondar(4);
        }
        public bool ShouldSerializeadRemIS() => adRemIS.HasValue;

        // UB09
        public string uTrib { get; set; }
        public bool ShouldSerializeuTrib() => !string.IsNullOrEmpty(uTrib);

        // UB10
        public decimal qTrib
        {
            get => _qTrib.Arredondar(4);
            set => _qTrib = value.Arredondar(4);
        }
        public bool ShouldSerializeqTrib() => ShouldSerializeuTrib();

        // UB10a
        public gRedIS gRed { get; set; }

        // UB11
        public decimal vIS
        {
            get => _vIs.Arredondar(2);
            set => _vIs = value.Arredondar(2);
        }

        // UB11a
        public gTribRegularIS gTribRegular { get; set; }
    }
}
