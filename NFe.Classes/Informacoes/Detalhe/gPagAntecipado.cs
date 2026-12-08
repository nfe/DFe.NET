using System.Collections.Generic;
using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe
{
    /// <summary>
    ///     VD01 - Grupo de notas de antecipação de pagamento do item (NT 2025.002-RTC v1.60)
    /// </summary>
    // Nome de tipo próprio: o ide/gPagAntecipado (BC01) usa o mesmo nome de elemento.
    [XmlType("gPagAntecipadoDet")]
    public class gPagAntecipado
    {
        /// <summary>
        ///     VD02 - Nota de antecipação de pagamento referenciada (1-99)
        /// </summary>
        [XmlElement("gRefNFe")]
        public List<gRefNFe> gRefNFe { get; set; }
    }

    /// <summary>
    ///     VD02 - Nota de antecipação de pagamento referenciada
    /// </summary>
    public class gRefNFe
    {
        /// <summary>
        ///     VD03 - Chave de acesso da NF-e de antecipação de pagamento
        /// </summary>
        public string refNFe { get; set; }
    }
}
