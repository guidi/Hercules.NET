using System.Xml.Serialization;

namespace NFe.Classes.Servicos.Evento
{
    /// <summary>
    /// Informações de crédito de CBS por item para o evento 211122.
    /// </summary>
    public class gCreditoCBS
    {
        private decimal _vCredCBS;

        /// <summary>
        /// P24 - Corresponde ao atributo nItem do elemento det do documento referenciado.
        /// </summary>
        [XmlAttribute("nItem")]
        public int nItem { get; set; }

        /// <summary>
        /// P25 - Valor da solicitação de crédito a ser apropriado de CBS, correspondente ao valor das contribuições PIS/COFINS
        /// que tenham incidido sobre o respectivo item objeto de devolução.
        /// </summary>
        [XmlElement("vCredCBS")]
        public decimal vCredCBS
        {
            get { return _vCredCBS.Arredondar(2); }
            set { _vCredCBS = value.Arredondar(2); }
        }
    }
}
