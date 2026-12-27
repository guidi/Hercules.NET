namespace NFe.Classes.Informacoes.Detalhe.Tributacao
{
    /// <summary>
    /// UB05a - Grupo de Informações Bebida Alcoólica (NT 2026.013).
    /// </summary>
    public class gInfAlcool
    {
        private decimal _pAlcool;
        private decimal? _vTotalAlcoolFornecido;

        // UB05b
        public decimal pAlcool
        {
            get => _pAlcool.Arredondar(1);
            set => _pAlcool = value.Arredondar(1);
        }

        /// <summary>
        /// UB05c - Volume de álcool, em litros, fornecido no ano-calendário anterior. O preenchimento declara que o emitente é
        /// pequeno produtor de bebidas alcoólicas.
        /// </summary>
        public decimal? vTotalAlcoolFornecido
        {
            get => _vTotalAlcoolFornecido.Arredondar(2);
            set => _vTotalAlcoolFornecido = value.Arredondar(2);
        }
        public bool ShouldSerializevTotalAlcoolFornecido() => vTotalAlcoolFornecido.HasValue;
    }
}
