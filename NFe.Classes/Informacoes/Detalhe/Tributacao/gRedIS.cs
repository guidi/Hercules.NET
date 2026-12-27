namespace NFe.Classes.Informacoes.Detalhe.Tributacao
{
    /// <summary>
    /// UB10a - Grupo de informações da redução de alíquota ad valorem do Imposto Seletivo (NT 2026.013).
    /// Os campos têm nome próprio (pRedAliqIS e pAliqEfetIS), diferente do gRed do IBS/CBS.
    /// </summary>
    public class gRedIS
    {
        private decimal _pRedAliqIs;
        private decimal _pAliqEfetIs;

        // UB10b
        public decimal pRedAliqIS
        {
            get => _pRedAliqIs.Arredondar(4);
            set => _pRedAliqIs = value.Arredondar(4);
        }

        // UB10c
        public decimal pAliqEfetIS
        {
            get => _pAliqEfetIs.Arredondar(4);
            set => _pAliqEfetIs = value.Arredondar(4);
        }
    }
}
