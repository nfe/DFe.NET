/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/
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
    ///         não convive com ele. Obrigatório na Nota de Débito 06 e no tpOperGov = 4 a partir de 01/03/2027 em produção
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
