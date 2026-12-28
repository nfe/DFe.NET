using NFe.Classes.Informacoes.Detalhe.Tributacao.Estadual.Tipos;
using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe.Tributacao.Estadual
{
    /// <summary>
    ///     NB01 - Grupo do ICMS Previsto no Pagamento Antecipado (NT 2026.008).
    ///     <para>
    ///         Grupo utilizado exclusivamente em cenários de pagamento antecipado, para auxiliar na correta
    ///         tributação do IBS e da CBS: tpNFDebito = 06-Pagamento antecipado, ou
    ///         tpOperGov = 4-Recebimento do pagamento com fornecimento posterior.
    ///     </para>
    ///     <para>
    ///         É membro da choice do grupo ICMS (N01): substitui o grupo de tributação do ICMS do item,
    ///         não convive com ele. Obrigatório na Nota de Débito 06 a partir de 01/03/2027 em produção
    ///         (regra NB01-30, rejeição 1281); informado fora dessas hipóteses, rejeição 1280 (NB01-20).
    ///     </para>
    /// </summary>
    public class ICMSPrevistoPagtoAntecip : ICMSBasico
    {
        private decimal _vIcmsPrevisto;

        /// <summary>
        ///     NB02 - Valor do ICMS que incidirá no momento do fornecimento futuro.
        ///     <para>
        ///         Em cenários onde não haverá valor de ICMS devido no fornecimento, informar 0. O campo é
        ///         obrigatório dentro do grupo (1-1), então o valor 0 é emitido, nunca omitido.
        ///     </para>
        /// </summary>
        [XmlElement(Order = 1)]
        public decimal vICMSPrevisto
        {
            get { return _vIcmsPrevisto.Arredondar(2); }
            set { _vIcmsPrevisto = value.Arredondar(2); }
        }
    }
}
